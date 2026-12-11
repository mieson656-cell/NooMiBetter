using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace NooMiBetter
{
    public sealed class NooMiBetterApp : MonoBehaviour
    {
        RagdollController gymnast;
        MultiplayerRelayClient multiplayer;
        ReplayRecorder replay;
        bool recordingReplay;
        Texture2D generatedSkin;
        Text scoreLabel,walletLabel,stateLabel,roomLabel;
        InputField roomInput,serverInput;
        readonly Dictionary<string,Transform> remotePlayers=new Dictionary<string,Transform>();
        Material gymnastMaterial;
        int coins,score,bestScore;
        bool airborne;
        float flightTime,nextNetworkSend,flightRotation,lastFlightAngle;
        SwingMotor swingMotor;
        LandingDetector landingDetector;
        GymnastCameraRig cameraRig;
        bool landingInProgress;
        bool trampolineMode;
        bool parallelBarsMode;
        MapWorkshop workshop;
        GameObject helpPanel,achievementsPanel;
        Text achievementsText;

        private void Awake()
        {
            if(FindObjectsOfType<NooMiBetterApp>().Length>1){Destroy(gameObject);return;}
            DontDestroyOnLoad(gameObject);coins=PlayerPrefs.GetInt("nmb_coins",0);bestScore=PlayerPrefs.GetInt("nmb_best_score",0);
        }
        private void Start()
        {
            PerformanceSettings.ApplyLowPower(PlayerPrefs.GetInt("nmb_low_power",0)==1);
            BuildWorld();BuildHud();
            replay=gameObject.AddComponent<ReplayRecorder>();replay.target=gymnast.Torso;replay.targets=gymnast.GetBodies();replay.enabled=false;
            ApplySkin();
            multiplayer=gameObject.AddComponent<MultiplayerRelayClient>();
            multiplayer.OnRemotePose+=OnRemotePose;
            multiplayer.serverUrl=PlayerPrefs.GetString("nmb_relay_url","http://127.0.0.1:8787");
            if(serverInput!=null)serverInput.text=multiplayer.serverUrl;
        }
        private Material Mat(Color color)
        {
            var shader=Shader.Find("Standard");if(shader==null)shader=Shader.Find("Universal Render Pipeline/Lit");
            var m=new Material(shader);m.color=color;return m;
        }
        private void BuildWorld()
        {
            Camera camera=Camera.main;
            if(camera==null){var go=new GameObject("Main Camera");go.tag="MainCamera";camera=go.AddComponent<Camera>();}
            camera.transform.position=new Vector3(0,2.2f,-8);camera.transform.rotation=Quaternion.Euler(8,0,0);
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.025f,.035f,.065f);
            RenderSettings.ambientLight=new Color(.65f,.68f,.78f);
            var lightGo=new GameObject("Key Light");var light=lightGo.AddComponent<Light>();
            light.type=LightType.Directional;light.intensity=1.15f;lightGo.transform.rotation=Quaternion.Euler(45,-25,0);
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Landing Mat";
            floor.transform.position=new Vector3(0,-1.35f,0);floor.transform.localScale=new Vector3(12,.25f,6);
            floor.GetComponent<Renderer>().material=Mat(new Color(.07f,.1f,.17f));
            foreach(float x in new[]{-2.3f,2.3f}){
                var post=GameObject.CreatePrimitive(PrimitiveType.Cube);post.name="Bar Support";
                post.transform.position=new Vector3(x,.1f,0);post.transform.localScale=new Vector3(.12f,2.7f,.12f);
                post.GetComponent<Renderer>().material=Mat(new Color(.28f,.34f,.45f));
            }
            var bar=GameObject.CreatePrimitive(PrimitiveType.Cylinder);bar.name="Training Bar";
            bar.transform.position=new Vector3(0,1.45f,0);bar.transform.rotation=Quaternion.Euler(0,0,90);
            bar.transform.localScale=new Vector3(.07f,2.3f,.07f);bar.GetComponent<Renderer>().material=Mat(new Color(.15f,.8f,1));
            bar.GetComponent<Collider>().enabled=false;
            gymnastMaterial=Mat(new Color(.55f,.3f,1));
            gymnast=gameObject.AddComponent<RagdollController>();gymnast.Build(new Vector3(0,.25f,0),transform,gymnastMaterial);
            swingMotor=gameObject.AddComponent<SwingMotor>();swingMotor.gymnast=gymnast;
            swingMotor.OnReleased+=HandleSwingReleased;
            landingDetector=gameObject.AddComponent<LandingDetector>();landingDetector.gymnast=gymnast;
            cameraRig=camera.gameObject.AddComponent<GymnastCameraRig>();cameraRig.target=gymnast.Torso.transform;
            workshop=gameObject.AddComponent<MapWorkshop>();
            BuildTrainingEquipment();
        }
        private void BuildTrainingEquipment()
        {
            foreach(float x in new[]{-1.6f,1.6f}){
                var supportA=GameObject.CreatePrimitive(PrimitiveType.Cube);supportA.name="Parallel Bar Support";
                supportA.transform.position=new Vector3(x,.7f,2.1f);supportA.transform.localScale=new Vector3(.1f,1.5f,.1f);
                supportA.GetComponent<Renderer>().material=Mat(new Color(.3f,.38f,.5f));
                var supportB=GameObject.CreatePrimitive(PrimitiveType.Cube);supportB.name="Parallel Bar Support";
                supportB.transform.position=new Vector3(x,.7f,3.3f);supportB.transform.localScale=new Vector3(.1f,1.5f,.1f);
                supportB.GetComponent<Renderer>().material=Mat(new Color(.3f,.38f,.5f));
            }
            foreach(float z in new[]{2.1f,3.3f}){
                var rail=GameObject.CreatePrimitive(PrimitiveType.Cylinder);rail.name="Parallel Bar";
                rail.transform.position=new Vector3(0,1.45f,z);rail.transform.rotation=Quaternion.Euler(0,0,90);
                rail.transform.localScale=new Vector3(.055f,1.65f,.055f);rail.GetComponent<Renderer>().material=Mat(new Color(.1f,.75f,.95f));
                rail.GetComponent<Collider>().enabled=false;
            }
            var pad=GameObject.CreatePrimitive(PrimitiveType.Cube);pad.name="Spring Trampoline";
            pad.transform.position=new Vector3(0,-1.12f,-2.1f);pad.transform.localScale=new Vector3(2.2f,.22f,1.4f);
            pad.GetComponent<Renderer>().material=Mat(new Color(.15f,.85f,.55f));
            var spring=pad.AddComponent<TrampolinePad>();spring.gymnast=gymnast;
        }
        private void BuildHud()
        {
            if(FindObjectOfType<EventSystem>()==null)new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var canvasGo=new GameObject("HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=canvasGo.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasGo.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1080,1920);
            scoreLabel=Label(canvas.transform,"SCORE  0",30,new Vector2(.5f,.96f),new Vector2(700,80));
            Label(canvas.transform,"BEST  "+bestScore+"  /  LANDINGS  "+PlayerPrefs.GetInt("nmb_landings",0),18,new Vector2(.5f,.865f),new Vector2(750,55)).name="Stats Label";
            walletLabel=Label(canvas.transform,"COINS  "+coins,24,new Vector2(.82f,.99f),new Vector2(300,70));
            stateLabel=Label(canvas.transform,"NOOMIBETTER  /  RAGDOLL TRAINING",22,new Vector2(.5f,.90f),new Vector2(950,70));
            Button(canvas.transform,"FLIP",new Vector2(.17f,.14f),new Vector2(220,105),Flip);
            Button(canvas.transform,"GRAB / RELEASE",new Vector2(.5f,.14f),new Vector2(390,105),ToggleGrab);
            Button(canvas.transform,"RESET",new Vector2(.83f,.14f),new Vector2(220,105),ResetPlayer);
            var pumpButton=Button(canvas.transform,"PUMP",new Vector2(.18f,.25f),new Vector2(210,82),Pump);
            var pumpHold=pumpButton.gameObject.AddComponent<HoldActionButton>();pumpHold.gymnast=gymnast;pumpHold.action=HoldActionButton.HoldAction.Pump;
            var tuckButton=Button(canvas.transform,"TUCK",new Vector2(.5f,.25f),new Vector2(210,82),TuckHint);
            var tuckHold=tuckButton.gameObject.AddComponent<HoldActionButton>();tuckHold.gymnast=gymnast;tuckHold.action=HoldActionButton.HoldAction.Tuck;
            Button(canvas.transform,"RELEASE L",new Vector2(.18f,.34f),new Vector2(210,78),ReleaseLeft);
            Button(canvas.transform,"RELEASE R",new Vector2(.82f,.34f),new Vector2(210,78),ReleaseRight);
            Button(canvas.transform,"NEXT MAP SLOT",new Vector2(.5f,.34f),new Vector2(250,72),NextMapSlot);
            Button(canvas.transform,"LOW POWER",new Vector2(.5f,.075f),new Vector2(330,75),TogglePerformance);
            roomInput=Input(canvas.transform,"ROOM CODE",new Vector2(.5f,.045f),new Vector2(300,70));
            Button(canvas.transform,"CREATE ROOM",new Vector2(.22f,.045f),new Vector2(260,75),CreateRoom);
            Button(canvas.transform,"JOIN",new Vector2(.78f,.045f),new Vector2(180,75),JoinRoom);
            roomLabel=Label(canvas.transform,"MULTIPLAYER: OFFLINE",18,new Vector2(.5f,.005f),new Vector2(850,60));
            serverInput=Input(canvas.transform,"https://your-relay.example",new Vector2(.38f,.20f),new Vector2(620,70));
            Button(canvas.transform,"SET SERVER",new Vector2(.82f,.20f),new Vector2(230,75),SetRelayUrl);
            Button(canvas.transform,"SKIN / SHOP",new Vector2(.2f,.82f),new Vector2(260,75),BuySkin);
            Button(canvas.transform,"TEXTURE LAB",new Vector2(.8f,.82f),new Vector2(260,75),GenerateSkin);
            Button(canvas.transform,"REPLAY",new Vector2(.5f,.82f),new Vector2(220,75),ToggleReplay);
            Button(canvas.transform,"WORKSHOP",new Vector2(.5f,.72f),new Vector2(260,72),ToggleWorkshop);
            Button(canvas.transform,"ADD BLOCK",new Vector2(.2f,.65f),new Vector2(230,70),AddWorkshopBlock);
            Button(canvas.transform,"SAVE MAP",new Vector2(.5f,.65f),new Vector2(230,70),SaveWorkshop);
            Button(canvas.transform,"LOAD MAP",new Vector2(.8f,.65f),new Vector2(230,70),LoadWorkshop);
            Button(canvas.transform,"ROTATE BLOCK",new Vector2(.2f,.49f),new Vector2(260,70),RotateWorkshopBlock);
            Button(canvas.transform,"DELETE BLOCK",new Vector2(.8f,.49f),new Vector2(260,70),DeleteWorkshopBlock);
            Button(canvas.transform,"SIZE -",new Vector2(.2f,.42f),new Vector2(220,65),ShrinkWorkshopBlock);
            Button(canvas.transform,"SIZE +",new Vector2(.8f,.42f),new Vector2(220,65),GrowWorkshopBlock);
            Button(canvas.transform,"CLEAR MAP",new Vector2(.5f,.42f),new Vector2(240,65),ClearWorkshopMap);
            Button(canvas.transform,"HIGH BAR",new Vector2(.18f,.57f),new Vector2(230,72),SetHighBar);
            Button(canvas.transform,"PARALLEL BARS",new Vector2(.5f,.57f),new Vector2(270,72),SetParallelBars);
            Button(canvas.transform,"TRAMPOLINE",new Vector2(.82f,.57f),new Vector2(230,72),SetTrampoline);
            Button(canvas.transform,"HELP",new Vector2(.93f,.90f),new Vector2(150,62),ToggleHelp);
            Button(canvas.transform,"BADGES",new Vector2(.08f,.90f),new Vector2(170,62),ToggleAchievements);
            BuildHelpPanel(canvas.transform);
            BuildAchievementsPanel(canvas.transform);
        }
        private void BuildHelpPanel(Transform canvas)
        {
            helpPanel=new GameObject("Help Panel",typeof(RectTransform),typeof(Image));
            helpPanel.transform.SetParent(canvas,false);
            var rect=helpPanel.GetComponent<RectTransform>();
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(900,1080);
            helpPanel.GetComponent<Image>().color=new Color(.025f,.045f,.085f,.98f);
            Label(helpPanel.transform,"NOOMIBETTER — QUICK GUIDE",34,new Vector2(.5f,.91f),new Vector2(820,90));
            Label(helpPanel.transform,
                "HIGH BAR: GRAB / RELEASE, then hold PUMP to build swing.\n"+
                "PARALLEL BARS: switch mode; each hand grips its own rail.\n"+
                "TRAMPOLINE: bounce, tuck and flip before landing.\n\n"+
                "TOUCH: hold PUMP or TUCK. RELEASE L / R controls each hand.\n"+
                "FLIP adds rotation. RESET returns to the selected mode.\n\n"+
                "WORKSHOP: enable it, tap the floor to add blocks, tap a block to select,\n"+
                "drag to move; use ROTATE, SIZE and DELETE. Save into one of five slots.\n\n"+
                "REPLAY: tap once to record, tap again to play the full-body run.\n"+
                "LANDINGS award points and coins. Perfect landings earn the best reward.",
                23,new Vector2(.5f,.53f),new Vector2(820,620));
            Button(helpPanel.transform,"CLOSE",new Vector2(.5f,.10f),new Vector2(300,82),ToggleHelp);
            helpPanel.SetActive(false);
        }
        private void ToggleHelp()
        {
            if(helpPanel!=null)helpPanel.SetActive(!helpPanel.activeSelf);
        }
        private void BuildAchievementsPanel(Transform canvas)
        {
            achievementsPanel=new GameObject("Achievements Panel",typeof(RectTransform),typeof(Image));
            achievementsPanel.transform.SetParent(canvas,false);
            var rect=achievementsPanel.GetComponent<RectTransform>();
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(820,760);
            achievementsPanel.GetComponent<Image>().color=new Color(.025f,.045f,.085f,.98f);
            Label(achievementsPanel.transform,"TRAINING BADGES",34,new Vector2(.5f,.88f),new Vector2(740,80));
            achievementsText=Label(achievementsPanel.transform,"",25,new Vector2(.5f,.52f),new Vector2(740,420));
            Button(achievementsPanel.transform,"CLOSE",new Vector2(.5f,.12f),new Vector2(280,78),ToggleAchievements);
            achievementsPanel.SetActive(false);
            RefreshAchievements();
        }
        private void RefreshAchievements()
        {
            if(achievementsText==null)return;
            int landings=PlayerPrefs.GetInt("nmb_landings",0);
            achievementsText.text="LANDINGS: "+landings+"   PERFECT: "+PlayerPrefs.GetInt("nmb_perfect_landings",0)+"\n\n"+
                BadgeLine("FIRST LANDING","first_landing")+
                BadgeLine("10 LANDINGS","ten_landings")+
                BadgeLine("50 LANDINGS","fifty_landings")+
                BadgeLine("PERFECT LANDING","perfect_landing")+
                BadgeLine("5 PERFECT LANDINGS","five_perfects");
        }
        private string BadgeLine(string title,string id)
        {
            return (AchievementTracker.IsUnlocked(id)?"[UNLOCKED] ":"[LOCKED] ")+title+"\n";
        }
        private void ToggleAchievements()
        {
            if(achievementsPanel==null)return;
            RefreshAchievements();
            achievementsPanel.SetActive(!achievementsPanel.activeSelf);
        }
        private Text Label(Transform parent,string value,int size,Vector2 anchor,Vector2 dimensions)
        {
            var go=new GameObject("Label",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.sizeDelta=dimensions;
            var t=go.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text=value;t.fontSize=size;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;return t;
        }
        private UnityEngine.UI.Button Button(Transform parent,string title,Vector2 anchor,Vector2 dimensions,UnityEngine.Events.UnityAction action)
        {
            var go=new GameObject(title,typeof(RectTransform),typeof(Image),typeof(UnityEngine.UI.Button));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.sizeDelta=dimensions;
            var image=go.GetComponent<Image>();image.color=new Color(.1f,.17f,.29f,.96f);
            var button=go.GetComponent<UnityEngine.UI.Button>();button.targetGraphic=image;button.onClick.AddListener(action);
            var label=Label(go.transform,title,20,new Vector2(.5f,.5f),dimensions);label.rectTransform.sizeDelta=dimensions;
            return button;
        }
        private InputField Input(Transform parent,string placeholder,Vector2 anchor,Vector2 dimensions)
        {
            var go=new GameObject("Room Code Input",typeof(RectTransform),typeof(Image),typeof(InputField));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.sizeDelta=dimensions;
            go.GetComponent<Image>().color=new Color(.08f,.1f,.16f,.98f);
            var field=go.GetComponent<InputField>();
            var text=Label(go.transform,"",20,new Vector2(.5f,.5f),dimensions);text.color=Color.white;
            field.textComponent=text;field.characterLimit=6;field.contentType=InputField.ContentType.Alphanumeric;
            field.placeholder=Label(go.transform,placeholder,17,new Vector2(.5f,.5f),dimensions);field.placeholder.color=new Color(.65f,.68f,.75f);
            return field;
        }
        private void ApplySkin()
        {
            if(gymnastMaterial!=null)Destroy(gymnastMaterial);
            gymnastMaterial=Mat(CosmeticShop.CurrentColor);
            if(generatedSkin!=null)gymnastMaterial.mainTexture=generatedSkin;
            gymnast.SetMaterial(gymnastMaterial);
        }
        private void BuySkin()
        {
            if(CosmeticShop.PurchaseNext()){
                coins=LocalProfile.Coins;walletLabel.text="COINS  "+coins;ApplySkin();
                stateLabel.text="COSMETIC UNLOCKED";
            }else stateLabel.text="NOT ENOUGH COINS — NEXT SKIN";
        }
        private void GenerateSkin()
        {
            if(generatedSkin!=null)Destroy(generatedSkin);
            generatedSkin=TexturePatternGenerator.Create(128,128,CosmeticShop.CurrentColor,Color.white,Random.Range(0,99999));
            gymnastMaterial.mainTexture=generatedSkin;gymnast.SetMaterial(gymnastMaterial);
            stateLabel.text="TEXTURE LAB — PATTERN APPLIED";
        }
        private void SetHighBar(){trampolineMode=false;parallelBarsMode=false;ResetPlayer();stateLabel.text="HIGH BAR MODE — GRAB AND BUILD MOMENTUM";}
        private void SetParallelBars(){
            trampolineMode=false;parallelBarsMode=true;gymnast.SetParallelBarsMode(true);
            airborne=false;flightTime=0;flightRotation=0;landingInProgress=false;landingDetector.Arm();
            stateLabel.text="PARALLEL BARS — GRAB, SWING AND RELEASE";
        }
        private void SetTrampoline(){trampolineMode=true;parallelBarsMode=false;ResetPlayer();stateLabel.text="TRAMPOLINE MODE — BOUNCE AND FLIP";}
        private void ToggleWorkshop(){workshop.Toggle();stateLabel.text=workshop.Active?"WORKSHOP ACTIVE — ADD OBSTACLES":"TRAINING MODE";}
        private void AddWorkshopBlock(){workshop.AddObstacle();stateLabel.text="WORKSHOP BLOCKS: "+workshop.Count;}
        private void NextMapSlot(){workshop.NextSlot();stateLabel.text="MAP SLOT "+(workshop.SelectedSlot+1)+" / 5";}
        private void SaveWorkshop(){workshop.SaveMap();stateLabel.text="MAP SLOT "+(workshop.SelectedSlot+1)+" SAVED";}
        private void LoadWorkshop(){workshop.LoadMap();stateLabel.text="MAP SLOT "+(workshop.SelectedSlot+1)+" — "+workshop.Count+" BLOCKS";}
        private void RotateWorkshopBlock(){workshop.RotateSelected();stateLabel.text="SELECTED BLOCK ROTATED";}
        private void DeleteWorkshopBlock(){workshop.DeleteSelected();stateLabel.text="BLOCK DELETED";}
        private void ShrinkWorkshopBlock(){workshop.ScaleSelected(.85f);stateLabel.text="BLOCK RESIZED";}
        private void GrowWorkshopBlock(){workshop.ScaleSelected(1.15f);stateLabel.text="BLOCK RESIZED";}
        private void ClearWorkshopMap(){workshop.ClearMap();stateLabel.text="MAP CLEARED";}
        private void ToggleReplay()
        {
            if(!recordingReplay){replay.Begin();recordingReplay=true;stateLabel.text="REPLAY RECORDING";}
            else{
                replay.End();recordingReplay=false;
                if(replay.Frames.Count>1){replay.BeginPlayback();stateLabel.text="PLAYING FULL-BODY REPLAY";StartCoroutine(PlayReplay());}
                else stateLabel.text="REPLAY TOO SHORT — TRY AGAIN";
            }
        }
        private IEnumerator PlayReplay()
        {
            var frames=replay.Frames;
            for(int i=0;i<frames.Count;i++){
                replay.ApplyFrame(i);
                yield return new WaitForSecondsRealtime(1f/Mathf.Clamp(replay.sampleRate,1f,60f));
            }
            replay.EndPlayback();
            stateLabel.text="REPLAY FINISHED";
        }
        private void ToggleGrab()
        {
            if(trampolineMode){stateLabel.text="GRAB IS ONLY AVAILABLE ON THE BARS";return;}
            if(gymnast.IsAttached){ReleaseBoth();}
            else{gymnast.Grab();landingDetector.Arm();stateLabel.text="GRABBED — PUMP TO BUILD SPEED";}
        }
        private void HandleSwingReleased()
        {
            if(airborne)return;
            airborne=true;flightTime=0f;flightRotation=0f;
            lastFlightAngle=gymnast.Torso.rotation.eulerAngles.z;landingInProgress=false;
            landingDetector.Arm();stateLabel.text="RELEASED — CONTROL YOUR LANDING";
        }
        private void ReleaseBoth()
        {
            gymnast.Release();airborne=true;flightTime=0f;flightRotation=0f;
            lastFlightAngle=gymnast.Torso.rotation.eulerAngles.z;landingInProgress=false;
            landingDetector.Arm();stateLabel.text="RELEASED — CONTROL YOUR LANDING";
        }
        private void ReleaseLeft()
        {
            if(gymnast.IsLeftAttached){if(gymnast.IsRightAttached)gymnast.ReleaseLeft();else ReleaseBoth();}
            else gymnast.GrabLeft();
            if(!gymnast.IsAttached && !airborne)ReleaseBoth();
        }
        private void ReleaseRight()
        {
            if(gymnast.IsRightAttached){if(gymnast.IsLeftAttached)gymnast.ReleaseRight();else ReleaseBoth();}
            else gymnast.GrabRight();
            if(!gymnast.IsAttached && !airborne)ReleaseBoth();
        }
        private void Pump(){gymnast.Pump(1f);stateLabel.text="PUMP — BUILDING MOMENTUM";}
        private void ToggleTuck(){gymnast.SetTucked(!gymnast.IsTucked);stateLabel.text=gymnast.IsTucked?"TUCK POSITION":"EXTENDED POSITION";}
        private void TuckHint(){stateLabel.text="HOLD TUCK TO PULL YOUR LEGS IN";}
        private void Flip(){gymnast.ApplyTrick(1f);stateLabel.text="FORWARD ROTATION";}
        private void ResetPlayer()
        {
            if(trampolineMode){
                gymnast.ResetBodyFree(new Vector3(0,.5f,-2.1f));airborne=true;
                lastFlightAngle=gymnast.Torso.rotation.eulerAngles.z;
            }else if(parallelBarsMode){
                gymnast.SetParallelBarsMode(true);airborne=false;
            }else{
                gymnast.ResetBody(new Vector3(0,.25f,0));airborne=false;
            }
            flightTime=0;flightRotation=0;landingInProgress=false;landingDetector.Arm();
            stateLabel.text=trampolineMode?"TRAMPOLINE READY":"READY";
        }
        private void TogglePerformance()
        {
            bool low=PlayerPrefs.GetInt("nmb_low_power",0)==0;PerformanceSettings.ApplyLowPower(low);
            stateLabel.text=low?"LOW POWER 30 FPS":"PERFORMANCE 60 FPS";
        }
        private void SetRelayUrl()
        {
            string value=(serverInput.text??"").Trim().TrimEnd('/');
            if(!(value.StartsWith("https://")||value.StartsWith("http://"))){roomLabel.text="SERVER URL MUST START WITH HTTP(S)";return;}
            PlayerPrefs.SetString("nmb_relay_url",value);PlayerPrefs.Save();
            multiplayer.serverUrl=value;multiplayer.Leave();roomLabel.text="RELAY SERVER SAVED";
        }
        private void CreateRoom(){StartCoroutine(multiplayer.CreateRoom(code=>{if(!string.IsNullOrEmpty(code)){roomInput.text=code;roomLabel.text="ROOM "+code+" — SHARE THIS CODE";}else roomLabel.text="ROOM CREATION FAILED";}));}
        private void JoinRoom(){StartCoroutine(multiplayer.JoinRoom(roomInput.text,ok=>roomLabel.text=ok?"JOINED ROOM "+multiplayer.RoomCode:"COULD NOT JOIN ROOM"));}
        private void OnRemotePose(RoomPose pose)
        {
            if(!remotePlayers.TryGetValue(pose.playerId,out var avatar)){
                var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Remote Player";
                go.GetComponent<Renderer>().material=Mat(new Color(1,.45f,.25f,.7f));avatar=go.transform;
                remotePlayers[pose.playerId]=avatar;
            }
            avatar.position=Vector3.Lerp(avatar.position,new Vector3(pose.x,pose.y,pose.z),.65f);
            avatar.rotation=Quaternion.Slerp(avatar.rotation,new Quaternion(pose.qx,pose.qy,pose.qz,pose.qw),.65f);
        }
        private IEnumerator ResetAfterLanding(){yield return new WaitForSeconds(1.35f);ResetPlayer();}
        private void Update()
        {
            if(airborne && !landingInProgress){
                flightTime+=Time.deltaTime;
                float angle=gymnast.Torso.rotation.eulerAngles.z;
                flightRotation+=Mathf.Abs(Mathf.DeltaAngle(lastFlightAngle,angle));
                lastFlightAngle=angle;
                if(landingDetector.CheckLanding()){
                    LandingGrade grade;
                    int points=TrickScorer.Calculate(flightTime,flightRotation,gymnast.LowestPartVerticalSpeed,out grade);
                    int reward=grade==LandingGrade.Perfect?20:grade==LandingGrade.Clean?10:2;
                    coins+=reward;score+=points;
                    bool hadPerfectBadge=AchievementTracker.IsUnlocked("perfect_landing");
                    int landings=AchievementTracker.CountLanding(grade==LandingGrade.Perfect);
                    RefreshAchievements();
                    if(score>bestScore){bestScore=score;PlayerPrefs.SetInt("nmb_best_score",bestScore);PlayerPrefs.Save();}
                    LocalProfile.AddCoins(reward);
                    walletLabel.text="COINS  "+coins;scoreLabel.text="SCORE  "+score+"  /  BEST  "+bestScore;
                    var stats=GameObject.Find("Stats Label");
                    if(stats!=null){var statsText=stats.GetComponent<Text>();if(statsText)statsText.text="BEST  "+bestScore+"  /  LANDINGS  "+landings;}
                    stateLabel.text=(!hadPerfectBadge&&AchievementTracker.IsUnlocked("perfect_landing"))?"BADGE UNLOCKED: PERFECT LANDING":grade.ToString().ToUpperInvariant()+" LANDING  +"+points+" PTS";
                    landingInProgress=true;StartCoroutine(ResetAfterLanding());
                }
            }
            if(multiplayer!=null && multiplayer.Connected && Time.unscaledTime>=nextNetworkSend){
                nextNetworkSend=Time.unscaledTime+.05f;multiplayer.SendPose(gymnast.Torso.transform);
            }
        }
    }
    public static class NooMiBetterBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot(){if(Object.FindObjectOfType<NooMiBetterApp>()==null)new GameObject("NooMiBetterRoot").AddComponent<NooMiBetterApp>();}
    }
}
