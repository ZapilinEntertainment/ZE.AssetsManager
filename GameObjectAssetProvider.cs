using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ZE.AssetsManagement
{
    public class GameObjectAssetProvider : AssetProvider<GameObject>, IMonoAssetProvider
    {
        public GameObjectAssetProvider(AsyncOperationHandle<GameObject> handle) : base(handle)
        {
        }

        public ComponentType GetComponent<ComponentType>() where ComponentType : MonoBehaviour => _handle.Result.GetComponent<ComponentType>();
    }
}
