using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
namespace Kiyi
{
    // Snapshot creation runs on the main thread. Only immutable JSON reaches the file worker.
    public sealed class ProfileStore
    {
        readonly string path;
        Task<string> pending;
        public bool HasProfile {get;private set;}
        public string Error {get;private set;}="";
        public bool Recovered {get;private set;}
        public ProfileStore(string root){path=Path.Combine(root,"ufuk-v1.json");}
        public Profile Load(){
            foreach(string candidate in new[]{path,path+".bak"}){
                if(!File.Exists(candidate))continue;
                try{
                    var text=File.ReadAllText(candidate);
                    var p=JsonUtility.FromJson<Profile>(text);
                    if(p!=null&&p.Valid()){
                        HasProfile=true;Recovered=candidate!=path;
                        return p;
                    }
                }catch(Exception e){Debug.LogWarning("Kıyı 34 kayıt okuma: "+e.Message);}
                Error="Kayıt açılamadı.";
            }
            return new Profile();
        }
        string Write(string json,bool recovered){
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path+".tmp",json);
                if(File.Exists(path))File.Replace(path+".tmp",path,recovered?null:path+".bak");
                else File.Move(path+".tmp",path);
                return "";
            }catch(Exception e){return e.Message;}
        }
        public void Queue(Session s,bool force=false){
            if(pending!=null){
                if(!force&&!pending.IsCompleted)return;
                Error=pending.GetAwaiter().GetResult();pending=null;
                if(Error==""){HasProfile=true;Recovered=false;}
                else Debug.LogWarning("Kıyı 34 kayıt yazma: "+Error);
            }
            if(!s.Dirty)return;
            if(!s.Save.Valid()){Error="Kayıt bilgileri geçersiz.";return;}
            string json=JsonUtility.ToJson(s.Save);
            s.Dirty=false;
            bool protect=Recovered;
            if(force){
                Error=Write(json,protect);
                if(Error==""){HasProfile=true;Recovered=false;}
            }else pending=Task.Run(()=>Write(json,protect));
        }
    }
}
