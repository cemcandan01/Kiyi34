using System;
using UnityEngine;
using static System.Math;

namespace Kiyi
{
    // A single streaming source, no disk access or per-sample allocation.
    public sealed class AudioStreet : IDisposable
    {
        readonly AudioClip sound;
        readonly AudioSource source;
        volatile float motorHz,motorGain,sirenGain,slipGain,airGain,radioGain,gain=1;
        volatile int cue,serial;
        float air,motor,siren,slip,radio,master;
        double phase,sirenPhase,seconds,notesTime;
        int noise=93213,lastCue=-1,sfx;
        float cueLife;
        const int Rate=32000;
        const double Tau=PI*2;
        static readonly int[] melody={0,7,10,14,17,14,10,7,-2,5,8,12,15,8,5,3,-5,2,5,9,12,9,10,5,-7,0,4,7,8,4,3,4};
        static readonly double[] notes=Notes();
        static double[] Notes(){
            var a=new double[melody.Length];
            for(int i=0;i<a.Length;i++)a[i]=220*Pow(2,melody[i]/12.0);
            return a;
        }
        public AudioStreet(GameObject game){
            source=game.AddComponent<AudioSource>();source.spatialBlend=0;source.playOnAwake=false;source.loop=true;
            sound=AudioClip.Create("34 FM",Rate*30,1,Rate,true,Fill);source.clip=sound;source.Play();
        }
        public void Update(Session s,bool muted){
            gain=muted?0:s.Page==Panel.Playing?.75f:.37f;
            var c=s.Ride;
            float speed=s.Speed;
            float rpm=24+speed*4.53f;
            int gear=Math.Min(5,(int)(speed/10));
            if(c!=null&&gear>0&&!c.Special)rpm=57+speed*1.12f+2.41f*(speed-gear*10);
            motorHz=c==s.Scooter?rpm*1.71f:c==s.Ship?32:c==s.Aircraft?rpm*.73f:rpm;
            motorGain=c!=null?.096f+Math.Min(.08f,speed*.0017f):0;
            slipGain=c==null?0:Math.Min(.113f,Math.Max(0,Math.Abs(c.Slip)-2)*.025f);
            sirenGain=s.Heat>0&&s.Hidden<1.8f?.062f:0;
            airGain=.009f+Math.Min(.11f,speed*.00139f)+s.Wet*.05f;
            radioGain=s.Save.music?.149f:0;
            cue=s.SoundId;serial=s.SoundVersion;
        }
        static float Rise(float a,float b)=>a+(b-a)*.0026f;
        void Fill(float[] samples){
            if(serial!=lastCue){
                lastCue=serial;sfx=cue;cueLife=sfx==3?.65f:sfx==2?.26f:.17f;
            }
            for(int i=0;i<samples.Length;i++){
                master=Rise(master,gain);motor=Rise(motor,motorGain);slip=Rise(slip,slipGain);
                siren=Rise(siren,sirenGain);air=Rise(air,airGain);radio=Rise(radio,radioGain);
                seconds+=1.0/Rate;phase+=motorHz*Tau/Rate;
                if(phase>Tau)phase-=Tau;
                noise=unchecked(noise*1664525+1013904223);
                float hiss=(noise>>8)/8388608f;
                double mix=hiss*air;
                if(motor>.001f)mix+=motor*(Sin(phase)+.51*Sin(phase*2.0+.34)+.23*Sin(phase*4.0));
                if(slip>.001f)mix+=slip*(.49*Sin(5700*seconds+Sin(301*seconds))+.61*hiss);
                if(siren>.001f){
                    sirenPhase+=(672+214*Sin(seconds*7))*Tau/Rate;
                    mix+=siren*(Sin(sirenPhase)+.18*Sin(sirenPhase*3));
                }
                if(radio>.001f){
                    notesTime+=1.0/Rate;
                    int idx=(int)(notesTime*6.4)%32;
                    double beat=notesTime*6.4%1.0;
                    double pulse=notesTime*1.6%1.0;
                    double bass=notes[idx-idx%8]*.25;
                    mix+=radio*(Sin(beat*Tau*notes[idx]/6.4)*(1-beat)*(1-beat)*.66
                        +.61*Sin(pulse*Tau*bass/1.6)*(1-pulse)+.75*Sin(99*pulse-23*pulse*pulse)*Max(0,1-5*pulse)
                        +.13*hiss*Max(0,1-8*beat));
                }
                if(cueLife>0&&sfx!=0){
                    double z=cueLife;
                    if(sfx==3||sfx==2)mix+=Min(.157,z*1.8)*Sin(Tau*z*(z>.44?330:z>.25?440:z>.12?554:660));
                    else if(sfx==5)mix+=z*Sin(Tau*(198*z+2300*z*z));
                    else mix+=z*(.92*hiss+Sin(Tau*76*z))*(sfx==4?1.414:.57);
                    cueLife-=1f/Rate;
                }
                samples[i]=master*(float)Max(-.98,Min(.98,mix));
            }
        }
        public void Dispose(){source.Stop();UnityEngine.Object.Destroy(sound);}
    }
}
