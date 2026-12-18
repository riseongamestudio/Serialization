using System;

namespace RiseOn.Serialization {
    /// <summary>Resolves a boxed serialized type while preserving its generic assignability constraint.</summary>
    public interface ISerType {
        Type Type { get; }
    }
}