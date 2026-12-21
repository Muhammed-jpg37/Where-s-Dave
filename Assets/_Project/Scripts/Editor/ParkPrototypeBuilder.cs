// AI-assisted: written with Codex: editor script that builds the park map; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.AI;
using WhereIsDave.Core;

namespace WhereIsDave.EditorTools
{
    public static class ParkPrototypeBuilder
    {
        const string ScenePath="Assets/_Project/Scenes/ParkNeighborhoodPrototype.unity";
        const string DataPath="Assets/_Project/Scenes/ParkPrototypeNavMesh.asset";

        [MenuItem("Tools/Where's Dave/Build Park Prototype Gameplay")]
        public static void Build()
        {
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var level=GameObject.Find("Park Neighborhood");
            var ground=level.transform.Find("Ground");
            ground.localScale=new Vector3(140,1,140);
            foreach(var collider in level.GetComponentsInChildren<Collider>())
                if(collider.name is "Central park lawn" or "Tree crown" or "Crop")collider.enabled=false;
            foreach(var marker in Object.FindObjectsByType<StopMarker>())
                foreach(var collider in marker.GetComponentsInChildren<Collider>())
                    if(collider.name=="Stop decal")collider.enabled=false;
            var generated=level.transform.Find("Gameplay geometry");
            if(generated)Object.DestroyImmediate(generated.gameObject);
            generated=new GameObject("Gameplay geometry").transform;
            generated.SetParent(level.transform,false);
            var green=level.transform.Find("Tree crown").GetComponent<Renderer>().sharedMaterial;
            var wood=level.transform.Find("Park bench seat").GetComponent<Renderer>().sharedMaterial;
            var west=level.transform.Find("West cottage")??level.transform.Find("Kaelen's house");
            west.name="Kaelen's house";
            var agentType=NeighborhoodBuilder.FindDaveAgentTypeId();

            GameObject Block(string title,Vector3 point,Vector3 size,Material material)
            {
                var box=GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name=title;
                box.transform.SetParent(generated,false);
                box.transform.localPosition=point;
                box.transform.localScale=size;
                box.GetComponent<Renderer>().sharedMaterial=material;
                return box;
            }

            for(int side=-1;side<=1;side+=2)
            {
                Block("Boundary hedge",new Vector3(side*69,1.1f,0),new Vector3(2,2.2f,138),green);
                Block("Boundary hedge",new Vector3(0,1.1f,side*69),new Vector3(140,2.2f,2),green);
            }

            var greenhouse=level.transform.Find("Aleric's greenhouse");
            var glass=greenhouse.GetComponent<Renderer>().sharedMaterial;
            greenhouse.GetComponent<Renderer>().enabled=false;
            greenhouse.GetComponent<Collider>().enabled=false;
            Block("Greenhouse back",new Vector3(41,1.3f,34),new Vector3(8,2.6f,.2f),glass);
            Block("Greenhouse west",new Vector3(37,1.3f,31),new Vector3(.2f,2.6f,6),glass);
            Block("Greenhouse east",new Vector3(45,1.3f,31),new Vector3(.2f,2.6f,6),glass);
            Block("Greenhouse south west",new Vector3(38.4f,1.3f,28),new Vector3(2.8f,2.6f,.2f),glass);
            Block("Greenhouse south east",new Vector3(43.6f,1.3f,28),new Vector3(2.8f,2.6f,.2f),glass);

            var porch=Block("Kaelen doorstep",ParkLayout.Home+Vector3.up*.04f,new Vector3(2,.13f,1.6f),wood);
            var label=new GameObject("Kaelen sign").AddComponent<TextMesh>();
            label.transform.SetParent(generated,false);
            label.transform.position=porch.transform.position+Vector3.up*1.3f+Vector3.right*.54f;
            label.transform.rotation=Quaternion.Euler(0,90,0);
            label.text="KAELEN";
            label.color=new Color(.99f,.92f,.73f);
            label.anchor=TextAnchor.MiddleCenter;
            label.fontSize=48;
            label.characterSize=.23f;
            label.gameObject.AddComponent<WorldLabel>().Configure(Shader.Find("WhereIsDave/World Text"));

            foreach(var center in ParkLayout.ShortcutCenters)
            {
                var hedge=Block("Cat passage hedge",center+Vector3.up*.7f,new Vector3(8,1.4f,.65f),green);
                var passage=new GameObject("Cat passage");
                passage.transform.SetParent(generated,false);
                passage.transform.position=center;
                var link=passage.AddComponent<NavMeshLink>();
                link.agentTypeID=agentType;
                link.area=NavMesh.GetAreaFromName("CatPath");
                link.startPoint=Vector3.back*1.5f;
                link.endPoint=Vector3.forward*1.5f;
                link.bidirectional=true;
                foreach(var offset in new[]{-1f,1f})
                {
                    var mouth=Block("Passage mouth",center+new Vector3(0,.18f,offset*.36f),new(1,.36f,.08f),wood);
                    mouth.GetComponent<Collider>().enabled=false;
                }
            }

            foreach(var point in ParkLayout.HideSpots)
                Block("Hide cover",point+new Vector3(.85f,.51f,0),new Vector3(.55f,1.03f,2.2f),green);
            var surface=level.GetComponent<NavMeshSurface>()??level.AddComponent<NavMeshSurface>();
            surface.agentTypeID=agentType;
            surface.collectObjects=CollectObjects.Children;
            surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            var data=surface.navMeshData;
            var asset=AssetDatabase.LoadAssetAtPath<NavMeshData>(DataPath);
            if(asset)
            {
                surface.RemoveData();
                EditorUtility.CopySerialized(data,asset);
                surface.navMeshData=asset;
                surface.AddData();
                EditorUtility.SetDirty(asset);
            }
            else AssetDatabase.CreateAsset(data,DataPath);

            foreach(var root in scene.GetRootGameObjects())
                if(root.name=="Dave" || root.name==GameSystemsBuilder.RootName || root.name=="Park anchors")
                    Object.DestroyImmediate(root);
            var anchors=new GameObject("Park anchors");
            void Anchor(LevelAnchorType type,Vector3 point)
            {
                var go=new GameObject(type.ToString());
                go.transform.SetParent(anchors.transform);
                go.transform.position=point;
                go.AddComponent<LevelAnchor>().SetType(type);
            }
            Anchor(LevelAnchorType.PlayerStart,ParkLayout.Start);
            Anchor(LevelAnchorType.KaelenDoor,ParkLayout.Home);
            PlayerRigBuilder.PlaceRig(scene,ParkLayout.Start+Vector3.up*.1f,20);
            var overhead=GameObject.Find("Prototype overhead").GetComponent<Camera>();
            overhead.enabled=false;
            overhead.tag="Untagged";
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(DaveBuilder.PrefabPath);
            var cat=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
            var stop=Object.FindObjectsByType<StopMarker>().Single(s=>s.Definition.mapNumber==1);
            cat.name="Dave";
            cat.transform.position=stop.Position;
            cat.AddComponent<DaveDirector>();

            GameSystemsBuilder.Wire(new GameObject(GameSystemsBuilder.RootName));
            if(!EditorBuildSettings.scenes.Any(s=>s.path==ScenePath))
                EditorBuildSettings.scenes=EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath,true)).ToArray();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            ParkDecor.Build(); // also builds the hedges
        }
    }
}
