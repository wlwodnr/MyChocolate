using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 레시피북의 한 줄. 초콜릿 그림과 이름, 들어가는 재료의 개수, 맛의 정도를 보여 준다.
    public sealed class RecipeRow : MonoBehaviour
    {
        // 그래프의 칸 수. ChocolateData의 Bitterness와 Sweetness는 0부터 이 값까지다.
        private const float MaxTaste = 5f;

        [SerializeField] private Image Image_Bar;
        [SerializeField] private TextMeshProUGUI Text_Name;
        // 재료 그림과 개수. 같은 순서끼리 짝을 이루며 쓰지 않는 칸은 숨긴다.
        [SerializeField] private List<Image> List_Icon;
        [SerializeField] private List<TextMeshProUGUI> List_Amount;

        // 쓴맛과 단맛의 그래프. 다섯 칸짜리 그림을 맛의 정도만큼만 채워서 보여 준다.
        [SerializeField] private Image Image_Bitter;
        [SerializeField] private Image Image_Sweet;

        private readonly List<string> _loadedAddresses = new List<string>();
        private ResourceManager _resources;
        private bool _isLoaded;

        /// <summary>보여 줄 레시피를 정한다. 해금하지 않았으면 해금하는 날만 보여 준다. 그림은 불러오는 대로 나타난다.</summary>
        public void Init(ChocolateData data, bool isUnlocked)
        {
            Text_Name.text = isUnlocked ? data.Name : data.UnlockDay + "일차 해금";
            Image_Bitter.fillAmount = isUnlocked ? data.Bitterness / MaxTaste : 0f;
            Image_Sweet.fillAmount = isUnlocked ? data.Sweetness / MaxTaste : 0f;
            for (int i = 0; i < List_Icon.Count; i++)
            {
                bool isUsed = isUnlocked && i < data.Recipe.Count;
                List_Icon[i].gameObject.SetActive(isUsed);
                List_Amount[i].gameObject.SetActive(isUsed);
                if (isUsed)
                {
                    List_Amount[i].text = data.Recipe[i].Amount.ToString();
                }
            }

            // 한 줄은 항상 같은 레시피를 보여 주므로 그림은 한 번만 불러온다.
            if (isUnlocked && !_isLoaded)
            {
                _isLoaded = true;
                LoadSprites(data).Forget();
            }
        }

        private void OnDestroy()
        {
            if (!_resources)
            {
                return;
            }

            foreach (string address in _loadedAddresses)
            {
                _resources.Release(address);
            }
        }

        private async UniTask LoadSprites(ChocolateData data)
        {
            _resources = ResourceManager.Instance;
            await LoadSprite(Image_Bar, data.BarAddress);
            if (!this)
            {
                return;
            }

            int count = Mathf.Min(data.Recipe.Count, List_Icon.Count);
            for (int i = 0; i < count; i++)
            {
                IngredientData ingredient = GameDataManager.Instance.GetData<IngredientData>(data.Recipe[i].IngredientId);
                await LoadSprite(List_Icon[i], ingredient.SmallIconAddress);
                if (!this)
                {
                    return;
                }
            }
        }

        private async UniTask LoadSprite(Image image, string address)
        {
            ResourceManager resources = _resources;
            Sprite sprite = await resources.LoadAsset<Sprite>(address);
            if (!sprite)
            {
                return;
            }

            // 불러오는 동안 화면이 사라졌으면 OnDestroy가 이미 지나갔으므로 바로 반환한다.
            if (!this)
            {
                if (resources)
                {
                    resources.Release(address);
                }
                return;
            }

            _loadedAddresses.Add(address);
            image.sprite = sprite;
            image.enabled = true;
        }
    }
}
