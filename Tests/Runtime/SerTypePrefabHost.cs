using System.Collections.Generic;
using UnityEngine;

namespace RiseOn.Serialization.PlayModeTests {
    public class SerTypePrefabHost : MonoBehaviour {
        public SerType selected;
        public List<SerType> types = new();
    }
}