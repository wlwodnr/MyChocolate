using System;

namespace MyChocolate
{
    public enum Ingredient { Nibs, Butter, Sugar, Powder, Nuts }
    public enum ChocolateKind { Empty, Incomplete, Mass, Dark, Milk, White }
    public enum ChocolateTone { Dark, Milk, White, Intense, Mild, RichMilk, LightMilk, Cream }

    public sealed class ChocolateBatch
    {
        readonly double[] amounts = new double[5];
        public int Level { get; private set; }
        public ChocolateKind Kind { get; private set; }
        public ChocolateTone Tone { get; private set; }
        public string Hint { get; private set; }
        public double Ratio(Ingredient item) => Level == 0 ? 0 : amounts[(int)item] * 100 / Level;
        public double Cocoa => Ratio(Ingredient.Nibs) + Ratio(Ingredient.Butter);
        public bool Ready => Kind == ChocolateKind.Dark || Kind == ChocolateKind.Milk || Kind == ChocolateKind.White;
        public bool WithNuts => amounts[(int)Ingredient.Nuts] > 0;
        internal ChocolateBatch() => Load(ChocolateKind.Dark);

        internal void Load(ChocolateKind kind)
        {
            var preset = kind switch
            {
                ChocolateKind.Dark => new[] { 42, 0, 18, 0, 0 },
                ChocolateKind.Milk => new[] { 21, 9, 18, 12, 0 },
                ChocolateKind.White => new[] { 0, 21, 24, 15, 0 },
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };
            Level = 0;
            for (int i = 0; i < amounts.Length; i++)
            {
                amounts[i] = preset[i];
                Level += preset[i];
            }
            Evaluate();
        }

        internal void Add(Ingredient item, int units)
        {
            amounts[(int)item] += units;
            Level += units;
            Evaluate();
        }

        internal void Resize(int level)
        {
            if (level < 0 || level > 100) throw new ArgumentOutOfRangeException(nameof(level));
            if (level > 0 && Level == 0) Load(ChocolateKind.Dark);
            for (int i = 0; i < amounts.Length; i++)
                amounts[i] = level == 0 ? 0 : amounts[i] * level / Level;
            Level = level;
            Evaluate();
        }

        static bool Meets(double value, int limit) => value >= limit - 1e-8;

        void Evaluate()
        {
            double n = Ratio(Ingredient.Nibs), b = Ratio(Ingredient.Butter);
            double p = Ratio(Ingredient.Powder), s = Ratio(Ingredient.Sugar);
            Kind = ChocolateKind.Incomplete;
            Hint = "";
            if (Level == 0)
            {
                Tone = ChocolateTone.White;
                Kind = ChocolateKind.Empty;
                Hint = "재료를 넣어 주세요.";
                return;
            }
            if (n == 0)
            {
                Tone = b > 0 ? ChocolateTone.White : p + s > 0 ? ChocolateTone.Cream : ChocolateTone.Milk;
                if (!Meets(b, 20) || !Meets(p, 15) || s == 0)
                    Hint = "화이트 조건  ·  버터 20% 이상, 분유 15% 이상, 설탕 포함";
                else
                {
                    Kind = ChocolateKind.White;
                    if (!Meets(b, 40)) Tone = ChocolateTone.Cream;
                }
                return;
            }
            bool milk = Meets(p, 10);
            Tone = milk
                ? Meets(n, 40) ? ChocolateTone.RichMilk : Meets(n, 25) ? ChocolateTone.Milk : ChocolateTone.LightMilk
                : Meets(n, 80) ? ChocolateTone.Intense : Meets(n, 55) ? ChocolateTone.Dark :
                  Meets(n, 35) ? ChocolateTone.Mild : ChocolateTone.Milk;
            if (s == 0 && p == 0 && !WithNuts && b == 0)
            {
                Kind = ChocolateKind.Mass;
                Hint = "설탕을 넣어 다크로 배합할 수 있어요.";
            }
            else if (s == 0) Hint = "설탕을 넣어 주세요.";
            else if (milk && !Meets(n, 15)) Hint = "밀크에는 닙스가 15% 이상 필요해요.";
            else if (milk && !Meets(Cocoa, 25)) Hint = "닙스와 버터를 합쳐 25% 이상 넣어 주세요.";
            else if (!milk && !Meets(n, 35)) Hint = "다크에는 닙스가 35% 이상 필요해요.";
            else Kind = milk ? ChocolateKind.Milk : ChocolateKind.Dark;
        }
    }
}
