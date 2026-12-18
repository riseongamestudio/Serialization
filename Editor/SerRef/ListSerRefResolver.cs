using Sirenix.OdinInspector.Editor;

namespace RiseOn.Serialization.Editor {
    [ResolverPriority(100)]
    internal class ListSerRefResolver<TValue> : ProcessedMemberPropertyResolver<ListSerRef<TValue>> where TValue : class { }
}