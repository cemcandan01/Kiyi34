using UnityEngine;
using static Kiyi.Geometry;
using S=Kiyi.Geometry.Surface;

namespace Kiyi
{
    public static class People
    {
        public enum Part { Upper,Arm,Leg,Rider }
        static readonly int[] Coats={0x154552,0xb75139,0xc38c3f,0x407d76,0x88546e,0x263755,0x41294c};
        static readonly int[] Faces={0xce8a64,0xbb7351,0xeead82,0xa66747,0xd5936c,0xcd8258,0xaf7653};
        static readonly int[] Hair={0x2c2123,0x3d2522,0x794632,0x2c2523,0x2b2332,0x251a1d,0x251b1b};
        static readonly int[] Pants={0x253048,0x344668,0x4a3439,0x534e40,0x273242,0x1a263c,0x2d2635};
        static void Head(Geometry g,int skin,bool helmet){
            int face=Faces[skin],hair=Hair[skin];
            g.Tube(0,1.406f,0,.076f,.146f,face,7,.082f);
            g.Tube(0,1.497f,.032f,.105f,.153f,face,8,.151f);
            g.Tube(0,1.646f,.032f,.151f,.136f,face,8,.119f);
            if(helmet){
                g.Tube(0,1.47f,.034f,.174f,.207f,Ink,12,.192f);
                g.Tube(0,1.675f,.034f,.192f,.134f,Orange,12,.101f,S.Paint);
                g.Tube(0,1.81f,.034f,.101f,.024f,Orange,10,.018f);
                g.Box(0,1.563f,.176f,.303f,.137f,.077f,Glass,S.Glass);
                g.Panel(0,1.588f,-.159f,.141f,.045f,Gold,S.Lamp);
                return;
            }
            for(int j=-1;j<=1;j+=2){
                g.Box(j*.138f,1.574f,.018f,.035f,.073f,.041f,face);
                g.Box(j*.062f,1.627f,.163f,.034f,.014f,.011f,Ink);
                g.Box(j*.061f,1.655f,.16f,.054f,.014f,.013f,hair);
            }
            g.Box(0,1.564f,.178f,.034f,.061f,.026f,Tone(face,.874f));
            g.Box(0,1.536f,.151f,.062f,.011f,.027f,0x734039);
            g.Tube(0,1.693f,.028f,.154f,.113f,hair,9,.119f);
            g.Tube(0,1.805f,.028f,.12f,.042f,hair,9,.042f);
            g.Box(0,1.583f,-.063f,.256f,.16f,.123f,hair);
            if(skin==2||skin==4){
                g.Strut(V(0,1.706f,-.057f),V(0,1.395f,-.163f),.136f,.101f,hair,8);
            }else{
                g.Tube(0,1.483f,.039f,.108f,.048f,hair,8,.124f);
            }
            if(skin==5){
                g.Tube(0,1.701f,.032f,.171f,.147f,Ink,9,.128f);
                g.Box(0,1.717f,.162f,.251f,.035f,.207f,Ink);
                g.Box(0,1.76f,.193f,.067f,.046f,.018f,Gold);
            }
            if(skin==6){
                g.Tube(0,1.498f,.05f,.145f,.112f,0x80283a,8,.16f);
                g.Tube(0,1.683f,.033f,.167f,.182f,Ink,9,.11f);
            }
        }
        static void Torso(Geometry g,int skin,bool rider){
            int coat=Coats[skin];
            g.Tube(0,.824f,0,.195f,.173f,Pants[skin],8,.168f);
            g.Tube(0,.952f,0,.188f,.373f,coat,8,.238f);
            g.Tube(0,1.32f,0,.239f,.135f,coat,8,.156f);
            g.Tube(0,.946f,0,.204f,.057f,Ink,9,.198f);
            g.Box(0,1.014f,.201f,.024f,.42f,.039f,Ivory);
            if(skin==0){
                g.Tube(0,1.373f,-.08f,.186f,.113f,0x13303b,8,.146f);
                g.Panel(0,1.113f,-.231f,.269f,.205f,0x173443);
                Letters.Word(g,"34",0,1.145f,-.235f,.139f,Orange);
                g.Panel(0,1.063f,-.218f,.247f,.019f,Mint);
                g.Box(.104f,1.307f,.187f,.087f,.047f,.028f,Orange);
            }else if(skin==5){
                g.Panel(0,1.173f,-.232f,.287f,.104f,White);
                g.Box(-.124f,1.298f,.179f,.073f,.083f,.035f,Gold);
            }
            Head(g,skin,rider);
        }
        const int White=0xfff3d8;
        public static Geometry Make(int skin,Part part){
            var g=new Geometry();
            int coat=Coats[skin],pants=Pants[skin];
            switch(part){
            case Part.Upper:Torso(g,skin,false);break;
            case Part.Arm:
                g.Strut(V(0,.044f,0),V(0,-.253f,-.054f),.092f,.074f,coat,8);
                g.Strut(V(0,-.236f,-.054f),V(0,-.499f,.042f),.077f,.061f,coat,7);
                g.Strut(V(0,-.411f,.009f),V(0,-.454f,.027f),.07f,.067f,skin==0?Orange:Ink,7);
                g.Strut(V(0,-.49f,.042f),V(0,-.624f,.083f),.06f,.046f,Faces[skin],7);
                break;
            case Part.Leg:
                g.Strut(V(0,.041f,0),V(0,-.402f,.039f),.112f,.081f,pants,8);
                g.Strut(V(0,-.39f,.039f),V(0,-.803f,-.016f),.084f,.071f,Tone(pants,.88f),8);
                g.Box(0,-.826f,.048f,.159f,.106f,.265f,Ink,S.Rubber,true);
                g.Box(0,-.859f,.048f,.167f,.036f,.278f,White,S.Rubber,true);
                g.Box(0,-.786f,.161f,.155f,.038f,.074f,skin==0?Orange:Steel);
                break;
            case Part.Rider:
                Torso(g,skin,true);
                g.Pitch(0,.299f,V(0,.85f,0));g.Rotate(0,0,-0f,-.042f,-.216f);
                for(int j=-1;j<=1;j+=2){
                    g.Strut(V(j*.231f,1.284f,-.081f),V(j*.322f,1.062f,.069f),.093f,.076f,coat);
                    g.Strut(V(j*.322f,1.062f,.069f),V(j*.316f,1.08f,.36f),.073f,.059f,coat);
                    g.Strut(V(j*.126f,.853f,-.212f),V(j*.241f,.628f,.143f),.117f,.094f,pants);
                    g.Strut(V(j*.241f,.628f,.143f),V(j*.242f,.359f,-.031f),.101f,.081f,pants);
                    g.Box(j*.243f,.294f,.041f,.156f,.114f,.273f,White);
                }
                break;
            }
            return g;
        }
    }
}
