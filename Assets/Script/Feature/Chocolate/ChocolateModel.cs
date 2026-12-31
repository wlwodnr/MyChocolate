using System.Collections.Generic;

namespace MyChocolate
{
    public sealed class ChocolateModel
    {
        // 만든 순서대로 초콜릿의 바탕이 된 재료 Id를 기록한다.
        public List<string> Chocolates { get; } = new List<string>();
    }
}
