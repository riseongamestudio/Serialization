using System;
using NUnit.Framework;
using RiseOn.Serialization.Editor;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Serialization.Tests {
    [EditorResources]
    public sealed class ReferenceCompletionTests {
        [Serializable] public sealed class Item { public int Value = 37; }
        private sealed class WrappedHost : ScriptableObject { [AllowedReferenceTypes(typeof(object), typeof(Item))] public SerRef<object> reference = new(new Item()); }
        private sealed class Host : ScriptableObject { [ShowInInspector, SerializeReference, AllowedReferenceTypes(typeof(object), typeof(Item))] public object value = new Item(); }
        [Test]
        public void TypedCreationCompletionDefersAndUndoRestoresThePreviousValue() {
            var owner = EditorResourcesAttribute.Keep(ScriptableObject.CreateInstance<Host>()); owner.value = new Item { Value = 11 };
            var window = EditorResourcesAttribute.Keep(ScriptableObject.CreateInstance<PublicGuiWindow>());
            var shown = false;
            try {
                using var tree = EditorResourcesAttribute.Tree(EditorResourcesAttribute.Serialized(owner)); tree.RecordUndoForChanges = true;
                tree.UpdateTree();
                var property = tree.GetPropertyAtPath(nameof(Host.value)); property.GetActiveDrawerChain();
                var before = EditorJsonUtility.ToJson(owner); Undo.IncrementCurrentGroup();
                ReferenceTypeFilterDrawer.Assign(property, typeof(Item));
                Assert.That(EditorJsonUtility.ToJson(owner), Is.EqualTo(before));
                window.Draw = () => { tree.InvokeDelayedActions(); property.ValueEntry.ApplyChanges(); tree.ApplyChanges(); };
                window.ShowUtility(); shown = true; window.SendEvent(new Event { type = EventType.Repaint });
                Assert.That(((Item)owner.value).Value, Is.EqualTo(37));
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo(); Assert.That(EditorJsonUtility.ToJson(owner), Is.EqualTo(before));
                Undo.PerformRedo(); Assert.That(((Item)owner.value).Value, Is.EqualTo(37));
            } finally { window.Draw = null; if (shown) window.Close(); else UnityEngine.Object.DestroyImmediate(window); UnityEngine.Object.DestroyImmediate(owner); }
        }

        [Test]
        public void TypedClearCompletionIsDeferredAndUndoRestoresTheStoredReference() {
            var owner = EditorResourcesAttribute.Keep(ScriptableObject.CreateInstance<Host>());
            var window = EditorResourcesAttribute.Keep(ScriptableObject.CreateInstance<PublicGuiWindow>());
            var shown = false;
            try {
                using var tree = EditorResourcesAttribute.Tree(EditorResourcesAttribute.Serialized(owner));
                tree.RecordUndoForChanges = true;
                tree.UpdateTree();
                var property = tree.GetPropertyAtPath(nameof(Host.value));
                var before = EditorJsonUtility.ToJson(owner);
                Undo.IncrementCurrentGroup();
                ReferenceTypeFilterDrawer.Clear(property);
                Assert.That(EditorJsonUtility.ToJson(owner), Is.EqualTo(before));
                window.Draw = () => { tree.InvokeDelayedActions(); property.ValueEntry.ApplyChanges(); tree.ApplyChanges(); };
                window.ShowUtility(); shown = true; window.SendEvent(new Event { type = EventType.Repaint });
                Assert.That(owner.value, Is.Null);
                Undo.FlushUndoRecordObjects(); Undo.PerformUndo();
                Assert.That(EditorJsonUtility.ToJson(owner), Is.EqualTo(before));
                Undo.PerformRedo(); Assert.That(owner.value, Is.Null);
            } finally { window.Draw = null; if (shown) window.Close(); else UnityEngine.Object.DestroyImmediate(window); UnityEngine.Object.DestroyImmediate(owner); }
        }

        [Test]
        public void UnityManagedReferenceBackingKeepsSerRefPolicyWhenOdinReportsBackendNone() {
            var owner = EditorResourcesAttribute.Keep(ScriptableObject.CreateInstance<WrappedHost>());
            using var tree = EditorResourcesAttribute.Tree(EditorResourcesAttribute.Serialized(owner));
            tree.UpdateTree();
            var property = tree.GetPropertyAtPath(nameof(WrappedHost.reference) + "." + nameof(SerRef<object>.value));
            Assert.That(property, Is.Not.Null);
            using var backing = tree.UnitySerializedObject.FindProperty(property.UnityPropertyPath);
            Assert.That(backing, Is.Not.Null);
            Assert.That(backing.propertyType, Is.EqualTo(SerializedPropertyType.ManagedReference));
            property.GetActiveDrawerChain();
            Assert.That(property.GetAttribute<ReferenceTypeFilterAttribute>(), Is.Not.Null);
            var choices = ReferenceTypeFilter.GetCandidates(property);
            Assert.That(choices.Count, Is.EqualTo(1));
            Assert.That(((IValueDropdownItem)choices[0]).GetValue(), Is.EqualTo(typeof(Item)));
            Assert.Throws<InvalidOperationException>(() => ReferenceTypeFilterDrawer.Assign(property, typeof(string)));
            Assert.That(owner.reference.Value, Is.TypeOf<Item>());
        }
    }
}