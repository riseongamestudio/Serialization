using UnityEngine;

namespace RiseOn.Serialization.PlayModeTests {
    public class SerNullablePrefabHost : MonoBehaviour {
        public SerNullable<float> gain;
        public SerNullable<string> text;
    }
}