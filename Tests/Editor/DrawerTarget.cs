using System;
using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using UnityEngine;

namespace RiseOn.Serialization.Tests {
    internal class DrawerTarget : ScriptableObject {
        [Required] public SerType Value;
        [AllowedReferenceTypes(typeof(IDisposable), typeof(MemoryStream))] public SerType<IDisposable> Typed;
        [AllowedReferenceTypes(typeof(object), typeof(IDisposable))] public List<SerType> Types = new() { new SerType(typeof(MemoryStream)) };
    }
}