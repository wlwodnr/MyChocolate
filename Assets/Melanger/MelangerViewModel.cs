using System;
using System.Collections.Generic;

namespace MyChocolate
{
    public enum ProcessStage { Solid, Crushed, Paste, Liquid, Silky }

    public sealed class MelangerViewModel
    {
        // The empty bowl and finished chocolate wait until an explicit command.
        interface IState { void Advance(MelangerViewModel vm); }
        sealed class Waiting : IState { public void Advance(MelangerViewModel vm) { } }
        sealed class Processing : IState
        {
            public void Advance(MelangerViewModel vm)
            {
                if (vm.Automatic && ++vm.elapsed >= 80)
                    vm.SelectStage(vm.Stage + 1);
            }
        }

        internal struct Drop { public Ingredient Item; public int Units, Seed, Age; }
        internal readonly List<Drop> Drops = new List<Drop>();
        readonly IState waiting = new Waiting(), processing = new Processing();
        IState state;
        public MelangerViewModel() => state = processing;
        int elapsed, serial;
        double remainder;
        public ChocolateBatch Batch { get; } = new ChocolateBatch();
        public bool Playing { get; private set; } = true;
        public bool Automatic { get; private set; }
        public int Reserved { get; private set; }
        public int Available => 100 - Batch.Level - Reserved;
        public ProcessStage Stage { get; private set; } = ProcessStage.Paste;
        public int HalfTick { get; private set; }
        public int Frame => HalfTick / 2;
        public event Action Changed;
        public event Action Redraw;

        void Notify() { Changed?.Invoke(); Redraw?.Invoke(); }

        public bool Add(Ingredient item, int units = 10)
        {
            if ((uint)item >= 5 || units < 1 || units > 100) throw new ArgumentOutOfRangeException();
            units = Math.Min(units, Available);
            if (units == 0) return false;
            Reserved += units;
            Drops.Add(new Drop { Item = item, Units = units, Seed = ++serial });
            Playing = true;
            elapsed = 0;
            Notify();
            return true;
        }

        public void LoadExample(ChocolateKind kind)
        {
            Batch.Load(kind);
            ResetEffects(ProcessStage.Paste);
        }
        public void SetLevel(int value)
        {
            Batch.Resize(value);
            ResetEffects(value == 0 ? ProcessStage.Solid : Stage);
        }
        public void Clear() => SetLevel(0);
        void ResetEffects(ProcessStage stage)
        {
            Reserved = 0;
            Drops.Clear();
            SelectStage(stage);
        }
        public void SelectStage(ProcessStage stage)
        {
            if ((uint)stage > 4) throw new ArgumentOutOfRangeException(nameof(stage));
            Stage = stage;
            state = Batch.Level == 0 || Stage == ProcessStage.Silky ? waiting : processing;
            elapsed = 0;
            Notify();
        }
        public void SetAutomatic(bool enabled) { Automatic = enabled; elapsed = 0; Notify(); }
        public void Toggle() { Playing = !Playing; Notify(); }
        public void Step() { Playing = false; AdvanceHalf(); AdvanceHalf(); Notify(); }

        public void Advance(double seconds)
        {
            if (seconds < 0 || double.IsInfinity(seconds) || double.IsNaN(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!Playing) return;
            remainder += seconds;
            if (remainder + 1e-9 < .05) return;
            int oldFrame = Frame;
            bool effects = Drops.Count > 0;
            while (remainder + 1e-9 >= .05)
            {
                remainder -= .05;
                AdvanceHalf();
            }
            if (effects || Frame != oldFrame) Redraw?.Invoke();
        }

        void AdvanceHalf()
        {
            HalfTick = (HalfTick + 1) % 16;
            bool wasEmpty = Batch.Level == 0, changed = false;
            for (int i = Drops.Count - 1; i >= 0; i--)
            {
                Drop drop = Drops[i];
                drop.Age++;
                if (drop.Age == 26)
                {
                    Reserved -= drop.Units;
                    Batch.Add(drop.Item, drop.Units);
                    changed = true;
                }
                if (drop.Age >= 80) Drops.RemoveAt(i);
                else Drops[i] = drop;
            }
            if (wasEmpty && changed) SelectStage(Stage);
            else
            {
                if (changed) Changed?.Invoke();
                state.Advance(this);
            }
        }
    }
}
