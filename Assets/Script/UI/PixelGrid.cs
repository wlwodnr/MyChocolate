using UnityEngine;

namespace MyChocolate
{
    // 움직이는 그림을 배경과 같은 도트 격자에 맞춘다.
    public static class PixelGrid
    {
        // 화면의 도트 한 칸 크기.
        public const float Size = 4f;

        /// <summary>가로와 세로 위치를 가장 가까운 도트 칸으로 옮긴다. DOTween의 OnUpdate에서 호출한다.</summary>
        public static void Snap(Transform target)
        {
            Vector3 position = target.localPosition;
            position.x = Mathf.Round(position.x / Size) * Size;
            position.y = Mathf.Round(position.y / Size) * Size;
            target.localPosition = position;
        }
    }
}
