using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Reflection;
using System.Globalization;
struct Snapshot {
 public string Relative;
 public long Length;
 public DateTime LastWriteTimeUtc,CreationTimeUtc;
}
class Entry {
 public string Name,Info,Path,Group,Icon,Color;
 public List<Snapshot> Files=new List<Snapshot>();
 public long Size;
 public bool Selected,Partial,Temp;
 public CheckBox Box;
}
class Cache {
 public static string L=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), R=Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
 public static bool Safe(string p){
 try{
 if(!p.StartsWith(@"C:\",StringComparison.OrdinalIgnoreCase)||Path.GetFullPath(p)!=p||p.Substring(2).Contains(":"))return false;
 for(string d=p;d!=null;d=Path.GetDirectoryName(d))
 if((File.GetAttributes(d)&FileAttributes.ReparsePoint)!=0)return false;
 return true;
 }catch{return false;}
 }
 const FileAttributes Skip=FileAttributes.System|FileAttributes.ReadOnly|FileAttributes.ReparsePoint|FileAttributes.Offline;
 public static void Read(Entry e,string dir,int depth=0){
 if(depth>32||!Safe(dir)){e.Partial=true;return;}
 try{
 DirectoryInfo d=new DirectoryInfo(dir);
 foreach(var f in d.EnumerateFiles()){
 try{
 if((f.Attributes&Skip)!=0 || (e.Temp && (!f.Extension.Equals(".tmp",StringComparison.OrdinalIgnoreCase)||f.LastWriteTimeUtc>DateTime.UtcNow.AddDays(-7)||f.CreationTimeUtc>DateTime.UtcNow.AddDays(-7))))continue;
 e.Files.Add(new Snapshot{Relative=f.FullName.Substring(e.Path.Length+1),Length=f.Length,LastWriteTimeUtc=f.LastWriteTimeUtc,CreationTimeUtc=f.CreationTimeUtc});
 e.Size+=f.Length;
 }catch{e.Partial=true;}}
 if(!e.Temp)foreach(var sub in d.EnumerateDirectories())if((sub.Attributes&Skip)==0)Read(e,sub.FullName,depth+1);
 }catch{e.Partial=true;}
 }
 public static List<Entry> Scan(){
 var list=new List<Entry>();
 Action<string,string,string,string> add=(name,info,path,g)=>{
 if(!Directory.Exists(path)||!Safe(path))return;
 var e=new Entry{Name=name,Info=info,Path=path,Group=g,Temp=path==L+@"\Temp",
 Icon=g=="Браузеры"?"\uE774":g=="Графика"?"\uE7F4":g=="Система"?"\uE8B7":"\uECAA",
 Color=g=="Браузеры"?"#83C3FF":g=="Графика"?"#82E3C5":g=="Система"?"#FFC484":"#BEA6FF"};
 Read(e,path);if(e.Files.Count>0||e.Partial)list.Add(e);
 };
 foreach(var b in new[]{new[]{"Google Chrome",@"\Google\Chrome\User Data"},new[]{"Microsoft Edge",@"\Microsoft\Edge\User Data"},new[]{"Яндекс Браузер",@"\Yandex\YandexBrowser\User Data"},new[]{"Brave",@"\BraveSoftware\Brave-Browser\User Data"},new[]{"Firefox",@"\Mozilla\Firefox\Profiles"}}){
 string baseDir=L+b[1];if(!Safe(baseDir))continue;
 try{foreach(var p in new DirectoryInfo(baseDir).GetDirectories()){
 bool ff=b[0]=="Firefox";
 if(!ff&&p.Name!="Default"&&!System.Text.RegularExpressions.Regex.IsMatch(p.Name,@"^Profile \d+$"))continue;
 string n=b[0]+(p.Name=="Default"||ff?"":" · "+p.Name);
 add(n,"Копии страниц и изображений загрузятся заново.",p.FullName+(ff?@"\cache2\entries":@"\Cache\Cache_Data"),"Браузеры");
 if(!ff)add(n+" · скрипты","Сайты заново подготовят код при открытии.",p.FullName+@"\Code Cache","Браузеры");
 }}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 foreach(var a in new[]{new[]{"Discord",R+@"\discord"},new[]{"Steam",L+@"\Steam\htmlcache"},new[]{"VS Code",R+@"\Code"},new[]{"Fluxer",R+@"\fluxer"}}){
 add(a[0],"Копии изображений и ресурсов интерфейса.",a[1]+@"\Cache\Cache_Data","Приложения");
 add(a[0]+" · скрипты","Следующий запуск может занять больше времени.",a[1]+@"\Code Cache","Приложения");}
 add("DirectX","Шейдеры игр. Возможны задержки при первом запуске.",L+@"\D3DSCache","Графика");
 add("NVIDIA · DirectX","Играм придётся заново собрать шейдеры.",L+@"\NVIDIA\DXCache","Графика");
 add("NVIDIA · OpenGL","Кэш графики игр и 3D-приложений создастся заново.",L+@"\NVIDIA\GLCache","Графика");
 add("Временные файлы","Только файлы .tmp старше 7 дней без вложенных папок.",L+@"\Temp","Система");
 add("pip · пакеты Python","При установке пакеты скачаются заново.",L+@"\pip\Cache\http-v2","Приложения");
 add("npm · пакеты Node.js","При установке зависимости скачаются заново.",L+@"\npm-cache\_cacache","Приложения");
 return list.OrderByDescending(x=>x.Size).ToList();
 }
 public static string Remove(List<Entry> entries){
 int skipped=0,done=0;long bytes=0;
 foreach(var e in entries)foreach(var f in e.Files){
 try{
 var cur=new FileInfo(Path.Combine(e.Path,f.Relative));
 if(!cur.FullName.StartsWith(e.Path+@"\",StringComparison.OrdinalIgnoreCase)||!Safe(cur.FullName)||(cur.Attributes&Skip)!=0||cur.Length!=f.Length||cur.LastWriteTimeUtc!=f.LastWriteTimeUtc||cur.CreationTimeUtc!=f.CreationTimeUtc){skipped++;continue;}
 using(var stream=new FileStream(cur.FullName,FileMode.Open,FileAccess.Read,FileShare.None,4096,FileOptions.DeleteOnClose)){}
 done++;bytes+=f.Length;
 }catch{skipped++;}}
 return App.T("Удалено файлов: ","Files deleted: ")+done+" ("+App.Fmt(bytes)+App.T("). Пропущено: ","). Skipped: ")+skipped+".";
 }
}
