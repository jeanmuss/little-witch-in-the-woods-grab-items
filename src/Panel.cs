using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.Core.DataStructures;
using SunnySideUp;
using SunnySideUp.Core.ContentDatabase;
using SunnySideUp.Core.ContentDatabase.Localization;
namespace WitchGrab {
public sealed class Panel : MonoBehaviour {
 const string GiftCategory="__gifts"; Gifts gifts=new Gifts(); static Panel instance; const string TaskCategory="__current_tasks"; CurrentTasks tasks=new CurrentTasks();
 public static void Install(){ if(instance!=null)return; var g=new GameObject("WitchGrab"); UnityEngine.Object.DontDestroyOnLoad(g); instance=g.AddComponent<Panel>(); Debug.Log("[WitchGrab] Loaded 0.1.8"); }
 bool savedCursorVisible, cursorOwned; CursorLockMode savedCursorLock;
 bool open,english,typing; string search="",jump="1",status=""; int page; Rect window=new Rect(50,50,1000,720); List<CatalogEntry> catalog=new List<CatalogEntry>(); string category=""; Vector2 catScroll; Font font; GUIStyle label,button,box; Texture2D background; InputIsolation isolation=new InputIsolation();
 string T(string zh,string en){return english?en:zh;}
 void Awake(){MovementSpeed.Load();english=PlayerPrefs.GetInt("WitchGrab.English",0)==1; UnityEngine.SceneManagement.SceneManager.activeSceneChanged+=SceneChanged;InputSystem.onBeforeUpdate+=BeforeInput;InputSystem.onEvent+=OnInput;}
 void OnDisable(){SetOpen(false);}
 void OnDestroy(){SetOpen(false);UnityEngine.SceneManagement.SceneManager.activeSceneChanged-=SceneChanged;InputSystem.onBeforeUpdate-=BeforeInput;InputSystem.onEvent-=OnInput;Restore();}
 void Restore(){isolation.Release();}
 void OnInput(InputEventPtr e,InputDevice device){if(device is Mouse&&(e.IsA<StateEvent>()||e.IsA<DeltaStateEvent>())){Vector2 p;if(Mouse.current.position.ReadValueFromEvent(e,out p))Gate(p);}}
 void BeforeInput(){Gate(Mouse.current==null?Vector2.zero:Mouse.current.position.ReadValue());}
 void Gate(Vector2 p){if(!open)return;bool hit=window.Contains(new Vector2(p.x,Screen.height-p.y));isolation.Apply(UnityEngine.Object.FindObjectOfType<PlayerInput>(),hit);}
 void SceneChanged(UnityEngine.SceneManagement.Scene oldScene,UnityEngine.SceneManagement.Scene newScene){SetOpen(false);} void SetOpen(bool value){
 if(value==open)return;
 open=value;typing=false;
 if(open){savedCursorVisible=Cursor.visible;savedCursorLock=Cursor.lockState;cursorOwned=true;EnsureCursor();BeforeInput();Reload();}
 else {Restore();if(cursorOwned){Cursor.lockState=savedCursorLock;Cursor.visible=savedCursorVisible;cursorOwned=false;}}
 }
 void EnsureCursor(){if(open&&Application.isFocused){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
 void LateUpdate(){EnsureCursor();}
 void OnApplicationFocus(bool focus){if(focus)EnsureCursor();}
 void Update(){if(Keyboard.current!=null&&Keyboard.current.f10Key.wasPressedThisFrame)SetOpen(!open);}
 void Reload(){tasks.Refresh();try{RiskNames.Refresh();catalog=ItemCatalog.ReadConfiguredItems();var locale=LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(l=>l.Identifier.Code==(english?"en":"zh-Hans"))??LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(l=>l.Identifier.Code.StartsWith(english?"en":"zh"));gifts.Read(catalog,locale);int missing=0; foreach(var e in catalog){var r=InventoryPredefinedRule.Default;string n=StringTableResources.GetLocalizedStringSafe("Item",r.GetNameTableEntry(e.Definition),locale);string d=StringTableResources.GetLocalizedStringSafe("Item",r.GetDescriptionTableEntry(e.Definition),locale);if(!String.IsNullOrWhiteSpace(n)&&!n.Contains("No translation")&&!n.Contains(r.GetNameTableEntry(e.Definition)))e.Name=ItemCatalog.Clean(n);else missing++;e.Description=ItemCatalog.Clean(d);e.Name=RiskNames.Apply(e.Id,e.Name);}Debug.Log("[WitchGrab] Locale="+(locale==null?"missing":locale.Identifier.Code)+" fallback="+missing);status=T("就绪","Ready");page=0;}catch(Exception ex){status=ex.Message;Debug.LogException(ex);}}
 void Styles(){if(background!=null)return;background=new Texture2D(1,1);background.SetPixel(0,0,new Color32(72,61,57,255));background.Apply();font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","Arial"},18);label=new GUIStyle(GUI.skin.label){font=font,fontSize=17,alignment=TextAnchor.MiddleCenter,wordWrap=false};label.normal.textColor=new Color32(239,224,197,255);button=new GUIStyle(GUI.skin.button){font=font,fontSize=16};box=new GUIStyle(GUI.skin.box);box.normal.background=background;}
 void OnGUI(){if(!open)return;EnsureCursor();Styles(); GUI.skin.font=font;window.width=Mathf.Min(1000,Screen.width-20);window.height=Mathf.Min(720,Screen.height-20);window.x=Mathf.Clamp(window.x,0,Screen.width-window.width);window.y=Mathf.Clamp(window.y,0,Screen.height-window.height);GUI.depth=-1000;window=GUI.Window(88471,window,Draw,"",box);}
 void Draw(int id){float w=window.width,h=window.height;GUI.Label(new Rect(15,8,450,32),T("小魔女 · 取物面板  [F10]","Witch · Item catalog  [F10]"),label);if(GUI.Button(new Rect(w-170,8,110,30),"中文 / EN",button)){english=!english;PlayerPrefs.SetInt("WitchGrab.English",english?1:0);Reload();}if(GUI.Button(new Rect(w-50,8,35,30),"×",button)){SetOpen(false);}GUI.SetNextControlName("search");string next=GUI.TextField(new Rect(185,52,w-440,32),search);if(next!=search){search=next;page=0;} DrawSpeed(w);DrawTime(w);var cats=catalog.Select(x=>x.Category).Distinct().OrderBy(x=>x=="__furniture"?1:x=="__recipes"?2:0).ThenBy(x=>x).ToList();cats.Insert(0,GiftCategory);cats.Insert(0,TaskCategory);cats.Insert(0,"");catScroll=GUI.BeginScrollView(new Rect(10,52,160,h-140),catScroll,new Rect(0,0,140,cats.Count*38));for(int i=0;i<cats.Count;i++){var c=cats[i];if(GUI.Button(new Rect(0,i*38,140,34),(c==category?"• ":"")+(c==""?T("全部物品","All items"):(c==TaskCategory?T("当前任务","Current Tasks"):(c==GiftCategory?T("送礼","Gift"):(c=="__furniture"?T("家具与装饰","Furniture & decor"):c=="__recipes"?T("图纸与配方","Blueprints & recipes"):CategoryText.Label(c,english))))),button)){category=c;page=0;if(c==TaskCategory)tasks.Refresh();if(c==GiftCategory)status=gifts.Error==null?T("最爱礼物 · 悬停查看 NPC","Loved gifts · Hover for NPCs"):T("礼物表读取失败 ","Gift data unavailable ")+gifts.Error;}}GUI.EndScrollView();var items=catalog.Where(e=>(category==""||(category==TaskCategory?tasks.Valid&&tasks.Requirements.ContainsKey(e.Id):category==GiftCategory?gifts.Recipients.ContainsKey(e.Id):e.Category==category))&&ItemCatalog.Matches(e,search)).ToList();int pages=Math.Max(1,(items.Count+19)/20);page=Mathf.Clamp(page,0,pages-1);float cw=(w-200)/5,ch=(h-205)/4;for(int i=0;i<20&&page*20+i<items.Count;i++){var e=items[page*20+i];Rect cell=new Rect(185+i%5*cw,95+i/5*ch,cw-6,ch-6);GUI.Box(cell,GUIContent.none);if(e.Icon!=null){Rect tr=e.Icon.textureRect;float size=Math.Min(cell.width-12,cell.height-35),ratio=tr.width/tr.height;float iw=ratio>1?size:size*ratio,ih=ratio>1?size/ratio:size;GUI.DrawTextureWithTexCoords(new Rect(cell.center.x-iw/2,cell.y+4,iw,ih),e.Icon.texture,new Rect(tr.x/e.Icon.texture.width,tr.y/e.Icon.texture.height,tr.width/e.Icon.texture.width,tr.height/e.Icon.texture.height));}GUI.Label(cell,new GUIContent("",Tooltip(e)));string name=e.Name;while(name.Length>2&&label.CalcSize(new GUIContent(name)).x>cell.width-6)name=name.Substring(0,name.Length-2)+"…";GUI.Label(new Rect(cell.x,cell.yMax-29,cell.width,26),name,label);if(Event.current.type==EventType.MouseDown&&cell.Contains(Event.current.mousePosition)&&(Event.current.button==0||Event.current.button==1)){Take(e,Event.current.button==0?1:10);Event.current.Use();}}
 if(category==TaskCategory){if(GUI.Button(new Rect(580,h-98,120,30),T("刷新","Refresh"),button)){tasks.Refresh();page=0;}status=!tasks.Valid?T("任务读取失败：","Task read failed: ")+tasks.Error:tasks.Active==0?T("没有激活任务","No active tasks"):T("激活任务 ","Active tasks ")+tasks.Active+T("，已识别物品 ",", identified items ")+tasks.Requirements.Count+T("，其他条件 ",", other conditions ")+tasks.Unsupported+(tasks.MissingOffers>0?T("，交付清单不可用 ",", unavailable offer lists ")+tasks.MissingOffers:"");}if(GUI.Button(new Rect(185,h-98,55,30),"◀",button))page=Math.Max(0,page-1);GUI.Label(new Rect(245,h-98,100,30),(page+1)+" / "+pages,label);if(GUI.Button(new Rect(350,h-98,55,30),"▶",button))page=Math.Min(pages-1,page+1);GUI.SetNextControlName("jump");jump=GUI.TextField(new Rect(420,h-98,55,30),jump);if(GUI.Button(new Rect(485,h-98,80,30),T("跳转","Go"),button)){int p;if(int.TryParse(jump,out p))page=Mathf.Clamp(p-1,0,pages-1);}GUI.Label(new Rect(15,h-61,w-30,25),category==TaskCategory ? T("仅列出已接且公开明确物品数量的任务；对话、脚本条件和未生成的交付清单无法读取。","Lists accepted tasks with explicit item quantities. Dialogue, scripts and ungenerated offers cannot be read.") : T("左键 +1 · 右键 +10 · 容量不足不添加","Left +1 · Right +10 · Full request must fit"),label);GUI.Label(new Rect(15,h-33,w-30,27),status,label);typing=GUI.GetNameOfFocusedControl()=="search"||GUI.GetNameOfFocusedControl()=="jump";if(!String.IsNullOrEmpty(GUI.tooltip)){float th=Math.Max(70,GUI.skin.box.CalcHeight(new GUIContent(GUI.tooltip),w-205));GUI.Box(new Rect(180,Math.Max(90,Event.current.mousePosition.y-th-5),w-205,th),GUI.tooltip);}GUI.DragWindow(new Rect(0,0,w-180,42));if(Event.current.isMouse&&new Rect(0,0,w,h).Contains(Event.current.mousePosition))Event.current.Use();}
 float? previousTimeScale;
 void DrawTime(float width)
 {
     bool paused = SunnySideUp.PauseController.IsUnityTimePaused;
     bool enabled = GUI.enabled;
     GUI.enabled = enabled && !paused;
     if (!paused && previousTimeScale.HasValue && !Mathf.Approximately(SunnySideUp.PauseController.TimeScale,2f)) previousTimeScale = null;
     if (GUI.Button(new Rect(width-340,8,158,30),
         previousTimeScale.HasValue ? T("恢复游戏时间","Restore game time") : T("游戏加速 2×","Game speed 2×"),button))
     {
         if (previousTimeScale.HasValue)
         {
             SunnySideUp.PauseController.TimeScale = previousTimeScale.Value;
             previousTimeScale = null;
         }
         else
         {
             previousTimeScale = SunnySideUp.PauseController.TimeScale;
             SunnySideUp.PauseController.TimeScale = 2f;
         }
     }
     GUI.enabled = enabled;
 }
 string Tooltip(CatalogEntry entry)
 {
     if(category==GiftCategory) return String.Join(", ", gifts.Recipients[entry.Id]);
     string text = entry.Name+"\n"+(category==TaskCategory?tasks.Detail(entry.Id)+"\n":"")+entry.Description;
     if(category=="Fish" && gifts.CatFish.TryGetValue(entry.Id,out var cats)) text += "\n"+String.Join(T("、",", "),cats);
     return text;
 }
 void DrawSpeed(float width)
 {
     GUI.Label(new Rect(width-243,52,72,32),T("移动速度","Speed"),label);
     string[] labels={"1×","1.5×","2×"};
     for(int i=0;i<labels.Length;i++)
     {
         var rect=new Rect(width-169+i*53,52,50,32);
         if(GUI.Toggle(rect,MovementSpeed.Selection==i,labels[i],button))
             MovementSpeed.Select(i);
     }
 }
 void Take(CatalogEntry e,int count){try{List<CapacityPlanner.Allocation> plan;string reason;if(!CapacityPlanner.TryPlan(e.Definition,count,out plan,out reason)){status=T("未添加：","Not added: ")+reason;return;}Transaction.Add(e.Definition,plan);status=e.Name+" +"+count;}catch(Exception ex){status=ex.Message;Debug.LogException(ex);}}
}}




















