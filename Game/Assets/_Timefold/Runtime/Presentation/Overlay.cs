using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Timefold {
public sealed class Overlay:MonoBehaviour,IOverlay {
    RectTransform safe,page,buttons;
    Image veil;
    TMP_Text title,task,prompt,caption,status;
    float expires;
    int row;bool big;
    public static readonly Color ink=new Color(.029f,.075f,.112f,.958f),ice=new Color(.43f,1,.91f),white=new Color(.95f,.951f,.88f),gold=new Color(1,.726f,.338f);
    public Action Click;
    public bool Large{set=>big=value;}
    static RectTransform Rect(Transform parent,string name,float x,float y,float width,float height,float ax=0,float ay=1){
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(ax,ay);
        r.sizeDelta=new Vector2(width,height);r.anchoredPosition=new Vector2(x,y);return r;
    }
    static void Fill(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
    static Image Tint(RectTransform r,Color c){var im=r.gameObject.AddComponent<Image>();im.color=c;im.raycastTarget=false;return im;}
    static TMP_Text Type(RectTransform r,string text,float size,Color color,TextAlignmentOptions align=TextAlignmentOptions.Left,bool bold=false){
        var tx=r.gameObject.AddComponent<TextMeshProUGUI>();tx.text=text;tx.fontSize=size;tx.color=color;
        tx.alignment=align;tx.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;tx.raycastTarget=false;
        tx.enableAutoSizing=true;tx.fontSizeMax=size;tx.fontSizeMin=size*.66f;return tx;
    }
    static TMP_Text Txt(Transform p,string text,float x,float y,float w,float h,float font,Color c,bool bold=false)=>
        Type(Rect(p,"Type",x,y,w,h),text,font,c,TextAlignmentOptions.Left,bold);
    public void Init(){
        new GameObject("Menu input",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        gameObject.AddComponent<GraphicRaycaster>();
        var scale=gameObject.AddComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1280,720);scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        safe=Rect(transform,"Safe bounds",0,0,1,1);Resize();
        veil=Tint(Rect(transform,"Fold",0,0,1,1),Color.clear); Fill(veil.rectTransform);veil.enabled=false;
    }
    void Resize(){
        var a=Screen.safeArea;if(a.width<1||a.height<1){Fill(safe);return;}
        safe.anchorMin=new Vector2(a.xMin/Screen.width,a.yMin/Screen.height);
        safe.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);
        safe.offsetMin=safe.offsetMax=Vector2.zero;
    }
    void Update(){if(caption && Time.unscaledTime>expires)caption.transform.parent.gameObject.SetActive(false);}
    public void Mask(float alpha,bool warm=false){
        veil.enabled=alpha>.001f;
        veil.color=warm?new Color(.85f,.992f,.98f,alpha):new Color(.018f,.049f,.082f,alpha);
    }
    void Clear(){
        if(page){page.gameObject.SetActive(false);Destroy(page.gameObject);}
        Resize();page=Rect(safe,"Screen",0,0,1,1);Fill(page);
        EventSystem.current.SetSelectedGameObject(null);row=0;
    }
    public void Panel(string name,string text="",bool main=false){
        Clear();
        var panel=Rect(page,"Deck",0,0,main?548:660,0);
        panel.anchorMax=new Vector2(0,1);panel.anchorMin=Vector2.zero;Tint(panel,ink);
        Tint(Rect(panel,"Pulse",56,-66,52,4),ice);
        Txt(panel,"A S T E R     /     R E S E A R C H    S T A T I O N",56,-85,458,26,16,ice,true);
        title=Txt(panel,name,51,-113,main?474:570,main?96:76,main?81:52,white,true);
        if(main)title.characterSpacing=3;
        float h=text.Length>180?237:text.Length>85?156:text==""?0:69;
        if(h>0)Txt(panel,text,58,main?-214:-191,main?429:547,h,big?27:22,white);
        buttons=Rect(panel,"Actions",56,-(main?322:211+h),main?429:546,380);
        Txt(panel,"+     20 YRS                                      TF    /    01",56,-659,480,32,15,new Color(.58f,.72f,.74f),true);
    }
    public void Item(string label,Action act,bool compact=false){
        float h=compact?48:57;
        float width=buttons.sizeDelta.x;
        var r=Rect(buttons,"Choose "+label,0,-row*h,width,h-6);
        var b=ButtonAt(r,label,act,false);
        if(row++==0)EventSystem.current.SetSelectedGameObject(b.gameObject);
    }
    Button ButtonAt(RectTransform r,string text,Action act,bool touch){
        var bg=Tint(r,Color.white);bg.raycastTarget=true;
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=bg;
        ColorBlock cb=b.colors;cb.normalColor=new Color(.087f,.175f,.215f,.97f);cb.selectedColor=cb.highlightedColor=new Color(.065f,.38f,.411f);cb.pressedColor=new Color(.48f,.34f,.14f);cb.fadeDuration=.13f;b.colors=cb;
        var label=Rect(r,"Verb",0,0,1,1);Fill(label);label.offsetMin=new Vector2(14,0);label.offsetMax=new Vector2(-14,0);
        Type(label,touch?text:"  "+text,big?26:21,white,touch?TextAlignmentOptions.Center:TextAlignmentOptions.Left,true);
        if(!touch)Tint(Rect(r,"Edge",0,0,3,r.sizeDelta.y),ice);
        b.onClick.AddListener(()=>{Click?.Invoke();act();});
        return b;
    }
    public void Hud(bool touch,bool left,Action<int> action){
        Clear();
        var strip=Rect(page,"Navigation",27,-24,522,93);Tint(strip,ink);
        Tint(Rect(strip,"Era",0,0,4,93),ice);
        title=Txt(strip,"",20,-9,482,31,big?23:18,ice,true);
        task=Txt(strip,"",20,-38,485,47,big?28:22,white);
        var msg=Rect(page,"ORI",0,-133,648,76,.5f,1);Tint(msg,ink);
        caption=Txt(msg,"",18,-6,612,62,big?26:22,white);msg.gameObject.SetActive(false);
        var label=Rect(page,"Interaction",0,51,516,62,.5f,0);Tint(label,ink);
        prompt=Type(Rect(label,"Action",8,-2,500,58),"",big?27:22,white,TextAlignmentOptions.Center,true);
        status=Type(Rect(page,"Status",0,12,700,33,.5f,0),"",17,gold,TextAlignmentOptions.Center,true);
        if(!touch){
            var hints=Rect(page,"Shortcuts",-27,-24,481,50,1,1);Tint(hints,ink);
            Type(Rect(hints,"Keys",14,-2,452,46),"[J]   JOURNAL       [H]   HINT       [ESC]   PAUSE",18,white,TextAlignmentOptions.Center,true);
        }
        else{
            for(int i=0;i<3;i++){
                int j=i;ButtonAt(Rect(page,"Tool",-24-136*i,-26,122,75,1,1),new[]{"Pause","Log","Hint"}[i],()=>action(j),true);
            }
            float ax=left?0:1;int sign=left?1:-1;
            ButtonAt(Rect(page,"Fold",sign*32,166,168,79,ax,0),"Shift",()=>action(3),true);
            ButtonAt(Rect(page,"Use",sign*32,48,192,104,ax,0),"Use",()=>action(4),true);
            var stick=Rect(page,"Move",-sign*54,59,158,158,1-ax,0);Tint(stick,new Color(.025f,.12f,.18f,.54f));
            Type(Rect(stick,"Stick",0,0,158,158),"MOVE",19,white,TextAlignmentOptions.Center,true);
        }
    }
    public void Guide(string location,string objective,string verb){
        if(!task)return;
        title.text=location;task.text=objective;prompt.text=verb;prompt.transform.parent.gameObject.SetActive(verb.Length>0);
    }
    public void Notice(string text){if(status)status.text=text;}
    public void Say(string line,float duration=5){
        if(!caption)return;caption.transform.parent.gameObject.SetActive(true);
        caption.text="<color=#75F8E2>ORI    </color>"+line;expires=Time.unscaledTime+duration;
    }
}
}
