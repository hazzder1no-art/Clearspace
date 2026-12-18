using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.Text;
using System.Threading;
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
 public bool Selected,Partial,Temp,Dump,Telegram;
 public CheckBox Box;
}
class Cache {
 public static string L=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), R=Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
 public static string Low=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),@"AppData\LocalLow");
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
 foreach(var item in d.EnumerateFileSystemInfos()){
 if((item.Attributes&Skip)!=0)continue;
 var f=item as FileInfo;
 if(f==null){if(!e.Temp&&!e.Dump)Read(e,item.FullName,depth+1);continue;}
 try{
 if(e.Dump&&!f.Extension.Equals(".dmp",StringComparison.OrdinalIgnoreCase))continue;
 if(e.Temp && (!f.Extension.Equals(".tmp",StringComparison.OrdinalIgnoreCase)||f.LastWriteTimeUtc>DateTime.UtcNow.AddDays(-7)||f.CreationTimeUtc>DateTime.UtcNow.AddDays(-7)))continue;
 e.Files.Add(new Snapshot{Relative=f.FullName.Substring(e.Path.Length+1),Length=f.Length,LastWriteTimeUtc=f.LastWriteTimeUtc,CreationTimeUtc=f.CreationTimeUtc});
 e.Size+=f.Length;
 }catch{e.Partial=true;}}

 }catch{e.Partial=true;}
 }
 public static List<Entry> Scan(){
 var list=new List<Entry>();
 Action<string,string,string,string> add=(name,info,path,g)=>{
 if(!Directory.Exists(path))return;
 var e=new Entry{Name=name,Info=info,Path=path,Group=g,Temp=path==L+@"\Temp",
 Icon=g=="Браузеры"?"\uE774":g=="Графика"?"\uE7F4":g=="Система"?"\uE8B7":"\uECAA",
 Color=g=="Браузеры"?"#83C3FF":g=="Графика"?"#82E3C5":g=="Система"?"#FFC484":"#BEA6FF"};
 e.Dump=path==L+@"\CrashDumps";
 e.Telegram=path==R+@"\Telegram Desktop\tdata\user_data\cache"||path==R+@"\Telegram Desktop\tdata\user_data\media_cache";
 list.Add(e);
 };
 foreach(var b in new[]{new[]{"Google Chrome",@"\Google\Chrome\User Data"},new[]{"Microsoft Edge",@"\Microsoft\Edge\User Data"},new[]{"Яндекс Браузер",@"\Yandex\YandexBrowser\User Data"},new[]{"Brave",@"\BraveSoftware\Brave-Browser\User Data"},new[]{"Firefox",@"\Mozilla\Firefox\Profiles"}}){
 string baseDir=L+b[1];if(!Safe(baseDir))continue;
 try{foreach(var p in new DirectoryInfo(baseDir).GetDirectories()){
 bool ff=b[0]=="Firefox";
 if(!ff&&p.Name!="Default"&&!System.Text.RegularExpressions.Regex.IsMatch(p.Name,@"^Profile \d+$"))continue;
 string n=b[0]+(p.Name=="Default"||ff?"":" · "+p.Name);
 add(n,"Копии страниц и изображений загрузятся заново.",p.FullName+(ff?@"\cache2\entries":@"\Cache\Cache_Data"),"Браузеры");
 if(b[0]=="Яндекс Браузер"){
 string cacheRoot=p.FullName+@"\Cache";
 if(Safe(cacheRoot))foreach(var old in new DirectoryInfo(cacheRoot).EnumerateDirectories("old_Cache_Data_*")){
 if(System.Text.RegularExpressions.Regex.IsMatch(old.Name,@"^old_Cache_Data_[0-9]{3}\z"))
 add(n+" · старый кэш","Предыдущие копии страниц и изображений.",old.FullName,"Браузеры");
 }}
 if(!ff)add(n+" · скрипты","Сайты заново подготовят код при открытии.",p.FullName+@"\Code Cache","Браузеры");
 }}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 foreach(var a in new[]{new[]{"Steam",L+@"\Steam\htmlcache\Default"},new[]{"Spotify",L+@"\Spotify\Browser"},new[]{"Discord",R+@"\discord"},new[]{"Steam",L+@"\Steam\htmlcache"},new[]{"VS Code",R+@"\Code"},new[]{"Fluxer",R+@"\fluxer"}}){
 add(a[0],"Копии изображений и ресурсов интерфейса.",a[1]+@"\Cache\Cache_Data","Приложения");
 add(a[0]+" · скрипты","Следующий запуск может занять больше времени.",a[1]+@"\Code Cache","Приложения");}
 add("Telegram · файлы","Перед очисткой полностью закройте Telegram через трей.",R+@"\Telegram Desktop\tdata\user_data\cache","Приложения");
 add("Telegram · медиа","Перед очисткой полностью закройте Telegram через трей.",R+@"\Telegram Desktop\tdata\user_data\media_cache","Приложения");
 add("Отчёты о сбоях","Файлы .dmp нужны для диагностики ошибок.",L+@"\CrashDumps","Система");
 add("Cursor · код","Кэш редактора создастся при следующем запуске.",R+@"\Cursor\CachedData","Приложения");
 add("VS Code · код","Кэш редактора создастся при следующем запуске.",R+@"\Code\CachedData","Приложения");
 add("DirectX","Шейдеры игр. Возможны задержки при первом запуске.",L+@"\D3DSCache","Графика");
 add("NVIDIA · DirectX","Играм придётся заново собрать шейдеры.",L+@"\NVIDIA\DXCache","Графика");
 add("NVIDIA · DirectX (LocalLow)","Играм придётся заново собрать шейдеры.",Low+@"\NVIDIA\DXCache","Графика");
 add("NVIDIA · DirectX (PerDriverVersion)","Играм придётся заново собрать шейдеры.",Low+@"\NVIDIA\PerDriverVersion\DXCache","Графика");
 add("NVIDIA · CUDA","При повторной компиляции запуск задач CUDA может замедлиться.",R+@"\NVIDIA\ComputeCache","Графика");
 add("AMD · DirectX","Играм придётся заново собрать шейдеры.",L+@"\AMD\DxCache","Графика");
 add("AMD · OpenGL","Кэш графики игр и 3D-приложений создастся заново.",L+@"\AMD\GLCache","Графика");
 add("AMD · Vulkan","Шейдеры игр. Возможны задержки при первом запуске.",L+@"\AMD\VkCache","Графика");
 add("NVIDIA · OpenGL","Кэш графики игр и 3D-приложений создастся заново.",L+@"\NVIDIA\GLCache","Графика");
 add("Временные файлы","Только файлы .tmp старше 7 дней без вложенных папок.",L+@"\Temp","Система");
 add("pip · пакеты Python","При установке пакеты скачаются заново.",L+@"\pip\Cache\http-v2","Приложения");
 add("npm · пакеты Node.js","При установке зависимости скачаются заново.",L+@"\npm-cache\_cacache","Приложения");
 Parallel.ForEach(list,new ParallelOptions{MaxDegreeOfParallelism=Math.Min(3,Environment.ProcessorCount)},e=>Read(e,e.Path));
 return list.Where(e=>e.Files.Count>0||e.Partial).OrderByDescending(x=>x.Size).ToList();
 }
 // Query and delete through the same exclusive handle. Never follow a final symlink.
 [StructLayout(LayoutKind.Sequential, Pack=4)]
 struct Info {
 public FileAttributes Attributes;
 public long Created,Accessed,Modified;
 public uint Volume,SizeHigh,SizeLow,Links,IndexHigh,IndexLow;
 }
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
 static extern SafeFileHandle CreateFileW(string path,uint access,uint share,IntPtr security,uint creation,uint flags,IntPtr template);
 [DllImport("kernel32.dll")]
 static extern bool GetFileInformationByHandle(SafeFileHandle h,out Info info);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
 static extern uint GetFinalPathNameByHandleW(SafeFileHandle h,StringBuilder name,uint size,uint flags);
 [DllImport("kernel32.dll")]
 static extern bool SetFileInformationByHandle(SafeFileHandle h,int type,ref byte value,uint size);
 static bool DeleteSnapshot(string root,Snapshot f,StringBuilder name){
 const uint Delete=0x10000,ReadAttributes=0x80,OpenExisting=3,OpenReparsePoint=0x00200000;
 string path=Path.GetFullPath(Path.Combine(root,f.Relative));
 if(!path.StartsWith(root+@"\",StringComparison.Ordinal)||path.IndexOf(':',2)>=0)return false;
 using(var h=CreateFileW(path,Delete|ReadAttributes,0,IntPtr.Zero,OpenExisting,OpenReparsePoint,IntPtr.Zero)){
 if(h.IsInvalid)return false;
 Info info;
 if(!GetFileInformationByHandle(h,out info)||(info.Attributes&(Skip|FileAttributes.Directory))!=0||info.Links!=1||
 (((long)info.SizeHigh<<32)|info.SizeLow)!=f.Length||info.Created!=f.CreationTimeUtc.ToFileTimeUtc()||info.Modified!=f.LastWriteTimeUtc.ToFileTimeUtc())return false;
 string expected=@"\\?\"+path;
 name.Clear();name.EnsureCapacity(expected.Length+2);
 if(GetFinalPathNameByHandleW(h,name,(uint)name.Capacity,0)!=expected.Length||
 !expected.Equals(name.ToString(),StringComparison.OrdinalIgnoreCase))return false;
 byte delete=1;
 return SetFileInformationByHandle(h,4,ref delete,1); // FileDispositionInfo
 }
 }
 internal static bool TelegramRunning(){
 try{
 var processes=Process.GetProcessesByName("Telegram");
 foreach(var process in processes)process.Dispose();
 return processes.Length!=0;
 }catch{return true;}
 }
 public class ProgressState {
 public int Processed;
 public volatile string Name="";
 }
 public static string Remove(List<Entry> entries,ProgressState state=null){
 int done=0;long bytes=0;
 var options=new ParallelOptions{MaxDegreeOfParallelism=Math.Min(8,Environment.ProcessorCount)};
 if(state==null)state=new ProgressState();
 foreach(var e in entries){
 state.Name=e.Name;
 if((e.Telegram&&TelegramRunning())||!Safe(e.Path)){Interlocked.Add(ref state.Processed,e.Files.Count);continue;}
 Parallel.ForEach(e.Files,options,()=>new StringBuilder(300),(f,loop,name)=>{
 try{
 if(DeleteSnapshot(e.Path,f,name)){Interlocked.Increment(ref done);Interlocked.Add(ref bytes,f.Length);}
 }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(NotSupportedException){}
 finally{Interlocked.Increment(ref state.Processed);}
 return name;
 },name=>{});
 }
 int skipped=state.Processed-done;

 return App.T("Удалено файлов: ","Files deleted: ")+done+" ("+App.Fmt(bytes)+App.T("). Пропущено: ","). Skipped: ")+skipped+".";
 }
}



