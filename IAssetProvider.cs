using R3;
using System;

namespace ZE.AssetsManagement
{
    public interface IAssetProvider : IDisposable
    {
        ReadOnlyReactiveProperty<bool> IsReadyToProvideProperty { get; }
        bool TryGetValue<T>(out T value);
    }
}

