// AI-assisted: written with Codex: editor script for the NavMesh areas of Dave's routes. See Docs/prompt_log.md.
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace WhereIsDave.EditorTools
{
    public static class DaveRoutes
    {
        public static void Layout(GameObject level)
        {
            if(!level.transform.Find("Street planting"))
            {
                var hedgeRoot=new GameObject("Street planting").transform;
                hedgeRoot.SetParent(level.transform,false);
                var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Greybox_Hedge.mat");
                void Hedge(float sign,params float[] spans)
                {
                    for(int i=0;i<spans.Length;i+=2)
                    {
                        var hedge=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        hedge.name="Street hedge";
                        hedge.transform.SetParent(hedgeRoot,false);
                        hedge.transform.localPosition=new Vector3((spans[i]+spans[i+1])/2,.9f,sign*4.32f);
                        hedge.transform.localScale=new Vector3(spans[i+1]-spans[i],1.6f,.5f);
                        hedge.GetComponent<Renderer>().sharedMaterial=mat;
                    }
                }
                Hedge(-1,-39,-28,-25,-11,-8,18,21,39);
                Hedge(1,-39,-24,-20,8,11,39);
            }
            if(level.transform.Find("Dave routes")) return;
            var parent=new GameObject("Dave routes").transform;
            parent.SetParent(level.transform,false);
            void Zone(string area,float x,float z,float width,float depth)
            {
                var obj=new GameObject(area);
                obj.transform.SetParent(parent,false);
                obj.transform.localPosition=new Vector3(x,0,z);
                var zone=obj.AddComponent<NavMeshModifierVolume>();
                zone.area=NavMesh.GetAreaFromName(area);
                zone.size=new Vector3(width,2,depth);
            }
            Zone("Street",0,0,80,8);
            foreach(int sign in new[]{-1,1})
            {
                Zone("Sidewalk",0,5*sign,80,2);
                Zone("Cover",0,7*sign,80,1.9f);
            }
            Zone("CatPath",0,-25,33,2);
            Zone("CatPath",16,-17,2,14);
            Zone("CatPath",6,20,20,2);
        }

        public static void BakeCurrent()
        {
            var level=GameObject.Find("Level");
            var scene=level.scene;
            if(scene.path!=NeighborhoodBuilder.ScenePath || scene.isDirty)
                throw new System.InvalidOperationException("Open a saved Neighborhood first.");
            Layout(level);
            var surface=level.GetComponent<NavMeshSurface>();
            var asset=surface.navMeshData;
            surface.BuildNavMesh();
            var fresh=surface.navMeshData;
            if(!fresh || !asset || fresh==asset) throw new System.InvalidOperationException("Invalid bake");
            surface.RemoveData();
            EditorUtility.CopySerialized(fresh,asset);
            surface.navMeshData=asset;
            surface.AddData();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        }
    }
}
