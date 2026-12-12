using System;
namespace Kiyi
{
    // Sample only active gameplay. The HUD exposes percentiles instead of averaging away long frames.
    public sealed class FrameSample
    {
        const int Capacity=8192;
        public const float Duration=20;
        readonly float[] samples=new float[Capacity];
        public int Count {get;private set;}
        public int OverBudget {get;private set;}
        public bool Running {get;private set;}
        public float Elapsed {get;private set;}
        public float Median {get;private set;}
        public float P99 {get;private set;}
        public float AverageFps=>Elapsed>0?Count/Elapsed:0;
        public bool Complete=>!Running&&Count>0;
        public void Start(){
            Elapsed=Median=P99=0;Count=OverBudget=0;Running=true;
        }
        public void Clear(){Running=false;Count=0;}
        public void Add(float dt){
            if(!Running||dt<=0||float.IsNaN(dt)||float.IsInfinity(dt))return;
            Elapsed+=dt;
            samples[Count++]=dt*1000;
            if(dt>1/30f)OverBudget++;
            if(Elapsed<Duration&&Count<Capacity)return;
            Running=false;
            Array.Sort(samples,0,Count);
            Median=samples[(Count-1)/2];
            P99=samples[(int)Math.Ceiling(Count*.99)-1];
        }
    }
}
