using System;
using UnityEngine;

namespace MyChocolate
{
    // MEL1: header, 32 RGB colors, 8 five-tone ramps, 7 stills and 8 animated sheets.
    public sealed class MelangerPixels
    {
        const int N = 128 * 128, Start = 140, Clear = 32;
        readonly byte[] data;
        readonly Color32[] palette = new Color32[33], pixels = new Color32[N];
        readonly byte[] output = new byte[N], ranks = new byte[32];
        int shift, surface;
        public MelangerPixels(byte[] data)
        {
            if (data.Length != Start+71*N || BitConverter.ToUInt32(data,0) != 0x314C454D)
                throw new ArgumentException("Invalid MEL1 asset");
            this.data = data;
            for (int i=0; i<32; i++)
                palette[i] = new Color32(data[4+3*i], data[5+3*i], data[6+3*i],255);
            for (byte i=0; i<5; i++) ranks[data[100+i]]=i;
        }

        void Layer(int frame)
        {
            int offset=Start+N*frame;
            for (int i=0;i<N;i++)
                if (data[offset+i]!=Clear) output[i]=data[offset+i];
        }

        bool Inside(int i) => i>=shift && data[Start+2*N+i]!=Clear && data[surface+i-shift]!=Clear;

        public Color32[] Draw(MelangerViewModel vm, int left=-1, int right=-1, int flow=-1)
        {
            int frame=vm.Frame;
            int f=flow<0 ? frame : flow%8;
            Array.Copy(data,Start,output,0,N);
            Layer(1);
            shift=(int)Math.Floor((100-vm.Batch.Level)*.16+.5)*128;
            surface=Start+(31+8*(int)vm.Stage+f)*N;
            if (vm.Batch.Level>0)
            {
                int ramp=100+5*(int)vm.Batch.Tone;
                int gloss=Start+(23+f)*N;
                for (int i=shift;i<N;i++)
                {
                    if (!Inside(i)) continue;
                    byte tone=data[surface+i-shift];
                    byte shine=data[gloss+i-shift];
                    if (vm.Stage>=ProcessStage.Liquid && shine!=Clear)
                        tone=vm.Stage==ProcessStage.Silky ? shine : (byte)4;
                    output[i]=data[ramp+ranks[tone]];
                }
                Particles(vm,false);
            }
            Layer(7+(left<0 ? frame : left%8));
            Layer(15+(right<0 ? frame : right%8));
            Layer(3); Layer(4); Layer(5);
            if (vm.Playing) Layer(6);
            Particles(vm,true);
            for(int i=0;i<N;i++) pixels[i^16256]=palette[output[i]]; // Unity texture rows start at bottom.
            return pixels;
        }

        static readonly int[] Count={30,10,76,56,20}, Radius={1,2,0,0,1};
        static readonly double[] Gravity={.42,.5,.35,.27,.46};
        static readonly byte[,] Colors={{6,5,4},{31,2,19},{20,19,19},{3,2,2},{5,4,3}};
        static double Next(ref uint seed)
        {
            seed=unchecked(seed*1664525u+1013904223u);
            return seed/4294967296.0;
        }
        static int Round(double x)=>(int)Math.Floor(x+.5);

        void Particles(MelangerViewModel vm, bool air)
        {
            int depth=shift/128;
            foreach (var drop in vm.Drops)
            {
                int k=(int)drop.Item;
                uint seed=(uint)drop.Seed+37;
                for (int j=0;j<Count[k];j++)
                {
                    double age=drop.Age*.5-Next(ref seed)*5;
                    double startX=39+Next(ref seed)*10, drift=Next(ref seed)*1.8+.25;
                    double startY=-4-Next(ref seed)*7, endY=54+depth*.22+Next(ref seed)*3;
                    double hit=Math.Sqrt((endY-startY)/Gravity[k]);
                    double after=age-hit, fade=10+Next(ref seed)*10, angle=Next(ref seed)*Math.PI*2;
                    if (age<0 || air!=(after<0) || after>fade) continue;
                    double a=after*.23, dx=startX+drift*hit-64, dy=(endY-51-depth)*2.8;
                    int x=Round(air ? startX+drift*age : 64+dx*Math.Cos(a)-dy*Math.Sin(a));
                    int y=Round(air ? startY+Gravity[k]*age*age : 51+depth+(dx*Math.Sin(a)+dy*Math.Cos(a))/2.8);
                    int r=air ? Radius[k] : Round(Radius[k]*(1-after/fade));
                    for(int v=-r;v<=r;v++)
                    for(int u=-r;u<=r;u++)
                    {
                        if ((uint)(x+u)>=128 || (uint)(y+v)>=128 || Math.Abs(u)+Math.Abs(v)>3 ||
                            (r==1 && u==1 && v==-1)) continue;
                        int i=(y+v)*128+x+u;
                        if (!air && !Inside(i)) continue;
                        int tone=r==0 ? j%3 : u*Math.Sin(angle+age*.4)+v<0 ? 2 : v==r ? 0 : 1;
                        output[i]=Colors[k,tone];
                    }
                }
            }
        }
    }
}
