using UnityEngine;
namespace Windcatcher {
    public static class GameBindings {
        public const KeyCode Jump=KeyCode.UpArrow, Bottle=KeyCode.Space, Skip=KeyCode.Return;
        public static Controls Read(float move,bool dash){return new Controls{move=move,dash=dash,held=Input.GetKey(Jump),jump=Input.GetKeyDown(Jump),bottle=Input.GetKeyDown(Bottle)};}
    }
}
