namespace MyChocolate
{
    // 멜란저에 들어간 재료 한 종류의 현재 기록.
    public sealed class MixedIngredient
    {
        public string Id { get; }
        // 초콜릿을 퍼내면 섞인 비율대로 줄어들어 소수가 될 수 있다.
        public float Amount { get; internal set; }

        // 완전히 갈리는 데 필요한 시간과 지금까지 갈린 시간(초).
        public float GrindTime { get; }
        public float GroundTime { get; internal set; }

        public GrindStage Stage
        {
            get
            {
                if (GroundTime >= GrindTime)
                    return GrindStage.Liquid;

                float progress = GroundTime / GrindTime;
                if (progress >= 2f / 3f)
                    return GrindStage.Paste;

                if (progress >= 1f / 3f)
                    return GrindStage.Crushed;

                return GrindStage.Solid;
            }
        }

        public MixedIngredient(string id, float grindTime)
        {
            Id = id;
            GrindTime = grindTime;
        }
    }
}
