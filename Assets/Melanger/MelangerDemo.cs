using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace MyChocolate
{
    public sealed class MelangerDemo : MonoBehaviour
    {
        [SerializeField] MelangerMachine machine;
        MelangerViewModel VM => machine.Model;
        static readonly string[] Labels={"카카오닙스","카카오버터","설탕","분유","견과류"};
        static readonly string[] Products={"빈 용기","배합 중","카카오매스","다크 초콜릿","밀크 초콜릿","화이트 초콜릿"};
        static readonly string[] Steps={"고체","분쇄","반죽","액상","정제"};
        static readonly Color32 Ink=new Color32(57,39,33,255), Green=new Color32(36,78,61,255),
            Paper=new Color32(255,252,241,255), Sand=new Color32(236,222,194,255);
        readonly Image[] doses=new Image[3], stages=new Image[5], locks=new Image[3];
        readonly bool[] held=new bool[3];
        Font font;
        RectTransform root;
        Text title, mix, caption, level, play, auto, status;
        RawImage preview;
        Image fill;
        int units=10;
        bool ready;

        RectTransform Box(string label,float x,float y,float w,float h,RectTransform parent=null)
        {
            var rt=new GameObject(label,typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent ? parent : root,false);
            rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,1);
            rt.anchoredPosition=new Vector2(x,-y);
            rt.sizeDelta=new Vector2(w,h);
            return rt;
        }
        Image Panel(string label,float x,float y,float w,float h,Color color)
        {
            var image=Box(label,x,y,w,h).gameObject.AddComponent<Image>();
            image.color=color;
            return image;
        }
        Text Label(string text,float x,float y,float w,float h,int size,RectTransform parent=null)
        {
            var t=Box("Label",x,y,w,h,parent).gameObject.AddComponent<Text>();
            t.font=font; t.fontSize=size; t.text=text; t.color=Ink;
            t.alignment=parent ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            t.raycastTarget=false;
            return t;
        }
        Image ActionButton(string text,float x,float y,float width,Action command)
        {
            var image=Panel(text,x,y,width,42,Sand);
            var button=image.gameObject.AddComponent<Button>();
            button.targetGraphic=image;
            button.onClick.AddListener(()=>command());
            Label(text,0,0,width,42,16,image.rectTransform);
            return image;
        }
        static void Mark(Image button,bool active)
        {
            button.color=active ? Green : Sand;
            button.GetComponentInChildren<Text>().color=active ? Paper : Ink;
        }

        void Start()
        {
            font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR","Arial"},22);
            var canvas=gameObject.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1080,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            if (!EventSystem.current)
                new GameObject("Melanger Input",typeof(EventSystem),typeof(InputSystemUIInputModule)).transform.SetParent(transform,false);
            root=Box("Workshop",0,0,1080,720,transform as RectTransform);
            root.anchorMin=root.anchorMax=root.pivot=Vector2.one*.5f;
            Panel("Page",0,0,1080,720,Paper);
            Label("MyChocolate   /   초콜릿 공방",32,16,640,48,26).color=Green;
            Label("01     MELANGER",836,16,220,48,18).alignment=TextAnchor.MiddleRight;
            Panel("Table",28,80,462,520,Sand);
            status=Label("",56,98,418,40,20);
            preview=Box("Melanger",67,130,384,384).gameObject.AddComponent<RawImage>();
            preview.texture=machine.Display;
            preview.raycastTarget=false;
            play=ActionButton("일시 정지",52,528,132,VM.Toggle).GetComponentInChildren<Text>();
            ActionButton("한 프레임",192,528,132,VM.Step);
            ActionButton("비우기",332,528,130,VM.Clear);
            title=Label("",520,76,540,46,26);
            title.color=Green;
            mix=Label("",520,123,530,56,16);
            caption=Label("",520,177,530,36,16);
            Label("예시 배합으로 교체",520,222,524,30,17);
            for(int i=0;i<3;i++)
            {
                int k=i;
                ActionButton(new[]{"다크","밀크","화이트"}[i],520+178*i,260,170,
                    ()=>VM.LoadExample((ChocolateKind)(k+3)));
            }
            Label("재료 투입량",520,320,182,42,17);
            for(int i=0;i<3;i++)
            {
                int amount=new[]{1,5,10}[i];
                doses[i]=ActionButton(amount+"%",728+108*i,320,100,()=>{units=amount;Refresh();});
            }
            for(int i=0;i<5;i++)
            {
                int k=i;
                ActionButton(Labels[k],520+i*107,376,100,()=>VM.Add((Ingredient)k,units));
                stages[i]=ActionButton(Steps[k],520+i*107,560,100,()=>VM.SelectStage((ProcessStage)k));
            }
            level=Label("",520,430,530,38,17);
            Panel("Capacity",520,475,528,10,Sand);
            fill=Panel("Fill",520,475,528,10,Green);
            Label("가공 단계",520,505,210,40,17);
            auto=ActionButton("자동 진행",885,505,163,()=>VM.SetAutomatic(!VM.Automatic)).GetComponentInChildren<Text>();
            for(int i=0;i<3;i++)
            {
                int k=i;
                locks[i]=ActionButton(new[]{"왼쪽 고정","오른쪽 고정","내용물 고정"}[i],28+i*156,630,150,
                    ()=>{held[k]=!held[k];machine.Freeze(held[0],held[1],held[2]);Refresh();});
            }
            ActionButton("용량 −10",520,630,170,()=>VM.SetLevel(Math.Max(0,VM.Batch.Level-10)));
            ActionButton("용량 +10",698,630,170,()=>VM.SetLevel(Math.Min(100,VM.Batch.Level+10)));
            ActionButton("고정 해제",876,630,172,()=>{Array.Clear(held,0,3);machine.Freeze(false,false,false);Refresh();});
            ready=true;
            Bind();
        }
        void OnEnable(){ if(ready) Bind(); }
        void Bind(){ VM.Changed+=Refresh; Refresh(); }
        void OnDisable(){ if(ready && machine) VM.Changed-=Refresh; }
        void OnDestroy(){ if(font) Destroy(font); }

        void Refresh()
        {
            var batch=VM.Batch;
            title.text=(batch.Ready && batch.WithNuts ? "견과류 " : "")+Products[(int)batch.Kind]+
                (batch.Level>0 ? $"    ·    카카오 {batch.Cocoa:0.#}%" : "");
            var text=new StringBuilder();
            for(int i=0;i<5;i++)
            {
                double ratio=batch.Ratio((Ingredient)i);
                if(ratio>0)text.Append($"{Labels[i]} {ratio:0.#}%    ");
                Mark(stages[i],(int)VM.Stage==i);
            }
            mix.text=text.ToString();
            caption.text=batch.Hint.Length>0 ? batch.Hint : "현재 배합 비율을 기준으로 판정한 결과입니다.";
            level.text=$"용량 {batch.Level}%      투입 중 {VM.Reserved}%      남은 공간 {VM.Available}%";
            fill.rectTransform.sizeDelta=new Vector2(batch.Level*5.28f,10);
            status.text="멜란저   /   "+(!VM.Playing ? "정지" : batch.Level==0 ? "빈 용기" : Steps[(int)VM.Stage]);
            play.text=VM.Playing ? "일시 정지" : "다시 시작";
            auto.text=VM.Automatic ? "자동 진행 켜짐" : "자동 진행 꺼짐";
            for(int i=0;i<3;i++)
            {
                Mark(doses[i],i==(units==1 ? 0 : units==5 ? 1 : 2));
                Mark(locks[i],held[i]);
            }
        }
    }
}
