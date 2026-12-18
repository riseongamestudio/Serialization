using System;
using System.Collections.Generic;
using System.Linq;
using RiseOn.Core;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;

namespace RiseOn.Serialization.Editor {
    // Run after type attributes and wrapper forwarding, so AllowGenerics cannot bypass the policy.
    [ResolverPriority(-10000)]
    internal sealed class ReferenceTypePolicyProcessor : OdinAttributeProcessor {
        public override bool CanProcessSelfAttributes(InspectorProperty property) {
            if (property.Info.SerializationBackend == SerializationBackend.UnityPolymorphic) return true;
            // Odin can expose a Unity 6.7 SerializeReference as backend None when
            // ShowInInspector is needed for visibility. Use its real Unity backing,
            // not the displayed value type, so policies still reach SerRef.value.
            var serialized = property.Tree.UnitySerializedObject;
            var path = property.UnityPropertyPath;
            if (serialized == null || string.IsNullOrEmpty(path)) return false;
            using var field = serialized.FindProperty(path);
            return field != null && field.propertyType == SerializedPropertyType.ManagedReference;
        }

        public override void ProcessSelfAttributes(InspectorProperty property, List<Attribute> attributes) {
            var policy = ReferenceTypeFilter.FindPolicy(property, attributes);
            if (policy == null) return;

            var filter = attributes.OfType<TypeFilterAttribute>().FirstOrDefault();
            var generics = attributes.OfType<AllowGenericsAttribute>().FirstOrDefault();
            attributes.RemoveAll(attribute => attribute is TypeFilterAttribute or AllowGenericsAttribute);
            attributes.Add(new ReferenceTypeFilterAttribute(policy, filter, generics));
            attributes.Add(new TypeFilterAttribute($"@{typeof(ReferenceTypeFilter).FullName}.{nameof(ReferenceTypeFilter.GetCandidates)}($property)"));
            attributes.Add(new HideReferenceObjectPickerAttribute());
            attributes.Add(new HideReplaceTypeAttribute());
        }
    }

    internal sealed class ReferenceTypeFilterAttribute : Attribute {
        internal readonly ReferenceTypePolicyAttribute policy;
        internal readonly TypeFilterAttribute filter;
        internal readonly AllowGenericsAttribute generics;

        internal ReferenceTypeFilterAttribute(ReferenceTypePolicyAttribute policy, TypeFilterAttribute filter, AllowGenericsAttribute generics) {
            this.policy = policy;
            this.filter = filter;
            this.generics = generics;
        }
    }
}