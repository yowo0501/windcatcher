using UnityEngine;
namespace Windcatcher {
    public static class HillArt {
        public static Texture2D panorama,windmill,bottleFilled;
        public static Texture2D[] storm;
        public static void Init(){
            panorama=Resources.Load<Texture2D>("ArtV3/Panorama");
            windmill=Resources.Load<Texture2D>("ArtV3/Windmill");
            PixelArt.bottle=Resources.Load<Texture2D>("ArtV3/Prop0")??PixelArt.bottle;
            bottleFilled=Resources.Load<Texture2D>("ArtV3/Prop1")??PixelArt.bottle;
            storm=new Texture2D[4];for(int i=0;i<4;i++)storm[i]=Resources.Load<Texture2D>("ArtV3/Prop"+(i+4))??PixelArt.storm;
            PixelArt.storm=storm[0];
            PixelArt.tree=Resources.Load<Texture2D>("ArtV3/Tree")??PixelArt.tree;
            PixelArt.dirt=Resources.Load<Texture2D>("ArtV3/Earth")??PixelArt.dirt;
            PixelArt.grass=Resources.Load<Texture2D>("ArtV3/Grass")??PixelArt.grass;
            PixelArt.flower=Resources.Load<Texture2D>("ArtV3/Flowers")??PixelArt.flower;
            MeadowArt.bush=Resources.Load<Texture2D>("ArtV3/Flowers")??MeadowArt.bush;
            MeadowArt.board=Resources.Load<Texture2D>("ArtV3/Board")??MeadowArt.board;
        }
    }
}
