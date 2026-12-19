using UnityEngine;

namespace MyChocolate
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class MelangerMachine : MonoBehaviour
    {
        [SerializeField] TextAsset sheets;
        public MelangerViewModel Model { get; } = new MelangerViewModel();
        public Texture2D Display { get; private set; }
        MelangerPixels rendererData;
        Sprite sprite;
        int left=-1, right=-1, flow=-1;

        void Awake()
        {
            rendererData=new MelangerPixels(sheets.bytes);
            Display=new Texture2D(128,128,TextureFormat.RGBA32,false) {
                filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp, name="Melanger Display"
            };
            Render();
            sprite=Sprite.Create(Display,new Rect(0,0,128,128),Vector2.one*.5f,32,0,SpriteMeshType.FullRect);
            GetComponent<SpriteRenderer>().sprite=sprite;
        }
        void OnEnable() { Model.Redraw+=Render; Render(); }
        void OnDisable() => Model.Redraw-=Render;
        void Update() => Model.Advance(Time.deltaTime);

        public void Freeze(bool leftRoller,bool rightRoller,bool contents)
        {
            int Clock(bool hold,int current) => hold ? (current<0 ? Model.Frame : current) : -1;
            left=Clock(leftRoller,left);
            right=Clock(rightRoller,right);
            flow=Clock(contents,flow);
            Render();
        }

        void Render()
        {
            Display.SetPixels32(rendererData.Draw(Model,left,right,flow));
            Display.Apply(false);
        }
        void OnDestroy()
        {
            if (sprite) Destroy(sprite);
            if (Display) Destroy(Display);
        }
    }
}
