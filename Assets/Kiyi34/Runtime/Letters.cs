using static Kiyi.Geometry;
using static System.Math;
using S=Kiyi.Geometry.Surface;
namespace Kiyi
{
    // Sign painter. Short runs of pixels become a single strip; no font atlases per shop.
    public static class Letters
    {
        const string LettersSet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        static readonly string[] glyphs={
            "0E11111F111111","1E11111E11111E","0F10101010100F","1E11111111111E","1F10101E10101F","1F10101E101010",
            "0F10101711110F","1111111F111111","0E04040404040E","0702020202120C","11121418141211","1010101010101F",
            "111B1515111111","11191915131311","0E11111111110E","1E11111E101010","0E11111115120D","1E11111E141211",
            "0F10100E01011E","1F040404040404","1111111111110E","11111111110A04","11111115151B11","11110A040A1111",
            "11110A04040404","1F01020408101F","0E11131519110E","040C040404040E","0E11010204081F","1E01010E01011E",
            "02060A121F0202","1F10101E01011E","0E10101E11110E","1F010204080808","0E11110E11110E","0E11110F01010E"
        };
        public static void Word(Geometry g,string text,float cx,float y,float z,float h,int color,S type=S.Matte){
            float dx=h/7;
            float x=cx-(text.Length*6-1)*dx*.5f;
            foreach(char c in text){
                var ch=c;
                switch(c){
                    case 'İ':ch='I';g.Panel(x+2.5f*dx,y+8*dx,z,dx,dx,color,type);break;
                    case 'Ö':case 'Ü':ch=c=='Ö'?'O':'U';
                        g.Panel(x+1.5f*dx,y+8*dx,z,dx,dx,color,type);
                        g.Panel(x+3.5f*dx,y+8*dx,z,dx,dx,color,type);break;
                    case 'Ş':case 'Ç':ch=c=='Ş'?'S':'C';g.Panel(x+2.5f*dx,y-1.55f*dx,z,1.5f*dx,dx,color,type);break;
                    case 'Ğ':ch='G';g.Panel(x+2.5f*dx,y+8*dx,z,dx*3,dx,color,type);break;
                }
                int i=LettersSet.IndexOf(ch);
                if(i>=0)for(int r=0;r<7;r++){
                    int mask=System.Convert.ToInt32(glyphs[i].Substring(r*2,2),16);
                    int from=-1;
                    for(int k=0;k<=5;k++){
                        bool on=k<5&&(mask&(16>>k))!=0;
                        if(on&&from<0)from=k;
                        if(!on&&from>=0){
                            g.Panel(x+(k+from)*dx*.5f,y+(6-r)*dx,z,(k-from)*dx,dx*1.004f,color,type);from=-1;
                        }
                    }
                }
                x+=dx*6;
            }
        }
        public static void Flag(Geometry g,float x,float y,float z,float h){
            g.Panel(x+.75f*h,y,z,1.5f*h,h,0xe41532);
            int start=g.Count;
            for(int k=0;k<20;k++){
                float a=k*.3141593f,b=a+.3141593f;
                g.Tri(V(.53f,.5f,-.005f),V(.53f+.253f*(float)Cos(a),.5f+.253f*(float)Sin(a),-.005f),
                    V(.53f+.253f*(float)Cos(b),.5f+.253f*(float)Sin(b),-.005f),Ivory);
                g.Tri(V(.595f,.5f,-.01f),V(.595f+.202f*(float)Cos(a),.5f+.202f*(float)Sin(a),-.01f),
                    V(.595f+.202f*(float)Cos(b),.5f+.202f*(float)Sin(b),-.01f),0xe41532);
            }
            for(int j=0;j<10;j++){
                float a=j*.6283185f+3.14159f,b=a+.6283185f;
                float r=j%2==0?.128f:.053f,t=.181f-r;
                g.Tri(V(.89f,.5f,-.015f),V(.89f+r*(float)Cos(a),.5f+r*(float)Sin(a),-.015f),
                    V(.89f+t*(float)Cos(b),.5f+t*(float)Sin(b),-.015f),Ivory);
            }
            for(int k=start;k<g.Count;k++)g.Vertices[k]=g.Vertices[k]*h+V(x,y,z);
        }
    }
}
