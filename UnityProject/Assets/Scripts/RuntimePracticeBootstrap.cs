using UnityEngine;

namespace Rahgeer.LaserWars
{
    // Builds a basic playable offline practice prototype without requiring hand-made prefabs.
    public sealed class RuntimePracticeBootstrap : MonoBehaviour
    {
        private PlayerMotor motor;
        private LaserWeapon weapon;
        private PlayerHealth playerHealth;
        private Transform playerRoot;
        private MatchDifficulty difficulty = MatchDifficulty.Normal;
        private GUIStyle titleStyle, infoStyle, buttonStyle;
        private readonly int botCount = 4;

        private void Start()
        {
            Application.targetFrameRate = 60;
            var oldCamera = Camera.main;
            if (oldCamera != null) Destroy(oldCamera.gameObject);
            if (FindObjectOfType<GameSession>() == null) new GameObject("GameSession").AddComponent<GameSession>();
            BuildArena();
            BuildPlayer();
            SpawnBots();
        }

        private void BuildArena()
        {
            MakeBlock("Arena Floor", new Vector3(0,-0.5f,0), new Vector3(34,1,34), new Color(.16f,.20f,.23f));
            MakeBlock("North Wall", new Vector3(0,1.5f,17), new Vector3(34,4,1), new Color(.12f,.17f,.20f));
            MakeBlock("South Wall", new Vector3(0,1.5f,-17), new Vector3(34,4,1), new Color(.12f,.17f,.20f));
            MakeBlock("East Wall", new Vector3(17,1.5f,0), new Vector3(1,4,34), new Color(.12f,.17f,.20f));
            MakeBlock("West Wall", new Vector3(-17,1.5f,0), new Vector3(1,4,34), new Color(.12f,.17f,.20f));
            for (int i=0;i<8;i++)
            {
                float x=(i%4)*7f-10.5f, z=(i/4)*10f-5f;
                MakeBlock("Cover "+i,new Vector3(x,.8f,z),new Vector3(2.4f,1.6f,2.4f),new Color(.28f,.34f,.36f));
            }
            var light=FindObjectOfType<Light>();
            if(light==null){var go=new GameObject("Sun");light=go.AddComponent<Light>();light.type=LightType.Directional;go.transform.rotation=Quaternion.Euler(50,-30,0);}
            light.intensity=1.15f;
            RenderSettings.ambientLight=new Color(.48f,.50f,.54f);
        }

        private GameObject MakeBlock(string name,Vector3 pos,Vector3 scale,Color color)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.position=pos;go.transform.localScale=scale;
            var r=go.GetComponent<Renderer>();r.material=new Material(Shader.Find("Standard"));r.material.color=color;return go;
        }

        private void BuildPlayer()
        {
            playerRoot=new GameObject("Player").transform;playerRoot.position=new Vector3(0,0,-11);
            var cc=playerRoot.gameObject.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.35f;cc.center=Vector3.up*.9f;
            motor=playerRoot.gameObject.AddComponent<PlayerMotor>();
            playerHealth=playerRoot.gameObject.AddComponent<PlayerHealth>();
            var cameraGo=new GameObject("Main Camera");cameraGo.tag="MainCamera";cameraGo.transform.SetParent(playerRoot);
            cameraGo.transform.localPosition=new Vector3(0,1.55f,0);cameraGo.transform.localRotation=Quaternion.identity;
            var cam=cameraGo.AddComponent<Camera>();cam.fieldOfView=70;cameraGo.AddComponent<AudioListener>();
            motor.Initialize(cc,cameraGo.transform);
            weapon=playerRoot.gameObject.AddComponent<LaserWeapon>();weapon.Initialize(cam);
        }

        private void SpawnBots()
        {
            for(int i=0;i<botCount;i++)
            {
                float angle=(Mathf.PI*2*i)/botCount;
                var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Practice Bot "+(i+1);
                go.transform.position=new Vector3(Mathf.Cos(angle)*9f,1f,Mathf.Sin(angle)*9f+2f);
                go.transform.localScale=new Vector3(.8f,1f,.8f);
                var renderer=go.GetComponent<Renderer>();renderer.material=new Material(Shader.Find("Standard"));renderer.material.color=new Color(.9f,.22f,.12f);
                Destroy(go.GetComponent<CapsuleCollider>());
                var cc=go.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.38f;cc.center=Vector3.zero;
                var hp=go.AddComponent<PlayerHealth>();hp.OnDefeated.AddListener(()=>{GameSession.Instance?.AddScore(100);Destroy(go);});
                go.AddComponent<UnrankedBot>().Initialize(playerRoot,cc,difficulty);
            }
        }

        private void Update()
        {
            if(playerHealth!=null && playerHealth.CurrentHealth<=0){playerHealth.RestoreHealth(100);playerRoot.position=new Vector3(0,0,-11);}
            Vector2 move=Vector2.zero;
            if(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow))move.y=1;
            if(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow))move.y=-1;
            if(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))move.x=-1;
            if(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))move.x=1;
            motor?.SetMoveInput(move);
            if(Input.touchCount>0)
            {
                for(int i=0;i<Input.touchCount;i++)
                {
                    Touch t=Input.GetTouch(i);
                    if(t.position.x>Screen.width*.42f && t.position.y>Screen.height*.22f && t.phase==TouchPhase.Moved)
                        motor?.SetLookInput(new Vector2(t.deltaPosition.x,t.deltaPosition.y));
                }
            }
        }

        private void OnGUI()
        {
            if(titleStyle==null)
            {
                titleStyle=new GUIStyle(GUI.skin.label);titleStyle.fontSize=23;titleStyle.fontStyle=FontStyle.Bold;titleStyle.normal.textColor=Color.white;
                infoStyle=new GUIStyle(GUI.skin.label);infoStyle.fontSize=16;infoStyle.normal.textColor=Color.white;
                buttonStyle=new GUIStyle(GUI.skin.button);buttonStyle.fontSize=17;buttonStyle.fontStyle=FontStyle.Bold;
            }
            float w=Screen.width,h=Screen.height,size=Mathf.Clamp(w*.13f,64,92);
            GUI.Box(new Rect(10,10,Mathf.Min(w-20,350),104),"");
            GUI.Label(new Rect(22,14,330,30),"RAHGEER LASER WARS",titleStyle);
            GUI.Label(new Rect(22,46,330,24),"UNRANKED BOT PRACTICE  •  OFFLINE",infoStyle);
            GUI.Label(new Rect(22,73,330,24),"HP: "+(playerHealth!=null?playerHealth.CurrentHealth:100)+"   SCORE: "+(GameSession.Instance!=null?GameSession.Instance.LocalPracticeScore:0),infoStyle);
            float px=20,py=h-size*2-20;
            bool moving=false;
            if(GUI.RepeatButton(new Rect(px+size,py,size,size),"▲",buttonStyle)){motor?.SetMoveInput(Vector2.up);moving=true;}
            if(GUI.RepeatButton(new Rect(px,py+size,size,size),"◀",buttonStyle)){motor?.SetMoveInput(Vector2.left);moving=true;}
            if(GUI.RepeatButton(new Rect(px+size,py+size,size,size),"▼",buttonStyle)){motor?.SetMoveInput(Vector2.down);moving=true;}
            if(GUI.RepeatButton(new Rect(px+size*2,py+size,size,size),"▶",buttonStyle)){motor?.SetMoveInput(Vector2.right);moving=true;}
            if(!moving && !Input.GetKey(KeyCode.W)&&!Input.GetKey(KeyCode.A)&&!Input.GetKey(KeyCode.S)&&!Input.GetKey(KeyCode.D))motor?.SetMoveInput(Vector2.zero);
            if(GUI.RepeatButton(new Rect(w-size-20,h-size-20,size,size),"FIRE",buttonStyle))weapon?.Fire();
            if(GUI.Button(new Rect(w-160,14,148,38),"RESET",buttonStyle)){GameSession.Instance?.ResetLocalPracticeScore();playerHealth?.RestoreHealth(100);}
            GUI.Label(new Rect(w-175,57,165,24),"DIFFICULTY: "+difficulty,infoStyle);
            if(GUI.Button(new Rect(w-175,84,50,34),"E",buttonStyle))SetDifficulty(0);
            if(GUI.Button(new Rect(w-120,84,50,34),"N",buttonStyle))SetDifficulty(1);
            if(GUI.Button(new Rect(w-65,84,50,34),"H",buttonStyle))SetDifficulty(2);
        }

        private void SetDifficulty(int value){difficulty=(MatchDifficulty)value;GameSession.Instance?.SetDifficulty(value);}
    }
}