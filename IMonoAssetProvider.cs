using UnityEngine;

namespace ZE.AssetsManagement
{
    public interface IMonoAssetProvider : IAssetProvider
    {
        T GetComponent<T>() where T : MonoBehaviour;
    }
}
