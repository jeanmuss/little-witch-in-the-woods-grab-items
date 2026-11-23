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
 public static void Install(){ if(instance!=null)return; var g=new GameObject("WitchGrab"); UnityEngine.Object.DontDestroyOnLoad(g); instance=g.AddComponent<Panel>(); Debug.Log("[WitchGrab] Loaded 1.0.0"); }
 bool savedCursorVisible, cursorOwned; CursorLockMode savedCursorLock;
 bool open,english,typing; string search="",jump="1",status=""; int page; Rect window=new Rect(50,50,1000,720); List<CatalogEntry> catalog=new List<CatalogEntry>(); string category=""; Vector2 catScroll; Font font, titleZhFont, titleEnFont; GUIStyle label,button,box,titleStyle,titleShadow,speedWarningStyle; Texture2D background; InputIsolation isolation=new InputIsolation();
 string T(string zh,string en){return english?en:zh;}
 void Awake(){BindGameSpeedGuards();MovementSpeed.Load();english=PlayerPrefs.GetInt("WitchGrab.English",0)==1; UnityEngine.SceneManagement.SceneManager.activeSceneChanged+=SceneChanged;InputSystem.onBeforeUpdate+=BeforeInput;InputSystem.onEvent+=OnInput;}
 void OnDisable(){ResetGameSpeed();SetOpen(false);}
 void OnDestroy(){UnbindGameSpeedGuards();SetOpen(false);UnityEngine.SceneManagement.SceneManager.activeSceneChanged-=SceneChanged;InputSystem.onBeforeUpdate-=BeforeInput;InputSystem.onEvent-=OnInput;Restore();}
 PlayerInput inputOwner;
 float nextOwnerCheck;

 void Restore()
 {
     isolation.Release();
     inputOwner=null;
 }

 void OnInput(InputEventPtr e,InputDevice device)
 {
     if(!open || !(device is Mouse mouse) || (!e.IsA<StateEvent>() && !e.IsA<DeltaStateEvent>())) return;
     if(mouse.position.ReadValueFromEvent(e,out Vector2 position))Gate(position);
 }

 void BeforeInput()
 {
     if(open)Gate(Mouse.current==null?Vector2.zero:Mouse.current.position.ReadValue());
 }

 void Gate(Vector2 position)
 {
     if(!open)return;
     bool inside=window.Contains(new Vector2(position.x,Screen.height-position.y));
     isolation.Apply(inputOwner,inside);
 }

 void FindInputOwner()
 {
     inputOwner=UnityEngine.Object.FindObjectOfType<PlayerInput>();
     nextOwnerCheck=Time.unscaledTime+0.25f;
 }
 void SceneChanged(UnityEngine.SceneManagement.Scene oldScene,UnityEngine.SceneManagement.Scene newScene){ResetGameSpeed();SetOpen(false);} void SetOpen(bool value){
 if(value==open)return;
 open=value;typing=false;
 if(open){savedCursorVisible=Cursor.visible;savedCursorLock=Cursor.lockState;cursorOwned=true;EnsureCursor();FindInputOwner();BeforeInput();Reload();}
 else {Restore();if(cursorOwned){Cursor.lockState=savedCursorLock;Cursor.visible=savedCursorVisible;cursorOwned=false;}}
 }
 void EnsureCursor(){if(open&&Application.isFocused){if(Cursor.lockState!=CursorLockMode.None)Cursor.lockState=CursorLockMode.None;if(!Cursor.visible)Cursor.visible=true;}}
 void LateUpdate(){EnsureCursor();}
 void OnApplicationFocus(bool focus){if(focus)EnsureCursor();}
 void Update(){if(open&&Time.unscaledTime>=nextOwnerCheck)FindInputOwner();if(ownsGameSpeed && Time.unscaledTime>=nextGameSpeedCheck){nextGameSpeedCheck=Time.unscaledTime+0.2f;if(!CanAccelerate())ResetGameSpeed();}if(Keyboard.current!=null&&Keyboard.current.f10Key.wasPressedThisFrame)SetOpen(!open);}
 void Reload(){tasks.Refresh();try{RiskNames.Refresh();catalog=ItemCatalog.ReadConfiguredItems();var locale=LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(l=>l.Identifier.Code==(english?"en":"zh-Hans"))??LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(l=>l.Identifier.Code.StartsWith(english?"en":"zh"));var visible=new List<CatalogEntry>(catalog.Count);
 foreach(var e in catalog)
 {
     var rule=InventoryPredefinedRule.Default;
     string nameKey=rule.GetNameTableEntry(e.Definition);
     string name=ItemCatalog.Clean(StringTableResources.GetLocalizedStringSafe("Item",nameKey,locale));
     string description=ItemCatalog.Clean(StringTableResources.GetLocalizedStringSafe("Item",rule.GetDescriptionTableEntry(e.Definition),locale));
     if(!String.IsNullOrWhiteSpace(name)&&!ItemCatalog.IsMissingLocalization(name)&&name!=nameKey)
     {
         e.Name=name;
         e.NameFallback=false;
     }
     if(!String.IsNullOrWhiteSpace(description))e.Description=description;
     if(ItemCatalog.HideBrokenLocalization(e,nameKey))continue;
     e.Name=RiskNames.Apply(e.Id,e.Name);
     if(ItemCatalog.DisplayOnly(e)&&!e.Name.StartsWith("! "))e.Name="! "+e.Name;
     visible.Add(e);
 }
 Debug.Log("[WitchGrab] Removed entries with missing localization: "+(catalog.Count-visible.Count));
 catalog=visible;
 gifts.Read(catalog,locale);
 RebuildTabs();
 filteredItems=null;
 status=T("就绪","Ready");page=0;}catch(Exception ex){status=ex.Message;Debug.LogException(ex);}}
 void Styles(){if(background!=null)return;background=new Texture2D(1,1);background.SetPixel(0,0,new Color32(72,61,57,255));background.Apply();font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","Arial"},18);label=new GUIStyle(GUI.skin.label){font=font,fontSize=17,alignment=TextAnchor.MiddleCenter,wordWrap=false};label.normal.textColor=new Color32(239,224,197,255);button=new GUIStyle(GUI.skin.button){font=font,fontSize=16};box=new GUIStyle(GUI.skin.box);box.normal.background=background;PrepareHeaderStyles();}
 void OnGUI(){if(!open)return;Styles(); GUI.skin.font=font;window.width=Mathf.Min(1000,Screen.width-20);window.height=Mathf.Min(720,Screen.height-20);window.x=Mathf.Clamp(window.x,0,Screen.width-window.width);window.y=Mathf.Clamp(window.y,0,Screen.height-window.height);GUI.depth=-1000;window=GUI.Window(88471,window,Draw,"",box);}
 Rect worldSpeedRegion;
 void PrepareHeaderStyles()
 {
     titleZhFont=Font.CreateDynamicFontFromOSFont(new[]{"KaiTi","STKaiti","Microsoft YaHei"},30);
     titleEnFont=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Palatino Linotype","Arial"},28);
     titleStyle=new GUIStyle(label){fontStyle=FontStyle.Bold,fontSize=28};
     titleStyle.normal.textColor=new Color32(255,222,163,255);
     titleShadow=new GUIStyle(titleStyle);
     titleShadow.normal.textColor=new Color32(37,23,20,255);
     speedWarningStyle=new GUIStyle(box)
     {
         font=font,fontSize=15,alignment=TextAnchor.MiddleCenter,wordWrap=true,
         padding=new RectOffset(12,12,8,8)
     };
     speedWarningStyle.normal.textColor=new Color32(255,229,183,255);
 }

 void Draw(int id)
 {
     DrawContents();
     if(!worldSpeedRegion.Contains(Event.current.mousePosition))return;
     var warning=new GUIContent(T(
         "全局加速可能导致加载时漏掉任务素材或剧情触发。遇到异常时，请切回 1×。",
         "Global acceleration can cause quest assets or story triggers to be missed during loading. Switch back to 1× if this happens."));
     float width=Mathf.Min(window.width-24,420);
     float left=Mathf.Clamp(worldSpeedRegion.center.x-width/2,12,window.width-width-12);
     float height=speedWarningStyle.CalcHeight(warning,width);
     GUI.Box(new Rect(left,worldSpeedRegion.yMax+5,width,height),warning,speedWarningStyle);
 }
 void DrawContents(){float w=window.width,h=window.height;DrawHeader(w);DrawEasyFishing();if(DrawProgress(w,h))return;DrawSearch(w);var cats=catalogTabs;catScroll=GUI.BeginScrollView(new Rect(10,128,160,h-216),catScroll,new Rect(0,0,140,cats.Count*38));for(int i=0;i<cats.Count;i++){var c=cats[i];if(GUI.Button(new Rect(0,i*38,140,34),(c==category?"• ":"")+(c==""?T("全部物品","All items"):(c==TaskCategory?T("当前任务","Current Tasks"):(c==GiftCategory?T("送礼","Gift"):(c=="__furniture"?T("家具与装饰","Furniture & decor"):c=="__recipes"?T("图纸与配方","Blueprints & recipes"):CategoryText.Label(c,english))))),button)){category=c;page=0;filteredItems=null;if(c==TaskCategory)tasks.Refresh();if(c==GiftCategory)status=gifts.Error==null?T("最爱礼物 · 悬停查看 NPC","Loved gifts · Hover for NPCs"):T("礼物表读取失败 ","Gift data unavailable ")+gifts.Error;}}GUI.EndScrollView();var items=GetFilteredItems();int pages=Math.Max(1,(items.Count+19)/20);page=Mathf.Clamp(page,0,pages-1);float cw=(w-200)/5,ch=(h-244)/4;for(int i=0;i<20&&page*20+i<items.Count;i++){var e=items[page*20+i];Rect cell=new Rect(185+i%5*cw,134+i/5*ch,cw-6,ch-6);GUI.Box(cell,GUIContent.none);if(e.Icon!=null){Rect tr=e.Icon.textureRect;float size=Math.Min(cell.width-12,cell.height-35),ratio=tr.width/tr.height;float iw=ratio>1?size:size*ratio,ih=ratio>1?size/ratio:size;GUI.DrawTextureWithTexCoords(new Rect(cell.center.x-iw/2,cell.y+4,iw,ih),e.Icon.texture,new Rect(tr.x/e.Icon.texture.width,tr.y/e.Icon.texture.height,tr.width/e.Icon.texture.width,tr.height/e.Icon.texture.height));}GUI.Label(cell,new GUIContent("",Tooltip(e)));string name=e.Name;while(name.Length>2&&label.CalcSize(new GUIContent(name)).x>cell.width-6)name=name.Substring(0,name.Length-2)+"…";GUI.Label(new Rect(cell.x,cell.yMax-29,cell.width,26),name,label);if(Event.current.type==EventType.MouseDown&&cell.Contains(Event.current.mousePosition)&&(Event.current.button==0||Event.current.button==1)){Take(e,Event.current.button==0?1:10);Event.current.Use();}}
 if(category==TaskCategory){if(GUI.Button(new Rect(580,h-98,120,30),T("刷新","Refresh"),button)){tasks.Refresh();page=0;filteredItems=null;}status=!tasks.Valid?T("任务读取失败：","Task read failed: ")+tasks.Error:tasks.Active==0?T("没有激活任务","No active tasks"):T("激活任务 ","Active tasks ")+tasks.Active+T("，已识别物品 ",", identified items ")+tasks.Requirements.Count+T("，其他条件 ",", other conditions ")+tasks.Unsupported+(tasks.MissingOffers>0?T("，交付清单不可用 ",", unavailable offer lists ")+tasks.MissingOffers:"");}if(GUI.Button(new Rect(185,h-98,55,30),"◀",button))page=Math.Max(0,page-1);GUI.Label(new Rect(245,h-98,100,30),(page+1)+" / "+pages,label);if(GUI.Button(new Rect(350,h-98,55,30),"▶",button))page=Math.Min(pages-1,page+1);GUI.SetNextControlName("jump");jump=GUI.TextField(new Rect(420,h-98,55,30),jump);if(GUI.Button(new Rect(485,h-98,80,30),T("跳转","Go"),button)){int p;if(int.TryParse(jump,out p))page=Mathf.Clamp(p-1,0,pages-1);}GUI.Label(new Rect(15,h-61,w-30,25),category==TaskCategory ? T("仅列出已接且公开明确物品数量的任务；对话、脚本条件和未生成的交付清单无法读取。","Lists accepted tasks with explicit item quantities. Dialogue, scripts and ungenerated offers cannot be read.") : T("左键 +1 · 右键 +10 · 容量不足不添加","Left +1 · Right +10 · Full request must fit"),label);GUI.Label(new Rect(15,h-33,w-30,27),status,label);typing=GUI.GetNameOfFocusedControl()=="search"||GUI.GetNameOfFocusedControl()=="jump";if(!String.IsNullOrEmpty(GUI.tooltip)){float th=Math.Max(70,GUI.skin.box.CalcHeight(new GUIContent(GUI.tooltip),w-205));GUI.Box(new Rect(180,Math.Max(90,Event.current.mousePosition.y-th-5),w-205,th),GUI.tooltip);}GUI.DragWindow(new Rect(0,0,w-180,42));if(Event.current.isMouse&&new Rect(0,0,w,h).Contains(Event.current.mousePosition))Event.current.Use();}
 List<string> catalogTabs=new List<string>{"",TaskCategory,GiftCategory};
 List<CatalogEntry> filteredItems;

 void RebuildTabs()
 {
     catalogTabs=new List<string>{"",TaskCategory,GiftCategory};
     catalogTabs.AddRange(catalog.Select(entry=>entry.Category).Where(id=>id!="").Distinct()
         .OrderBy(SaveProgress.Order).ThenBy(SaveProgress.SortName,StringComparer.Ordinal));
 }

 List<CatalogEntry> GetFilteredItems()
 {
     if(filteredItems!=null)return filteredItems;
     var items=catalog.Where(entry=>ItemCatalog.Matches(entry,search));
     if(category==TaskCategory)items=items.Where(entry=>tasks.Valid&&tasks.Requirements.ContainsKey(entry.Id));
     else if(category==GiftCategory)items=items.Where(entry=>gifts.Recipients.ContainsKey(entry.Id));
     else if(category!="")items=items.Where(entry=>entry.Category==category);
     if(category=="__terrain")items=items.OrderBy(ItemCatalog.TerrainOrder);
     filteredItems=category=="Potion"||category=="Candy" ? ItemCatalog.DistinctBrews(items) : items.ToList();
     return filteredItems;
 }
 bool showProgress;
 Vector2 progressScroll;
 List<string> progressRows = new List<string>();
 bool DrawProgress(float width,float height)
 {
     if (GUI.Button(new Rect(12,52,148,32),showProgress ? T("返回取物","Items") : T("成就进度","Achievements"),button))
     {
         showProgress = !showProgress;
         progressScroll = Vector2.zero;
         if (showProgress) RefreshProgress();
     }
     if (!showProgress) return false;
     if (GUI.Button(new Rect(185,94,160,30),T("刷新进度","Refresh progress"),button)) RefreshProgress();
     progressScroll = GUI.BeginScrollView(new Rect(185,134,width-210,height-155),progressScroll,
         new Rect(0,0,width-235,progressRows.Count*29));
     for (int i=0;i<progressRows.Count;i++)
         GUI.Label(new Rect(0,i*29,width-245,27),progressRows[i],label);
     GUI.EndScrollView();
     GUI.DragWindow(new Rect(0,0,width-180,42));
     if (Event.current.isMouse && new Rect(0,0,width,height).Contains(Event.current.mousePosition)) Event.current.Use();
     return true;
 }

 void RefreshProgress()
 {
     try { progressRows = SaveProgress.Read(english); }
     catch (Exception ex) { progressRows = new List<string>{T("读取失败","Could not read progress")}; Debug.LogException(ex); }
 }
 static readonly float[] GameTimeScales={1f,2f,8f};
 bool ownsGameSpeed;
 float nextGameSpeedCheck;
 int gateFrame = -1;
 bool gateResult;

 void BindGameSpeedGuards()
 {
     PauseController.OnGameTimePause += ResetGameSpeed;
     PauseController.OnInputPause += ResetGameSpeed;
     PauseController.OnUnityTimePause += ResetGameSpeed;
     GameLevelTransistor.OnEnterGameLevelBegin += StopAccelerationOnTransition;
     GameLevelTransistor.OnExitGameLevelBegin += StopAccelerationOnTransition;
 }

 void UnbindGameSpeedGuards()
 {
     PauseController.OnGameTimePause -= ResetGameSpeed;
     PauseController.OnInputPause -= ResetGameSpeed;
     PauseController.OnUnityTimePause -= ResetGameSpeed;
     GameLevelTransistor.OnEnterGameLevelBegin -= StopAccelerationOnTransition;
     GameLevelTransistor.OnExitGameLevelBegin -= StopAccelerationOnTransition;
 }

 void StopAccelerationOnTransition(string level, GameObject actor) => ResetGameSpeed();

 void ResetGameSpeed()
 {
     gateFrame = -1;
     if(!ownsGameSpeed)return;
     ownsGameSpeed = false;
     // Unity-time pause resets to 1 on its own when the game resumes.
     if(!PauseController.IsUnityTimePaused) PauseController.TimeScale=1f;
 }

 bool CanAccelerate()
 {
     if(PauseController.IsUnityTimePaused || PauseController.IsGameTimePaused || PauseController.IsInputPaused
         || PixelCrushers.QuestMachine.QuestMachine.isLoadingGame
         || PixelCrushers.DialogueSystem.DialogueManager.isConversationActive) return false;
     if(gateFrame==Time.frameCount)return gateResult;
     gateFrame=Time.frameCount;
     gateResult=false;
     if(!UnityEngine.Object.FindObjectOfType<PlayerInput>())return false;
     try
     {
         gateResult=PixelCrushers.DialogueSystem.Lua.Run(
             "return Variable ~= nil and Variable['Prologue.PrologueComplete'] == true").AsBool;
     }
     catch(Exception ex)
     {
         Debug.LogWarning("[WitchGrab] Cannot check prologue completion: "+ex.Message);
     }
     return gateResult;
 }

 void SetGameSpeed(int index)
 {
     if(index==0){ResetGameSpeed();return;}
     if(!CanAccelerate())return;
     ownsGameSpeed=true;
     PauseController.TimeScale=GameTimeScales[index];
     nextGameSpeedCheck=Time.unscaledTime+0.2f;
 }
 static readonly string[] GameTimeLabels={"1×","2×","8×"};
 static readonly string[] MovementLabels={"1×","1.5×","2×"};

 void DrawHeader(float width)
 {
     string title=T("林中小女巫 综合助手","Little Witch in the Woods Assistant");
     Font headingFont=english?titleEnFont:titleZhFont;
     titleStyle.font=titleShadow.font=headingFont?headingFont:font;
     titleStyle.fontSize=titleShadow.fontSize=width>=740?28:22;
     GUI.Label(new Rect(49,7,width-96,37),title,titleShadow);
     GUI.Label(new Rect(48,5,width-96,37),title,titleStyle);
     if(GUI.Button(new Rect(width-48,8,36,30),"×",button))SetOpen(false);
     if(GUI.Button(new Rect(width-122,52,110,32),"中文 / EN",button))
     {
         english=!english;
         PlayerPrefs.SetInt("WitchGrab.English",english?1:0);
         Reload();
         if(showProgress)RefreshProgress();
     }
     // Fit both groups before the right-aligned language switch.
     float available=width-170;
     float groupWidth=Mathf.Min(246,available/2);
     float left=12+Mathf.Max(0,(available-groupWidth*2)*0.5f);
     DrawSpeedGroup(left,groupWidth,T("移动速度","Movement"),MovementLabels,MovementSpeed.Selection,true);
     bool canAccelerate=CanAccelerate();
     int selected=Array.FindIndex(GameTimeScales,v=>Mathf.Approximately(v,SunnySideUp.PauseController.TimeScale));
     worldSpeedRegion=new Rect(left+groupWidth+16,52,groupWidth,32);
     DrawSpeedGroup(worldSpeedRegion.x,groupWidth,canAccelerate ? T("游戏加速","Game speed") : T("暂不可加速","Unavailable"),GameTimeLabels,selected,false,!canAccelerate);
 }

 void DrawSpeedGroup(float left,float width,string title,string[] options,int selected,bool movement,bool paused=false)
 {
     float titleWidth=Mathf.Min(88,width*0.41f);
     float buttonWidth=(width-titleWidth)/options.Length;
     GUI.Label(new Rect(left,52,titleWidth,32),title,label);
     bool wasEnabled=GUI.enabled;
     GUI.enabled=wasEnabled&&!paused;
     for(int i=0;i<options.Length;i++)
     {
         if(!GUI.Toggle(new Rect(left+titleWidth+i*buttonWidth,52,buttonWidth-3,32),i==selected,options[i],button) || selected==i)
             continue;
         if(movement)MovementSpeed.Select(i);
         else SetGameSpeed(i);
     }
     GUI.enabled=wasEnabled;
 }

 void DrawSearch(float width)
 {
     GUI.SetNextControlName("search");
     string next=GUI.TextField(new Rect(185,94,width-200,30),search);
     if(next==search)return;
     search=next;
     page=0;
     filteredItems=null;
 }
 string Tooltip(CatalogEntry entry)
 {
     if(category==GiftCategory && !ItemCatalog.DisplayOnly(entry)) return String.Join(", ", gifts.Recipients[entry.Id]);
     string text = entry.Name+"\n"+(category==TaskCategory?tasks.Detail(entry.Id)+"\n":"")+entry.Description;
     if(category=="Fish" && gifts.CatFish.TryGetValue(entry.Id,out var cats)) text += "\n"+String.Join(T("、",", "),cats);
     if (ItemCatalog.RequiresManualBrewing(entry)) text += "\n"+T("任务需亲手调制 · 仅展示","Quest requires brewing · Display only");
     else if (ItemCatalog.DisplayOnly(entry)) text += "\n"+T("任务道具 · 仅展示","Quest item · Display only");
     return text;
 }
 public static bool EasyFishingEnabled => PlayerPrefs.GetInt("WitchGrab.EasyFishing",0) != 0;
 void DrawEasyFishing()
 {
     bool enabled=EasyFishingEnabled;
     bool selected=GUI.Toggle(new Rect(12,90,148,32),enabled,T("懒人钓鱼","Easy fishing"),button);
     if (selected == enabled) return;
     PlayerPrefs.SetInt("WitchGrab.EasyFishing",selected?1:0);
     PlayerPrefs.Save();
 }
 void Take(CatalogEntry e,int count){if(ItemCatalog.DisplayOnly(e))return;try{List<CapacityPlanner.Allocation> plan;string reason;if(!CapacityPlanner.TryPlan(e.Definition,count,out plan,out reason)){status=T("未添加：","Not added: ")+reason;return;}Transaction.Add(e.Definition,plan);status=e.Name+" +"+count;}catch(Exception ex){status=ex.Message;Debug.LogException(ex);}}
}}
