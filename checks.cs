using System;
using System.Collections.Generic;
using System.IO;
class Checks {
 public static void Main(){
 var d=Directory.CreateDirectory("fixture-"+Guid.NewGuid()).FullName;
 foreach(var n in new[]{"good","locked","changed","new.tmp","old.tmp"})File.WriteAllText(d+"\\"+n,"test");
 File.SetCreationTimeUtc(d+@"\old.tmp",DateTime.UtcNow.AddDays(-10));
 File.SetLastWriteTimeUtc(d+@"\old.tmp",DateTime.UtcNow.AddDays(-10));
 var temp=new Entry{Path=d,Temp=true};Cache.Read(temp,d);
 if(temp.Files.Count!=1||temp.Files[0].Relative!="old.tmp")throw new Exception("age");
 var e=new Entry{Path=d};Cache.Read(e,d);
 File.AppendAllText(d+@"\changed","more"); File.WriteAllText(d+@"\later","later");
 using(var h=File.Open(d+@"\locked",FileMode.Open,FileAccess.Read,FileShare.None)){
 var progress=new Cache.ProgressState(); Console.WriteLine(Cache.Remove(new List<Entry>{e},progress));if(progress.Processed!=5)throw new Exception("progress");}
 if(File.Exists(d+@"\good")||!File.Exists(d+@"\changed")||!File.Exists(d+@"\locked")||!File.Exists(d+@"\later")||Directory.GetFiles(d).Length!=3)throw new Exception("remove");
 if(!App.Russian("","ru")||App.Russian("","fr")||App.Russian("en","ru")||!App.Russian("ru","en"))throw new Exception("language");
 string json="{\"tag_name\":\"v1.2.0\",\"assets\":[{\"name\":\"Clearspace.exe\",\"browser_download_url\":\"https://github.com/test/repo/releases/download/v1.2.0/Clearspace.exe\",\"size\":3,\"digest\":\"sha256:"+new string('a',64)+"\"}]}";
 var update=Release.Parse(json,"test/repo","1.1.0");
 if(update==null||Release.Parse(json,"test/repo","1.2.0")!=null||Release.Parse(json,"test/repo","2.0.0")!=null)throw new Exception("version");
 try{Release.Parse(json,"other/repo","1.0.0");throw new Exception("repository");}catch(InvalidDataException){}
 try{update.Replace(d+@"\sample.exe",new byte[]{1,2,3});throw new Exception("hash");}catch(InvalidDataException){}
 foreach(var name in new[]{"changed","locked","later"})File.Delete(Path.Combine(d,name)); Directory.Delete(d);
 Console.WriteLine("Language, version, URL and hash checks passed.");

 }
}



