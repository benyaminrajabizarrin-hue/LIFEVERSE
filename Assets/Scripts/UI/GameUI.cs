using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RTLTMPro;

namespace LifeVerse {
    public class GameUI : MonoBehaviour {
        Transform content;
        string draftName="آرمان",country="ایران",city="تهران",hair="مشکی",skin="گندمی";
        void Start() {
            BuildCanvas();
            GameManager.I.Changed+=Refresh;
            GameManager.I.EventReady+=ShowEvent;
            GameManager.I.Notice+=ShowNotice;
            if(GameManager.I.SaveData.journal.Count<=1 && GameManager.I.Player.age==0) Welcome();
            else Refresh();
        }
        void OnDestroy() {
            if(GameManager.I==null)return;
            GameManager.I.Changed-=Refresh;GameManager.I.EventReady-=ShowEvent;GameManager.I.Notice-=ShowNotice;
        }
        void BuildCanvas() {
            var c=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            c.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=c.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1080,1920);
            var bg=new GameObject("Background",typeof(RectTransform),typeof(Image));bg.transform.SetParent(c.transform,false);
            var br=bg.GetComponent<RectTransform>();br.anchorMin=Vector2.zero;br.anchorMax=Vector2.one;br.offsetMin=Vector2.zero;br.offsetMax=Vector2.zero;bg.GetComponent<Image>().color=UiFactory.Navy;
            var scroll=new GameObject("Scroll",typeof(RectTransform),typeof(ScrollRect),typeof(Image),typeof(Mask));scroll.transform.SetParent(c.transform,false);
            var sr=scroll.GetComponent<RectTransform>();sr.anchorMin=new Vector2(.04f,.03f);sr.anchorMax=new Vector2(.96f,.97f);sr.offsetMin=Vector2.zero;sr.offsetMax=Vector2.zero;
            scroll.GetComponent<Image>().color=new Color(0,0,0,.01f);scroll.GetComponent<Mask>().showMaskGraphic=false;
            var co=new GameObject("Content",typeof(RectTransform),typeof(VerticalLayoutGroup),typeof(ContentSizeFitter));co.transform.SetParent(scroll.transform,false);
            var cr=co.GetComponent<RectTransform>();cr.anchorMin=new Vector2(0,1);cr.anchorMax=new Vector2(1,1);cr.pivot=new Vector2(.5f,1);
            var v=co.GetComponent<VerticalLayoutGroup>();v.padding=new RectOffset(18,18,24,24);v.spacing=15;v.childControlWidth=true;v.childControlHeight=true;v.childForceExpandHeight=false;
            co.GetComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            var srcomp=scroll.GetComponent<ScrollRect>();srcomp.content=cr;srcomp.horizontal=false;srcomp.vertical=true;content=co.transform;
        }
        void Header(string title) { AddLabel(title,36,TextAlignmentOptions.Center,76); }
        void AddLabel(string s,int size,TextAlignmentOptions a,int height) {
            var t=UiFactory.Label(content,s,size,a);t.rectTransform.sizeDelta=new Vector2(0,height);
            t.GetComponent<LayoutElement>().preferredHeight=height;
        }
        void Section(string s) { AddLabel(s,27,TextAlignmentOptions.Right,54); }
        void Refresh() {
            if(content==null)return;UiFactory.Clear(content);
            var p=GameManager.I.Player;
            Header("LIFEVERSE");
            AddLabel("شبیه‌ساز زندگی تو",22,TextAlignmentOptions.Center,46);
            Section("پروفایل زندگی");
            AddLabel("👤 "+p.playerName+"  |  "+p.age+" ساله",28,TextAlignmentOptions.Right,58);
            AddLabel("📍 "+p.city+"، "+p.country+"   •   سال "+p.gameYear,21,TextAlignmentOptions.Right,48);
            AddLabel("🎓 "+p.education+"   |   💼 "+p.job,20,TextAlignmentOptions.Right,48);
            Section("ویژگی‌های شخصیت");
            AddLabel("❤️ سلامتی: "+p.health+" / 100",23,TextAlignmentOptions.Right,48);
            AddLabel("😊 شادی: "+p.happiness+" / 100",23,TextAlignmentOptions.Right,48);
            AddLabel("🧠 هوش: "+p.intelligence+" / 100",23,TextAlignmentOptions.Right,48);
            AddLabel("🎨 خلاقیت: "+p.creativity+" / 100",23,TextAlignmentOptions.Right,48);
            AddLabel("📚 نظم: "+p.discipline+" / 100",23,TextAlignmentOptions.Right,48);
            AddLabel("👥 روابط اجتماعی: "+p.social+" / 100",23,TextAlignmentOptions.Right,48);
            AddLabel("💰 دارایی: "+p.money.ToString("N0")+" تومان",23,TextAlignmentOptions.Right,50);
            UiFactory.Button(content,"⏩ یک سال جلو برو",()=>GameManager.I.Advance(),true);
            UiFactory.Button(content,"👤 شناسنامه شخصیت",Profile);
            UiFactory.Button(content,"📖 دفتر خاطرات",Journal);
            UiFactory.Button(content,"⚙ تنظیمات",Settings);
        }
        void Welcome() {
            UiFactory.Clear(content);Header("به LIFEVERSE خوش آمدی");
            AddLabel("داستان زندگی خودت را از اولین روز آغاز کن.",24,TextAlignmentOptions.Center,90);
            AddLabel("نام شخصیت",22,TextAlignmentOptions.Right,42);Input(draftName,v=>draftName=v);
            AddLabel("کشور",22,TextAlignmentOptions.Right,42);Dropdown(new[]{"ایران","افغانستان","آلمان","ترکیه","فرانسه","سوئد","کانادا","ژاپن"},v=>country=v);
            AddLabel("شهر",22,TextAlignmentOptions.Right,42);Input(city,v=>city=v);
            AddLabel("رنگ مو",22,TextAlignmentOptions.Right,42);Dropdown(new[]{"مشکی","قهوه‌ای","بلوند","خرمایی"},v=>hair=v);
            AddLabel("رنگ پوست",22,TextAlignmentOptions.Right,42);Dropdown(new[]{"روشن","گندمی","سبزه","تیره"},v=>skin=v);
            UiFactory.Button(content,"شروع زندگی من",()=>GameManager.I.NewLife(draftName,country,city,hair,skin),true);
        }
        void Input(string value,System.Action<string> changed) {
            var go=new GameObject("Input",typeof(RectTransform),typeof(Image),typeof(TMP_InputField));go.transform.SetParent(content,false);
            go.GetComponent<Image>().color=Color.white;
            var t=UiFactory.Label(go.transform,value,22,TextAlignmentOptions.Right);t.color=Color.black;
            var r=t.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(12,4);r.offsetMax=new Vector2(-12,-4);
            var f=go.GetComponent<TMP_InputField>();f.textComponent=t;f.text=value;f.onValueChanged.AddListener(v=>changed(v));
            go.GetComponent<RectTransform>().sizeDelta=new Vector2(0,64);go.AddComponent<LayoutElement>().preferredHeight=64;
        }
        void Dropdown(string[] options,System.Action<string> changed) {
            var go=new GameObject("Dropdown",typeof(RectTransform),typeof(Image),typeof(TMP_Dropdown));go.transform.SetParent(content,false);
            go.GetComponent<Image>().color=UiFactory.Panel;
            var t=UiFactory.Label(go.transform,options[0],22,TextAlignmentOptions.Center);var r=t.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            var d=go.GetComponent<TMP_Dropdown>();d.captionText=t;foreach(var o in options)d.options.Add(new TMP_Dropdown.OptionData(o));d.onValueChanged.AddListener(i=>changed(options[i]));
            go.GetComponent<RectTransform>().sizeDelta=new Vector2(0,62);go.AddComponent<LayoutElement>().preferredHeight=62;
        }
        void ShowEvent(LifeEvent e) {
            if(content==null)return;UiFactory.Clear(content);Header(e.title);
            AddLabel(e.description,25,TextAlignmentOptions.Right,160);
            AddLabel("چه تصمیمی می‌گیری؟",26,TextAlignmentOptions.Right,58);
            foreach(var item in e.choices) { var choice=item;UiFactory.Button(content,choice.label,()=>GameManager.I.Choose(choice),true); }
            UiFactory.Button(content,"بازگشت",Refresh);
        }
        void Profile() {
            UiFactory.Clear(content);var p=GameManager.I.Player;Header("شناسنامه شخصیت");
            AddLabel("نام: "+p.playerName+"\nسن: "+p.age+" سال\nکشور: "+p.country+"\nشهر: "+p.city+"\nوضعیت خانوادگی: "+p.familyStatus+"\nتحصیلات: "+p.education+"\nشغل: "+p.job+"\nدارایی: "+p.money.ToString("N0")+" تومان\nرنگ مو: "+p.hair+"\nرنگ پوست: "+p.skin,24,TextAlignmentOptions.Right,460);
            UiFactory.Button(content,"بازگشت",Refresh);
        }
        void Journal() {
            UiFactory.Clear(content);Header("دفتر خاطرات");
            var j=GameManager.I.SaveData.journal;
            for(int i=j.Count-1;i>=0;i--)AddLabel("• "+j[i],20,TextAlignmentOptions.Right,58);
            UiFactory.Button(content,"بازگشت",Refresh);
        }
        void Settings() {
            UiFactory.Clear(content);Header("تنظیمات");
            AddLabel("ذخیره‌سازی آفلاین روی دستگاه",22,TextAlignmentOptions.Center,54);
            UiFactory.Button(content,"ذخیره بازی",()=>{GameManager.I.Save();ShowNotice("بازی ذخیره شد.");},true);
            UiFactory.Button(content,"شروع زندگی جدید",()=>{GameManager.I.Reset();Welcome();});
            UiFactory.Button(content,"بازگشت",Refresh);
        }
        void ShowNotice(string message) { Debug.Log("[LIFEVERSE] "+message); }
    }
}
