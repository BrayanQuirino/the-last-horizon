using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastHorizon {
    public sealed class PocWorld : MonoBehaviour {
        public const float Length = 1800f;
        public GameObject vehicleVisualPrefab;
        public Shader litShader;
        public static float Center(float z) => 22 * Mathf.Sin(z / 106) + 9 * Mathf.Sin(z / 54);
        static float Edge(float z, float x) => Center(z) + x;
        Material Mat(string name, Color color, float smooth = .1f, float metallic = 0) {
            var shader = litShader ? litShader : Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            var m = new Material(shader) { name = name, color = color };
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", metallic);
            return m;
        }
        Material asphalt, stripe, yellow, gravel, grass, rock, ocean, trunk, leaves, paint, glass, rubber, alloy, tail, head;
        SimcadeCar car;
        void Awake() {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            QualitySettings.vSyncCount = 0;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.64f,.73f,.78f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .0031f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.57f,.59f,.62f);
            asphalt = Mat("Asphalt", new Color(.135f,.145f,.15f));
            stripe = Mat("Warm white", new Color(.87f,.86f,.79f));
            yellow = Mat("Centerline", new Color(.88f,.64f,.17f));
            gravel = Mat("Shoulder", new Color(.36f,.32f,.27f));
            grass = Mat("Dry coast", new Color(.37f,.40f,.21f));
            rock = Mat("Sandstone", new Color(.51f,.42f,.32f));
            ocean = Mat("Pacific", new Color(.07f,.33f,.45f), .8f);
            trunk = Mat("Bark", new Color(.24f,.17f,.12f));
            leaves = Mat("Pine", new Color(.11f,.24f,.15f));
            paint = Mat("Deep red", new Color(.58f,.028f,.045f), .83f,.7f);
            glass = Mat("Tinted glass", new Color(.05f,.09f,.13f), .9f,.3f);
            rubber = Mat("Rubber", new Color(.035f,.038f,.04f));
            alloy = Mat("Alloy", new Color(.46f,.48f,.5f), .67f,.85f);
            tail = Mat("Tail lights", new Color(.87f,.03f,.04f),.5f);
            head = Mat("Headlights", new Color(.75f,.84f,.9f),.6f);
            Lighting();
            CreateRoute();
            CreateCar();
            var camera = new GameObject("Follow camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RenderSettings.fogColor;
            camera.fieldOfView = 65;
            camera.nearClipPlane = .12f;
            camera.farClipPlane = 850;
            camera.gameObject.AddComponent<AudioListener>();
            camera.transform.position = car.transform.TransformPoint(new Vector3(0,2.65f,-6.3f));
            camera.transform.LookAt(car.transform.position + car.transform.forward*10);
            camera.gameObject.AddComponent<ChaseCamera>().target = car.transform;
            PocHud.Create(car, camera.GetComponent<ChaseCamera>());
        }
        void Lighting() {
            var sun = new GameObject("Pacific afternoon").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f,.88f,.71f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(35,-38,0);
            RenderSettings.sun = sun;
        }
        // Build continuous strips using a shared sample grid; collider only when needed.
        void Strip(string name, float left, float right, Func<float,float,float> height, Material mat, bool collider, float step = 5) {
            int rows = Mathf.CeilToInt((Length + 100) / step) + 1;
            var v = new Vector3[rows * 2];
            var uv = new Vector2[v.Length];
            var ix = new int[(rows - 1) * 6];
            for (int i = 0; i < rows; i++) {
                float z = i * step - 50;
                v[i*2] = new Vector3(Edge(z,left),height(z,left),z);
                v[i*2+1] = new Vector3(Edge(z,right),height(z,right),z);
                uv[i*2] = new Vector2(0,z/5); uv[i*2+1] = new Vector2(1,z/5);
                if (i == rows-1) continue;
                int a=i*2, k=i*6;
                ix[k]=a; ix[k+1]=a+2; ix[k+2]=a+1;
                ix[k+3]=a+1; ix[k+4]=a+2; ix[k+5]=a+3;
            }
            var mesh = new Mesh { name = name, vertices = v, triangles = ix, uv = uv };
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var go = new GameObject(name, typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(transform);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (collider) go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }
        void CreateRoute() {
            Strip("Highway",-5.7f,5.7f,(z,x)=>0,asphalt,true,2);
            Strip("Left shoulder",-7,-5.7f,(z,x)=>-.015f,gravel,true);
            Strip("Right shoulder",5.7f,7,(z,x)=>-.015f,gravel,true);
            Strip("Left white line",-5.42f,-5.29f,(z,x)=>.018f,stripe,false,2);
            Strip("Right white line",5.29f,5.42f,(z,x)=>.018f,stripe,false,2);
            Strip("Double yellow A",-.19f,-.07f,(z,x)=>.02f,yellow,false,2);
            Strip("Double yellow B",.07f,.19f,(z,x)=>.02f,yellow,false,2);
            Strip("Coastal verge",-13,-7,(z,x)=>Mathf.Lerp(-1.8f,-.015f,Mathf.InverseLerp(-13,-7,x)),grass,true);
            Strip("Cliff face",-40,-13,(z,x)=>Mathf.Lerp(-18,-1.8f,Mathf.InverseLerp(-40,-13,x)),rock,true);
            Strip("Inland verge",7,17,(z,x)=>Mathf.Lerp(-.015f,1.6f,Mathf.InverseLerp(7,17,x)),grass,true);
            Strip("Foothills",17,40,(z,x)=>Mathf.Lerp(1.6f,8+4*Mathf.Sin(z/65),Mathf.InverseLerp(17,40,x)),grass,false);
            for (int i=0;i<6;i++) {
                float left=40+i*35, right=left+35;
                Strip("Inland ridge "+i,left,right,(z,x)=>8 + (x-40)*.26f + 8*Mathf.Sin(z/63+x*.08f)+5*Mathf.Sin(z/27+x*.04f), i%2==0?grass:rock,false,10);
            }
            Part("Pacific ocean",PrimitiveType.Cube,new Vector3(-155,-20,Length/2),new Vector3(320,1,Length+300),ocean,transform,false);
            var rng = new System.Random(808);
            for(int z=25;z<Length;z+=22) {
                float x = Center(z)+20+(float)rng.NextDouble()*13;
                float baseY = 4;
                var t = new GameObject("Coastal pine").transform;
                t.SetParent(transform); t.position=new Vector3(x,baseY,z);
                float h=3.5f+(float)rng.NextDouble()*4;
                Part("Trunk",PrimitiveType.Cylinder,new Vector3(0,h*.36f,0),new Vector3(.26f,h*.36f,.26f),trunk,t,false);
                Part("Crown",PrimitiveType.Capsule,new Vector3(0,h*.75f,0),new Vector3(h*.42f,h*.55f,h*.42f),leaves,t,false);
            }
            // Safety barrier follows the coast edge.
            for(int z=8;z<Length;z+=12) {
                float x=Center(z)-6.45f;
                Part("Guardrail post",PrimitiveType.Cube,new Vector3(x,.58f,z),new Vector3(.18f,1.16f,.2f),alloy,transform,true);
                Vector3 a=new Vector3(x,.85f,z), b=new Vector3(Center(z+12)-6.45f,.85f,z+12);
                var rail=Part("Guardrail",PrimitiveType.Cube,(a+b)/2,new Vector3(.22f,.28f,Vector3.Distance(a,b)+.05f),alloy,transform,true);
                rail.transform.rotation=Quaternion.LookRotation(b-a);
            }
            Part("Finish gantry",PrimitiveType.Cube,new Vector3(Center(Length-25),4.8f,Length-25),new Vector3(13,.4f,.45f),alloy,transform,false);
        }
        static GameObject Part(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Transform parent, bool collider) {
            var go=GameObject.CreatePrimitive(type); go.name=name;
            go.transform.SetParent(parent,false); go.transform.localPosition=pos; go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=mat;
            if (!collider) Destroy(go.GetComponent<Collider>());
            return go;
        }
        static void Shell(string name,Transform parent,Material mat,float[,] sections) {
            int n=sections.GetLength(0), sides=8; var verts=new List<Vector3>(); var tris=new List<int>();
            for(int i=0;i<n;i++) {
                float z=sections[i,0],w=sections[i,1],lo=sections[i,2],hi=sections[i,3],d=hi-lo;
                Vector2[] ring={new Vector2(-w*.78f,lo),new Vector2(-w,lo+d*.25f),new Vector2(-w,hi-d*.25f),new Vector2(-w*.69f,hi),new Vector2(w*.69f,hi),new Vector2(w,hi-d*.25f),new Vector2(w,lo+d*.25f),new Vector2(w*.78f,lo)};
                foreach(var q in ring)verts.Add(new Vector3(q.x,q.y,z));
                if(i==0)continue;
                for(int j=0;j<sides;j++){int a=(i-1)*sides+j,b=(i-1)*sides+(j+1)%sides,c=i*sides+j,e=i*sides+(j+1)%sides;tris.AddRange(new[]{a,b,c,b,e,c});}
            }
            for(int j=1;j<sides-1;j++){tris.AddRange(new[]{0,j+1,j});int a=(n-1)*sides;tris.AddRange(new[]{a,a+j,a+j+1});}
            // Section order is clockwise viewed toward +Z; invert winding for outward normals.
            for(int i=0;i<tris.Count;i+=3){int q=tris[i+1];tris[i+1]=tris[i+2];tris[i+2]=q;}
            var mesh=new Mesh{name=name};mesh.SetVertices(verts);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=mat;
        }
        void CreateCar() {
            var root=new GameObject("Player sports coupe");
            root.transform.position=new Vector3(Center(12)+2.3f, .85f, 12);
            root.transform.rotation=Quaternion.LookRotation(new Vector3(Center(13)-Center(12),0,1));
            var rb=root.AddComponent<Rigidbody>();
            var box=root.AddComponent<BoxCollider>(); box.center=new Vector3(0,.12f,0); box.size=new Vector3(1.84f,.72f,4.25f);
            car=root.AddComponent<SimcadeCar>();
            if (vehicleVisualPrefab) Instantiate(vehicleVisualPrefab,root.transform);
            else {
                // Original placeholder silhouette; not a branded vehicle model.
                Shell("Body",root.transform,paint,new float[,] {
                    {-2.22f,.64f,-.20f,.17f},{-2.08f,.87f,-.23f,.32f},{-1.32f,.96f,-.26f,.38f},
                    {-.4f,.92f,-.26f,.32f},{.55f,.91f,-.26f,.32f},{1.35f,.95f,-.25f,.35f},
                    {2.04f,.82f,-.23f,.22f},{2.22f,.62f,-.16f,.09f}
                });
                Shell("Glazing",root.transform,glass,new float[,] {
                    {-1.42f,.67f,.32f,.35f},{-.77f,.66f,.32f,.79f},{-.44f,.64f,.32f,.90f},
                    {.22f,.64f,.32f,.86f},{.83f,.69f,.32f,.38f}
                });
                Shell("Roof",root.transform,paint,new float[,] {
                    {-.77f,.49f,.75f,.79f},{-.43f,.53f,.84f,.91f},{.18f,.53f,.81f,.87f},{.35f,.46f,.73f,.78f}
                });
                for(int side=-1;side<=1;side+=2) {
                    Part("Tail lamp",PrimitiveType.Cube,new Vector3(side*.64f,.19f,-2.18f),new Vector3(.48f,.16f,.07f),tail,root.transform,false);
                    Part("Head lamp",PrimitiveType.Cube,new Vector3(side*.64f,.15f,2.18f),new Vector3(.5f,.15f,.07f),head,root.transform,false);
                }
            }
            for(int i=0;i<4;i++) {
                float x=i%2==0?-.85f:.85f, z=i<2?1.27f:-1.27f;
                var wheel=new GameObject("Wheel "+i);
                wheel.transform.SetParent(root.transform,false);
                wheel.transform.localPosition=new Vector3(x,-.22f,z);
                var wc=wheel.AddComponent<WheelCollider>(); wc.radius=.34f; wc.mass=22; wc.suspensionDistance=.23f;
                wc.suspensionSpring=new JointSpring{spring=35000,damper=4800,targetPosition=.5f};
                car.wheels[i]=wc;
                var pivot=new GameObject("Wheel visual "+i).transform;
                pivot.SetParent(root.transform,false);
                var tire=Part("Tire",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.68f,.14f,.68f),rubber,pivot,false);
                tire.transform.localRotation=Quaternion.Euler(0,0,90);
                var rim=Part("Rim",PrimitiveType.Cylinder,new Vector3(i%2==0?-.14f:.14f,0,0),new Vector3(.44f,.021f,.44f),alloy,pivot,false);
                rim.transform.localRotation=Quaternion.Euler(0,0,90);
                car.visualWheels[i]=pivot;
            }
        }
    }
}
