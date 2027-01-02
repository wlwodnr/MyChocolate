using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace MyChocolate
{
    // 화면 하나가 불러온 그림의 주소를 기억해 두었다가 한 번에 해제한다.
    public sealed class SpriteLoader
    {
        private readonly List<string> _loadedAddresses = new List<string>();
        private ResourceManager _resources;
        private bool _isReleased;

        /// <summary>주소의 그림을 불러온다. 불러오지 못했거나 그동안 ReleaseAll을 호출했으면 null을 반환한다.</summary>
        public async UniTask<Sprite> Load(string address)
        {
            if (_isReleased)
            {
                return null;
            }

            _resources = ResourceManager.Instance;
            Sprite sprite = await _resources.LoadAsset<Sprite>(address);
            if (!sprite)
            {
                return null;
            }

            // 불러오는 동안 화면이 사라졌으면 ReleaseAll이 이미 지나갔으므로 바로 반환한다.
            if (_isReleased)
            {
                if (_resources)
                {
                    _resources.Release(address);
                }
                return null;
            }

            _loadedAddresses.Add(address);
            return sprite;
        }

        /// <summary>불러온 그림을 모두 해제한다. 화면의 OnDestroy에서 호출하며, 그 뒤에는 다시 불러올 수 없다.</summary>
        public void ReleaseAll()
        {
            _isReleased = true;
            if (!_resources)
            {
                return;
            }

            foreach (string address in _loadedAddresses)
            {
                _resources.Release(address);
            }
            _loadedAddresses.Clear();
        }
    }
}
