using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kiyi.Editor
{
    public static class Build
    {
        const string SceneFile="Assets/Scenes/Istanbul.unity";
        [MenuItem("Kiyi 34/Istanbul sahnesini ac")]
        public static void Open(){
            if(!EditorApplication.isPlaying&&EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(SceneFile);
        }
        [MenuItem("Kiyi 34/Dogrula")]
        public static void Check(){
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Önce Play modunu durdur.");
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFile)==null)throw new Exception("Missing Istanbul.unity");
            var loaded=SceneManager.GetSceneByPath(SceneFile);
            bool temporary=!loaded.isLoaded;
            if(temporary)loaded=EditorSceneManager.OpenScene(SceneFile,OpenSceneMode.Additive);
            try{
                int count=0;
                foreach(var go in loaded.GetRootGameObjects())count+=go.GetComponentsInChildren<KiyiGame>(true).Length;
                if(count!=1)throw new Exception("Expected one KiyiGame, found "+count);
            }finally{if(temporary)EditorSceneManager.CloseScene(loaded,true);}
            foreach(string name in new[]{"KiyiLit","KiyiSky"}){
                var shader=Resources.Load<Shader>(name);
                if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("Shader error: "+name);
            }
            var profile=new Profile();
            profile.money=9800;profile.Buy(1);
            var clone=JsonUtility.FromJson<Profile>(JsonUtility.ToJson(profile));
            if(!clone.Valid()||clone.money!=2300||clone.selected!=1)throw new Exception("Save round trip");
            var session=new Session();
            session.Resume();
            if(session.Own!=null||session.Ride!=null||session.Route.Count==0)throw new Exception("Initial mission");
            var mesh=Quarter.Build(16,0).Bake("Derya smoke");
            if(mesh.vertexCount==0||mesh.bounds.size.x<99)throw new Exception("Invalid block extent");
            UnityEngine.Object.DestroyImmediate(mesh);
            Debug.Log("KIYI34_CHECK_OK");
        }
        [MenuItem("Kiyi 34/Windows 64 derle")]
        public static void Windows(){Run(false);}
        [MenuItem("Kiyi 34/Windows 64 derle ve oyna")]
        public static void PlayWindows(){Run(true);}
        static void Run(bool play){
            Check();
            Directory.CreateDirectory("Builds/Windows");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{SceneFile},target=BuildTarget.StandaloneWindows64,
                locationPathName="Builds/Windows/Kiyi34.exe",
                options=play?BuildOptions.AutoRunPlayer:BuildOptions.None
            });
            if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Build: "+result.summary.result);
            Debug.Log("KIYI34_BUILD_OK "+result.summary.outputPath);
        }
    }
}
