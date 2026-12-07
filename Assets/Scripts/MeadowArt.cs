using UnityEngine;
namespace Windcatcher {
    public static class MeadowArt {
        public static Texture2D board,vine,moon,bush;
        static Color C(string h){Color c;ColorUtility.TryParseHtmlString("#"+h,out c);return c;}
        static Texture2D New(int w,int h){var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Point;t.wrapMode=TextureWrapMode.Clamp;t.SetPixels(new Color[w*h]);return t;}
        static void R(Texture2D t,int x,int y,int w,int h,string c){for(int j=Mathf.Max(0,y);j<Mathf.Min(t.height,y+h);j++)for(int i=Mathf.Max(0,x);i<Mathf.Min(t.width,x+w);i++)t.SetPixel(i,j,C(c));}
        static void E(Texture2D t,int x,int y,int rx,int ry,string c){for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++)if(i*i/(float)(rx*rx)+j*j/(float)(ry*ry)<=1&&x+i>=0&&x+i<t.width&&y+j>=0&&y+j<t.height)t.SetPixel(x+i,y+j,C(c));}
        public static void Init(bool generatedOnly=false){
            PixelArt.sky=New(2,270);for(int y=0;y<270;y++)for(int x=0;x<2;x++)PixelArt.sky.SetPixel(x,y,Color.Lerp(C("bee9ed"),C("63bada"),y/270f));PixelArt.sky.Apply();
            PixelArt.cloud=New(256,96);
            for(int i=0;i<15;i++){int x=25+i*15,y=24+(int)(Mathf.Sin(i*.8f)*9);E(PixelArt.cloud,x,y,28,20,"c0e8ee");E(PixelArt.cloud,x-3,y+9,26,18,"d6f0ee");}
            E(PixelArt.cloud,80,57,36,31,"d6f0ee");E(PixelArt.cloud,129,59,36,33,"e7f6ed");E(PixelArt.cloud,172,47,31,26,"e7f6ed");E(PixelArt.cloud,82,65,24,20,"edf8ec");PixelArt.cloud.Apply();
            PixelArt.dirt=New(64,64);R(PixelArt.dirt,0,0,64,64,"7888a2");
            for(int row=0;row<4;row++)for(int col=-1;col<3;col++){
                int x=col*32+(row%2)*16,y=row*16;R(PixelArt.dirt,x,y,31,15,"879bb2");R(PixelArt.dirt,x+1,y+11,29,3,"b3c7d3");R(PixelArt.dirt,x+2,y+2,2,10,"a1b7c8");R(PixelArt.dirt,x+6,y+2,24,2,"7e91ab");
                if((row+col)%2==0){R(PixelArt.dirt,x+13,y+8,7,1,"c0d0d6");R(PixelArt.dirt,x+10,y+3,2,3,"71859f");}
            }PixelArt.dirt.Apply();
            PixelArt.grass=New(64,24);
            for(int x=0;x<64;x++){int scallop=5+(int)(Mathf.Sin(x*.35f)*3);R(PixelArt.grass,x,scallop,1,15-scallop,"3e6274");R(PixelArt.grass,x,scallop+2,1,14-scallop,"559489");R(PixelArt.grass,x,scallop+5,1,11-scallop,"83c1a6");R(PixelArt.grass,x,14,1,3,"b0dfba");if(x%5==0)R(PixelArt.grass,x,17,1,2+x%4,"78b9a2");}PixelArt.grass.Apply();
            PixelArt.flower=New(32,48);for(int y=0;y<29;y++){int x=16+(int)(Mathf.Sin(y*.18f)*3);R(PixelArt.flower,x,y,2,2,"5a978e");if(y%8==2){E(PixelArt.flower,x-4,y+1,5,2,"84c6a6");E(PixelArt.flower,x+4,y+3,4,2,"a5d8b3");}}
            for(int i=0;i<5;i++){float a=i*Mathf.PI*2/5;E(PixelArt.flower,17+(int)(Mathf.Cos(a)*5),33+(int)(Mathf.Sin(a)*5),4,4,"e7a4c5");E(PixelArt.flower,17+(int)(Mathf.Cos(a)*5),34+(int)(Mathf.Sin(a)*5),2,2,"f7c8d6");}E(PixelArt.flower,17,33,2,2,"f8db8e");PixelArt.flower.Apply();
            vine=New(40,128);for(int y=0;y<128;y++){int x=18+(int)(Mathf.Sin(y*.09f)*10);R(vine,x,y,2,2,"507f7c");if(y%11==0){E(vine,x-3,y+2,5,2,"78b6a0");E(vine,x+5,y-2,5,2,"94c9ac");}if(y%37==8){E(vine,x+5,y,4,4,"e7afd0");R(vine,x+4,y-1,2,2,"ffe2a3");}}vine.Apply();
            bush=New(64,32);for(int i=0;i<10;i++){int x=i*6+3,y=8+i%3*4;E(bush,x,y,8,8,"629a91");E(bush,x,y+4,5,5,"8cc4ab");R(bush,x,y+8,2,2,"beddb8");}bush.Apply();
            PixelArt.tree=New(192,208);R(PixelArt.tree,87,0,19,116,"526967");R(PixelArt.tree,93,0,10,118,"829482");R(PixelArt.tree,99,4,3,100,"a5b19b");
            for(int y=40;y<112;y++){int dx=(y-40)/2;R(PixelArt.tree,94-dx,y,7,3,"657b70");R(PixelArt.tree,99+dx,y+8,6,3,"657b70");}
            for(int i=0;i<80;i++){
                float a=i*2.399f;float radius=10+Mathf.Sqrt(i/80f)*66;int x=96+(int)(Mathf.Cos(a)*radius),y=139+(int)(Mathf.Sin(a)*radius*.68f);
                E(PixelArt.tree,x,y,20,15,"487d79");E(PixelArt.tree,x-2,y+5,18,13,"72ab94");E(PixelArt.tree,x-4,y+10,12,7,"a7cda6");
                for(int k=0;k<4;k++){int xx=x-12+k*7;R(PixelArt.tree,xx,y+9+k%2*3,3,2,"d0e1ad");}
            }PixelArt.tree.Apply();
            board=New(240,144);R(board,0,0,240,144,"34596d");R(board,2,2,236,140,"a7b6c6");R(board,6,6,228,132,"d6d3ba");R(board,10,10,220,124,"6e809a");R(board,12,12,216,120,"778ba3");
            for(int x=0;x<240;x++){int y=134-(int)(Mathf.Sin(x*.17f)*3);R(board,x,y,1,6,"83bba3");if(x%7==0)R(board,x,y+5,2,3,"badcb5");}
            for(int i=0;i<6;i++){int x=204+(int)(Mathf.Sin(i)*8),y=125-i*16;E(board,x,y,5,2,"97caae");E(board,x+7,y-5,4,2,"598d85");R(board,x+3,y-10,2,12,"598d85");if(i%2==1){E(board,x,y,3,3,"efb6d1");R(board,x,y,1,1,"ffe3a4");}}board.Apply();
            moon=New(192,192);E(moon,96,96,88,88,"8cd3e3");E(moon,96,96,84,84,"a5dfe9");E(moon,96,96,81,81,"80cce0");E(moon,96,96,78,78,"8dd3e4");E(moon,72,120,14,12,"94d8e6");E(moon,110,78,23,19,"94d8e6");moon.Apply();
            if(!generatedOnly){PixelArt.sky=Load("Sky",PixelArt.sky);PixelArt.cloud=Load("Cloud",PixelArt.cloud);PixelArt.tree=Load("Tree",PixelArt.tree);PixelArt.dirt=Load("Stone",PixelArt.dirt);PixelArt.grass=Load("Moss",PixelArt.grass);PixelArt.flower=Load("Flower",PixelArt.flower);PixelArt.bottle=Load("Bottle",PixelArt.bottle);vine=Load("Vine",vine);board=Load("Board",board);moon=Load("Moon",moon);bush=Load("Bush",bush);}
        }
        static Texture2D Load(string name,Texture2D fallback){return Resources.Load<Texture2D>("Art/Environment/"+name)??fallback;}
    }
}
