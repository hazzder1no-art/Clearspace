using System;
using System.Collections.Generic;
using System.IO;
class Checks {
 static void CheckNewFolders(){
 string oldL=Cache.L,oldR=Cache.R,oldLow=Cache.Low;
 string root=Directory.CreateDirectory("samples-"+Guid.NewGuid()).FullName;
 try{
 Cache.L=root+@"\Local";Cache.R=root+@"\Roaming";
 Cache.Low=root+@"\LocalLow";
 string[] paths={@"LocalLow\NVIDIA\DXCache",@"LocalLow\NVIDIA\PerDriverVersion\DXCache",@"Roaming\NVIDIA\ComputeCache",
 @"Local\AMD\DxCache",@"Local\AMD\GLCache",@"Local\AMD\VkCache",
 @"Local\Steam\htmlcache\Default\Cache\Cache_Data",@"Local\Steam\htmlcache\Default\Code Cache",
 @"Local\Spotify\Browser\Cache\Cache_Data",@"Local\Spotify\Browser\Code Cache",@"Roaming\Cursor\CachedData",@"Roaming\Code\CachedData",
 @"Local\Yandex\YandexBrowser\User Data\Default\Cache\old_Cache_Data_000",@"Local\CrashDumps",
 @"Roaming\Telegram Desktop\tdata\user_data\cache",@"Roaming\Telegram Desktop\tdata\user_data\media_cache"};
 var files=new List<string>();
 foreach(var p in paths){
 var folder=Directory.CreateDirectory(Path.Combine(root,p));
 var path=Path.Combine(folder.FullName,"test.dmp");File.WriteAllText(path,"sample");files.Add(path);}
 var keep=new[]{@"Local\AMD\settings.dat",@"LocalLow\NVIDIA\PerDriverVersion\settings.dat",@"Roaming\NVIDIA\other.dat",@"Local\victory\cache\shaders\sample",@"Roaming\app.skuza.vodka\cache\pipelines\sample",@"Local\$Recycle.Bin\sample",@"Roaming\Telegram Desktop\tdata\user_data\settings",@"Local\CrashDumps\important.txt",@"Local\CrashDumps\sub\test.dmp",@"Local\Yandex\YandexBrowser\User Data\Default\Cache\old_Cache_Data_other\file",@"Roaming\Cursor\User\settings.json",@"Local\Spotify\Storage\offline"};
 foreach(var p in keep){var name=Path.Combine(root,p);Directory.CreateDirectory(Path.GetDirectoryName(name));File.WriteAllText(name,"keep");}
 var scanned=Cache.Scan();
 if(scanned.FindAll(x=>x.Group=="Графика").Count!=6)throw new Exception("GPU cache count");
 if(scanned.Count!=paths.Length||scanned.FindAll(x=>x.Telegram).Count!=2||scanned.Exists(x=>x.Files.Count!=1||!files.Contains(Path.Combine(x.Path,x.Files[0].Relative))))throw new Exception("Unexpected cache scope");
 bool running=Cache.TelegramRunning();
 Cache.Remove(scanned);
 foreach(var e in scanned)if(File.Exists(Path.Combine(e.Path,"test.dmp"))!=(running&&e.Telegram))throw new Exception("Cleanup mismatch");
 foreach(var p in keep)if(!File.Exists(Path.Combine(root,p)))throw new Exception("Unexpected deletion");
 Console.WriteLine("New cache locations OK. Telegram running: "+running);
 }finally{Cache.L=oldL;Cache.R=oldR;Cache.Low=oldLow;Directory.Delete(root,true);}
 }


 public static void Main(){CheckNewFolders();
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
 string page="https://github.com/test/repo/releases/tag/v1.1.4";
 if(Release.FromRedirect(page,"test/repo","1.1.1").tag_name!="v1.1.4"||
 Release.FromRedirect(page,"test/repo","1.1.4")!=null||
 Release.FromRedirect(page,"test/repo","1.1.5")!=null||
 Release.FromRedirect(page,"other/repo","1.1.1")!=null||
 Release.FromRedirect(page+"-beta","test/repo","1.1.1")!=null||
 Release.FromRedirect(page+"?x=1","test/repo","1.1.1")!=null)throw new Exception("Release redirect");
 string json="{\"tag_name\":\"v1.2.0\",\"assets\":[{\"name\":\"Clearspace.exe\",\"browser_download_url\":\"https://github.com/test/repo/releases/download/v1.2.0/Clearspace.exe\",\"size\":3,\"digest\":\"sha256:"+new string('a',64)+"\"}]}";
 var update=Release.Parse(json,"test/repo","1.1.0");
 if(update==null||Release.Parse(json,"test/repo","1.2.0")!=null||Release.Parse(json,"test/repo","2.0.0")!=null)throw new Exception("version");
 try{Release.Parse(json,"other/repo","1.0.0");throw new Exception("repository");}catch(InvalidDataException){}
 try{update.Replace(d+@"\sample.exe",new byte[]{1,2,3});throw new Exception("hash");}catch(InvalidDataException){}
 foreach(var name in new[]{"changed","locked","later"})File.Delete(Path.Combine(d,name)); Directory.Delete(d);
 Console.WriteLine("Language, version, URL and hash checks passed.");

 }
}





