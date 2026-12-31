using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 넣은 양만큼 내용물의 수면을 올린다. 높이마다 드러나는 모양은 마스크 이미지로 정한다.
    public sealed class MelangerSurface : MonoBehaviour
    {
        // 화면의 도트 한 칸 크기. 높이 한 단계는 도트 한 칸이다.
        private const float PixelSize = 4f;

        [SerializeField] private Image Image_Mask;
        [SerializeField] private RectTransform Transform_Layers;
        [SerializeField] private List<Sprite> List_LevelSprite;
        [SerializeField] private float _bottomY = -32f;
        [SerializeField] private int _levelPerIngredient = 2;
        [SerializeField] private float _riseTime = 0.3f;

        private int _level;
        private int _targetLevel;
        private Tween _motion;

        /// <summary>재료 하나까지는 바닥 높이이고, 하나를 더할 때마다 가득 찰 때까지 올라간다.</summary>
        public void ShowAmount(int amount)
        {
            int level = Mathf.Clamp((amount - 1) * _levelPerIngredient, 0, List_LevelSprite.Count - 1);
            if (level == _targetLevel)
                return;

            _motion.Kill();
            _targetLevel = level;
            // 비웠을 때는 보이는 내용물이 없으므로 바로 바닥으로 돌린다.
            if (amount == 0)
            {
                SetLevel(level);
                return;
            }

            _motion = DOVirtual.Int(_level, level, _riseTime, SetLevel).SetEase(Ease.Linear);
        }

        private void OnDisable()
        {
            _motion.Kill();
            SetLevel(_targetLevel);
        }

        private void SetLevel(int level)
        {
            _level = level;
            Image_Mask.sprite = List_LevelSprite[level];
            Transform_Layers.anchoredPosition = new Vector2(0f, _bottomY + level * PixelSize);
        }
    }
}
