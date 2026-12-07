using UnityEngine;
namespace Windcatcher {
    // Deliberately tiny, editable pixel assets. All textures use point sampling.
    public static class PixelArt {
        public static Texture2D sky,mountains,hills,cloud,tree,grass,dirt,sign,bottle,storm,flower;
        public static Texture2D[] hero=new Texture2D[12];
        public static Texture2D[] heroLeft=new Texture2D[12];
        static Color C(string h){Color c;ColorUtility.TryParseHtmlString("#"+h,out c);return c;}
        static Texture2D New(int w,int h){var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Point;t.wrapMode=TextureWrapMode.Clamp;var a=new Color[w*h];t.SetPixels(a);return t;}
        static void R(Texture2D t,int x,int y,int w,int h,string c){Color col=C(c);for(int j=Mathf.Max(0,y);j<Mathf.Min(t.height,y+h);j++)for(int i=Mathf.Max(0,x);i<Mathf.Min(t.width,x+w);i++)t.SetPixel(i,j,col);}
        static void E(Texture2D t,int x,int y,int rx,int ry,string c){for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++)if((float)(i*i)/(rx*rx)+(float)(j*j)/(ry*ry)<=1 && x+i>=0&&x+i<t.width&&y+j>=0&&y+j<t.height)t.SetPixel(x+i,y+j,C(c));}
        public static void Init(){
            sky=New(8,270);for(int y=0;y<270;y++){Color c=Color.Lerp(C("d1e9c0"),C("59bcd2"),y/270f);for(int x=0;x<8;x++)sky.SetPixel(x,y,c);}sky.Apply();
            mountains=New(960,180);hills=New(960,150);
            for(int x=0;x<960;x++){
                int peak=(int)(80+45*Mathf.Sin(x*.009f)+22*Mathf.Sin(x*.023f));
                R(mountains,x,0,1,peak,"84b7ae");R(mountains,x,0,1,peak-12,"78aaa4");
                int h=(int)(60+30*Mathf.Sin(x*.013f+1)+18*Mathf.Sin(x*.027f));
                R(hills,x,0,1,h,"518f87");R(hills,x,0,1,h-14,"477f7c");
                if(x%19<2)R(hills,x,h-6,2,7,"609e8e");
            }mountains.Apply();hills.Apply();
            cloud=New(90,30);R(cloud,6,3,78,10,"e8eed2");R(cloud,0,9,90,6,"f4f2d9");R(cloud,12,12,60,8,"f4f2d9");R(cloud,22,18,25,9,"f4f2d9");R(cloud,46,16,22,7,"f4f2d9");cloud.Apply();
            dirt=New(32,32);R(dirt,0,0,32,32,"304c52");R(dirt,0,24,32,8,"46685c");
            for(int i=0;i<23;i++){int x=(i*13)%30,y=(i*7)%28;R(dirt,x,y,3+(i%3),2,i%3==0?"557368":"3a5960");}R(dirt,3,7,8,1,"243e49");R(dirt,17,17,8,1,"243e49");dirt.Apply();
            grass=New(32,12);R(grass,0,0,32,6,"54835b");R(grass,0,4,32,4,"8fb659");R(grass,0,7,32,2,"c3d879");for(int i=0;i<10;i++)R(grass,i*3,8,1,2+i%3,"9fc35d");grass.Apply();
            tree=New(112,128);R(tree,49,0,16,70,"3a4d50");R(tree,54,0,6,80,"6d7359");R(tree,57,5,3,55,"9b9163");R(tree,37,42,22,7,"3a4d50");R(tree,33,48,9,19,"3a4d50");R(tree,62,53,19,8,"3a4d50");R(tree,77,59,6,15,"3a4d50");
            E(tree,53,85,48,31,"315b55");E(tree,29,80,28,23,"396c58");E(tree,77,83,34,25,"396c58");E(tree,54,104,36,24,"4d845b");E(tree,28,96,26,18,"60945c");E(tree,77,104,26,19,"60945c");E(tree,52,115,24,12,"82a75f");
            for(int i=0;i<30;i++){int x=15+(i*23)%83,y=75+(i*17)%43;R(tree,x,y,4,2,i%2==0?"a8c274":"709d60");}tree.Apply();
            sign=New(22,27);R(sign,10,0,3,18,"4a4e49");R(sign,2,12,20,13,"33454a");R(sign,0,14,20,13,"967d53");R(sign,1,17,18,7,"c7a56c");R(sign,3,24,14,1,"e4c28a");R(sign,4,19,10,1,"6b694f");R(sign,13,18,3,3,"6b694f");sign.Apply();
            bottle=New(14,22);R(bottle,5,17,5,4,"b99862");R(bottle,4,14,7,3,"30565c");R(bottle,2,3,11,11,"244452");R(bottle,3,4,9,11,"80c6b9");R(bottle,4,6,7,7,"c4ead0");R(bottle,4,8,2,6,"f2f5d9");R(bottle,5,16,4,1,"efdb9f");bottle.Apply();
            storm=New(56,55);E(storm,28,27,25,18,"263744");E(storm,18,33,16,17,"334657");E(storm,36,36,17,16,"334657");R(storm,9,20,38,5,"405466");R(storm,15,10,28,5,"263744");R(storm,21,4,17,5,"334657");R(storm,28,0,9,4,"405466");R(storm,15,31,8,7,"101f32");R(storm,34,31,8,7,"101f32");R(storm,17,33,3,2,"dfcb8a");R(storm,36,33,3,2,"dfcb8a");R(storm,23,20,12,3,"e3dfb4");storm.Apply();
            flower=New(10,15);R(flower,4,0,1,10,"53865f");R(flower,2,3,3,2,"9ab55c");R(flower,3,10,5,3,"f2cf83");R(flower,4,9,3,5,"e7a36b");R(flower,5,11,1,1,"fff0b9");flower.Apply();
            for(int f=0;f<12;f++){hero[f]=Hero(f);heroLeft[f]=New(24,32);for(int y=0;y<32;y++)for(int x=0;x<24;x++)heroLeft[f].SetPixel(x,y,hero[f].GetPixel(23-x,y));heroLeft[f].Apply();}
            hero[11]=New(32,24);for(int y=0;y<32;y++)for(int x=0;x<24;x++)hero[11].SetPixel(y,23-x,hero[10].GetPixel(x,y));hero[11].Apply();
        }
        static Texture2D Hero(int f){
            var t=New(24,32);int bob=(f<6&&f%3==1)?1:0;
            // Scarf, auburn hair, brass goggles, blue jacket and travel boots.
            R(t,1,13+bob,8,4,"b95446");R(t,0,11+bob,4,3,"dc7a51");
            int l=(f<6?new[]{0,1,3,1,0,-1}[f]:0),r=f<6?-l:1;
            R(t,7+l,2,4,8,"263e50");R(t,13+r,2,4,8,"263e50");R(t,6+l,0,6,3,"453b3b");R(t,13+r,0,6,3,"453b3b");
            R(t,6,8+bob,12,10,"283f50");R(t,8,9+bob,9,9,"588d94");R(t,8,14+bob,9,3,"80b1ad");R(t,10,8+bob,3,9,"e8c58e");R(t,5,11+bob,3,6,"d5a773");
            R(t,6,18+bob,14,10,"5b483e");R(t,8,18+bob,12,8,"f0c990");R(t,5,25+bob,15,5,"7c5942");R(t,7,29+bob,10,2,"a77a48");R(t,4,23+bob,5,5,"7c5942");
            R(t,7,24+bob,15,3,"403d3d");R(t,9,24+bob,5,5,"e0b866");R(t,16,24+bob,5,5,"e0b866");R(t,10,25+bob,3,3,"81c7cf");R(t,17,25+bob,3,3,"b2e1d6");
            R(t,17,20+bob,1,2,"343d40");R(t,18,18+bob,3,1,"ce9268");R(t,8,17+bob,10,3,"bd6550");
            // Reference costume: cream aviator hat, orange goggles, ochre cropped jacket,
            // black wide trousers, red shirt/belt and white gloves.
            R(t,7+l,3,5,7,"30383d");R(t,13+r,3,5,7,"30383d");
            R(t,6+l,0,6,3,"c89e58");R(t,13+r,0,6,3,"c89e58");
            R(t,7,10+bob,11,8,"373d3e");R(t,8,11+bob,4,7,"d5b46f");R(t,15,11+bob,3,7,"d5b46f");R(t,12,10+bob,3,8,"ce6345");R(t,8,9+bob,10,2,"e9d6ad");R(t,7,8+bob,11,2,"c86c47");
            R(t,5,11+bob,3,5,"f1e7c5");R(t,5,15+bob,3,2,"363d40");
            R(t,5,24+bob,17,6,"393e41");R(t,6,26+bob,15,5,"d4c49a");R(t,8,30+bob,10,2,"ede0b2");
            R(t,7,25+bob,6,4,"c57849");R(t,15,25+bob,6,4,"c57849");R(t,8,26+bob,4,2,"e8bc77");R(t,16,26+bob,4,2,"e8bc77");R(t,4,23+bob,3,3,"e9dfb9");R(t,2,24+bob,3,1,"e9dfb9");
            if(f==7){R(t,17,12,6,3,"f0c990");R(t,20,12,4,7,"91cfc1");}
            if(f==8){R(t,17,15,6,4,"f0c990");R(t,20,16,4,7,"bce7cc");}
            if(f==9){R(t,4,16,3,9,"f0c990");R(t,18,17,3,9,"f0c990");}
            if(f==10){R(t,16,20,4,2,"f0c990");R(t,16,20,3,1,"695140");}
            t.Apply();return t;
        }
    }
}
