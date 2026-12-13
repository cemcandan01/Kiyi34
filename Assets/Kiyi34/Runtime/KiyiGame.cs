using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Kiyi
{
    [DisallowMultipleComponent]
    public sealed class KiyiGame : MonoBehaviour
    {
        public Session State {get;private set;}
        public Camera View {get;private set;}
        public ProfileStore Store {get;private set;}
        public ChaseCamera Orbit {get;private set;}
        public HarbourRenderer Harbour {get;private set;}
        public bool Started {get;private set;}
        public float IntroSeconds {get;private set;}
        public bool Ready {get;private set;}
        public bool Stats {get;private set;}
        public bool Muted {get;private set;}
        readonly FrameSample timing=new FrameSample();
        public FrameSample Timing=>timing;
        public float Fps {get;private set;}
        public float Milliseconds {get;private set;}
        public int QualityChanges {get;private set;}
        public Profile Profile=>State.Save;
        public bool Front=>!Started;
        GameUI ui;
        AudioStreet audioStreet;
        Light sun;
        float accumulator,watch,nextSave,crest;
        int frames;
        bool focused=true;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void IfEmpty(){
            var scene=SceneManager.GetActiveScene();
            if(scene.path!=""||Object.FindFirstObjectByType<KiyiGame>()!=null)return;
            // Unity opens an untitled default scene on a clean clone.
            if(Camera.main!=null)Camera.main.gameObject.SetActive(false);
            foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))l.enabled=false;
            new GameObject("Kıyı 34").AddComponent<KiyiGame>();
        }
        GameObject Make(string id){
            var go=new GameObject(id);go.transform.SetParent(transform,false);return go;
        }
        void Awake(){
            Store=new ProfileStore(Application.persistentDataPath);
            State=new Session(Store.Load());
            View=Make("Boğaz • Kamera").AddComponent<Camera>();
            View.tag="MainCamera";View.nearClipPlane=.082f;
            View.allowHDR=false;View.clearFlags=CameraClearFlags.Skybox;
            View.useOcclusionCulling=false;
            View.renderingPath=RenderingPath.Forward;
            View.gameObject.AddComponent<AudioListener>();
            sun=Make("Güneş").AddComponent<Light>();sun.type=LightType.Directional;
            Harbour=new HarbourRenderer(View,sun);Harbour.Configure(Profile.low);
            Orbit=new ChaseCamera(View);Orbit.Unlock();
            ui=new GameUI(this);audioStreet=new AudioStreet(gameObject);
        }
        IEnumerator Start(){
            yield return Harbour.Warm();
            Ready=true;
            Debug.Log("Kıyı 34 hazır • "+Harbour.MeshCount+" model • "+Harbour.Vertices+" köşe");
        }
        public void Begin(bool reset){
            timing.Clear();if(reset)State=new Session();
            IntroSeconds=0;Started=true;Harbour.Configure(Profile.low);
            Orbit.Reset(State);nextSave=State.Time+32;
            if(!Store.HasProfile||reset)State.Show(Panel.Intro);
            else {State.Resume();State.Notify(Store.Recovered?"Yedek kayıt geri yüklendi":"Sahile döndün");}
            State.Checkpoint();
        }
        Session replay;
        public void ReplayIntro(){
            replay=new Session();
            replay.Show(Panel.Intro);
            IntroSeconds=0;
            PanelTo(Panel.Intro);
        }
        public void FinishIntro(){
            if(State.Page!=Panel.Intro)return;
            if(replay!=null){
                replay=null;State.Show(Panel.Journal);Orbit.Reset(State);return;
            }
            State.Resume();Orbit.Reset(State);
            State.Notify("WASD   Yürü      F   Bin      J   İşler      H   Kontroller",7);
        }
        public void Quality(){
            timing.Clear();Profile.low=!Profile.low;
            Harbour.Configure(Profile.low);QualityChanges++;
            if(Started)State.Checkpoint();
        }
        public void Mute(){Muted=!Muted;}
        public void Return(){
            var s=State;
            if(!Started)s.Show(Panel.Title);
            else if(s.Page==Panel.Heist)s.EndPuzzle(false);
            else if(s.Page==Panel.Paint)s.Show(Panel.Tuner);
            else if(s.Page==Panel.Shelf)s.Show(Panel.Journal);
            else if(s.Page==Panel.Settings||s.Page==Panel.Reset||s.Page==Panel.Help)s.Show(Panel.Pause);
            else s.Resume();
        }
        public void PanelTo(Panel page){
            Orbit.Unlock();State.Show(page);
        }
        static bool Down(KeyCode key)=>Input.GetKeyDown(key);
        static bool Key(KeyCode key)=>Input.GetKey(key);
        public void Quit(){
            Flush();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
            #else
            Application.Quit();
            #endif
        }
        void Commands(float dt){
            var s=State;
            if(s.Page!=Panel.Playing){
                if(Orbit.Locked)Orbit.Unlock();
                if(s.Page==Panel.Intro){
                    IntroSeconds+=dt;
                    if(Down(KeyCode.Return)||Down(KeyCode.Escape)||Down(KeyCode.Space)||IntroSeconds>=15)FinishIntro();
                    return;
                }
                if(s.Page==Panel.Lead){
                    if(Down(KeyCode.Escape))s.Resume();
                    else if(Down(KeyCode.Alpha1)||Down(KeyCode.Return))ui.Choose(false);
                    else if(Down(KeyCode.Alpha2))ui.Choose(true);
                    return;
                }
                if(s.Page==Panel.Heist){
                    s.Rhythm(dt);
                    if(Down(KeyCode.Space))s.Beat();
                }
                if(s.Page==Panel.Title&&Down(KeyCode.Return))Begin(false);
                else if((s.Page==Panel.Report||s.Page==Panel.Story)&&Down(KeyCode.Return))s.Resume();
                else if((s.Page==Panel.Report||s.Page==Panel.Story)&&(Down(KeyCode.Tab)||Down(KeyCode.L)))
                    PanelTo(Down(KeyCode.L)?Panel.Journal:Panel.Map);
                else if(s.Page==Panel.Journal&&Down(KeyCode.L))Return();
                else if((s.Page==Panel.Map&&(Down(KeyCode.Tab)||Down(KeyCode.M)))||
                        (s.Page==Panel.Phone&&Down(KeyCode.J))||
                        (s.Page!=Panel.Title&&Down(KeyCode.Escape)))Return();
                return;
            }
            if(Down(KeyCode.Escape)){PanelTo(Panel.Pause);return;}
            if(Down(KeyCode.J)){PanelTo(Panel.Phone);return;}
            if(Down(KeyCode.Tab)||Down(KeyCode.M)){PanelTo(Panel.Map);return;}
            if(Down(KeyCode.H)||Down(KeyCode.F1)){PanelTo(Panel.Help);return;}
            if(Down(KeyCode.L)){PanelTo(Panel.Journal);return;}
            if(Down(KeyCode.N)){Profile.music=!Profile.music;s.Checkpoint();s.Notify(Profile.music?"34 FM  /  Gece hattı":"Radyo kapalı");}
            if(Down(KeyCode.B)&&s.Ride==null){s.Armed=!s.Armed;s.Notify(s.Armed?"Darbe modu   •   Sol tık":"Serbest bakış");}
            if(Down(KeyCode.T))s.Heal();
            if(Down(KeyCode.G))s.Snatch();
            if(Down(KeyCode.F))s.ToggleRide();
            else if(Down(KeyCode.E))s.Use();
            else if(Down(KeyCode.R)){s.Recover();Orbit.Reset(s);}
            if(s.Page!=Panel.Playing){Orbit.Unlock();return;}
            Orbit.InputStep(s,dt);
            bool shift=Key(KeyCode.LeftShift)||Key(KeyCode.RightShift);
            var input=new Controls{
                Heading=Orbit.Heading,
                Steer=(Key(KeyCode.D)?1:0)-(Key(KeyCode.A)?1:0),
                Gas=(Key(KeyCode.W)?1:0)-(Key(KeyCode.S)?1:0),
                Climb=(shift?1:0)-(Key(KeyCode.LeftControl)||Key(KeyCode.RightControl)?1:0),
                Boost=shift,Handbrake=Key(KeyCode.Space),
                Attack=s.Armed&&(Key(KeyCode.K)||Input.GetMouseButton(0))
            };
            accumulator=Mathf.Min(accumulator+dt,Handling.Dt*12);
            while(accumulator>=Handling.Dt){
                s.Step(input,Handling.Dt);accumulator-=Handling.Dt;
                if(s.Page!=Panel.Playing){accumulator=0;Orbit.Unlock();break;}
            }
            if(s.Time>=nextSave){s.Checkpoint();nextSave=s.Time+32;}
        }
        void Update(){
            if(!Ready)return;
            float dt=Mathf.Min(.10f,Time.unscaledDeltaTime);
            if(Down(KeyCode.F3))Stats=!Stats;
            if(State.Page==Panel.Playing&&focused){
                if(Down(KeyCode.F8)){
                    if(timing.Running||timing.Complete)timing.Clear();
                    else{timing.Start();Stats=true;}
                }else if(timing.Running){
                    timing.Add(Time.unscaledDeltaTime);
                    if(timing.Complete)Debug.Log($"Kiyi34 | {Screen.width}x{Screen.height} | low {Profile.low} | {timing.Count} frames | mean {timing.AverageFps:F1} FPS | median {timing.Median:F2} ms | p99 {timing.P99:F2} ms | >33.33ms {timing.OverBudget}");
                }
            }
            if(focused)Commands(dt);
            if(Started)Store.Queue(State);
            audioStreet.Update(State,Muted||!focused);
            watch+=Time.unscaledDeltaTime;frames++;
            crest=Mathf.Max(crest,Time.unscaledDeltaTime);
            if(watch>=.55f){
                Fps=frames/watch;Milliseconds=crest*1000;watch=0;frames=0;crest=0;
            }
        }
        void LateUpdate(){
            if(!Ready)return;
            float extra=State.Page==Panel.Playing?accumulator:0;
            if(ui.Gallery){ui.Showcase();return;}
            if(State.Page==Panel.Intro||State.Page==Panel.Lead){
                var cut=replay??State;
                Orbit.Sequence(cut,IntroSeconds);
                Harbour.Render(cut,0,cut.Page==Panel.Intro?IntroSeconds:cut.Time,true);return;
            }
            if(Front)Orbit.Title(Time.unscaledTime);
            else Orbit.Drive(State,Mathf.Min(.1f,Time.unscaledDeltaTime),extra);
            Harbour.Render(State,extra,Front?Time.unscaledTime:State.Time,Front);
        }
        void OnGUI(){ui?.Paint();}
        void OnApplicationFocus(bool value){
            focused=value;
            if(!value&&Ready){
                Orbit.Unlock();
                if(State.Page==Panel.Playing)State.Show(Panel.Pause);
                Flush();
            }
        }
        void Flush(){
            if(!Started||State==null)return;
            State.Checkpoint();Store.Queue(State,true);
        }
        void OnApplicationQuit(){Flush();}
        void OnDestroy(){
            Flush();Orbit?.Unlock();ui?.Dispose();audioStreet?.Dispose();Harbour?.Dispose();
        }
    }
}
