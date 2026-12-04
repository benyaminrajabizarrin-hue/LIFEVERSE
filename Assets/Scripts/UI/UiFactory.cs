using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RTLTMPro;

namespace LifeVerse {
    public static class UiFactory {
        public static readonly Color Navy=new Color32(17,27,44,255);
        public static readonly Color Panel=new Color32(29,43,64,255);
        public static readonly Color Gold=new Color32(242,190,92,255);
        public static readonly Color White=new Color32(240,243,248,255);

        public static RTLTextMeshPro Label(Transform parent,string value,int size,TextAlignmentOptions alignment=TextAlignmentOptions.Right) {
            var go=new GameObject("RTL Label",typeof(RectTransform),typeof(RTLTextMeshPro));
            go.transform.SetParent(parent,false);
            var t=go.GetComponent<RTLTextMeshPro>();
            t.text=value; t.fontSize=size; t.color=White; t.alignment=alignment;\n            var persianFont=Resources.Load<TMP_FontAsset>("NotoSansArabic SDF");\n            if(persianFont!=null) t.font=persianFont;
            t.enableWordWrapping=true; t.isRightToLeftText=true; t.Farsi=true;
            var le=go.AddComponent<LayoutElement>(); le.preferredHeight=size*2.15f;
            return t;
        }
        public static Button Button(Transform parent,string value,System.Action click,bool primary=false) {
            var go=new GameObject("Button",typeof(RectTransform),typeof(Image),typeof(Button));
            go.transform.SetParent(parent,false);
            go.GetComponent<Image>().color=primary?Gold:new Color32(48,66,91,255);
            var b=go.GetComponent<Button>(); b.onClick.AddListener(()=>click?.Invoke());
            var label=Label(go.transform,value,24,TextAlignmentOptions.Center);
            var rt=label.rectTransform;rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=new Vector2(10,4);rt.offsetMax=new Vector2(-10,-4);
            var r=go.GetComponent<RectTransform>();r.sizeDelta=new Vector2(0,68);
            go.AddComponent<LayoutElement>().preferredHeight=68;
            label.color=primary?Navy:White;
            return b;
        }
        public static void Clear(Transform parent) {
            for(int i=parent.childCount-1;i>=0;i--) Object.Destroy(parent.GetChild(i).gameObject);
        }
    }
}
