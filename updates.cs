using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;

class Release {
 public string tag_name {get;set;}
 public bool draft {get;set;}
 public bool prerelease {get;set;}
 public Asset[] assets {get;set;}
 public class Asset {
 public string name {get;set;}
 public string digest {get;set;}
 public string browser_download_url {get;set;}
 public long size {get;set;}
 }
 public Asset FileAsset;
 public static Release Parse(string json,string repo,string current){
 var r=new JavaScriptSerializer().Deserialize<Release>(json);
 Version v;
 if(r==null||r.draft||r.prerelease||!Regex.IsMatch(r.tag_name??"",@"^v[0-9]+\.[0-9]+\.[0-9]+\z")||!Version.TryParse(r.tag_name.Substring(1),out v)||v<=new Version(current))return null;
 var a=r.assets.Single(x=>x.name=="Clearspace.exe");
 if(a.size<=0||a.size>33554432||!Regex.IsMatch(a.digest??"",@"^sha256:[a-f0-9]{64}\z")||
 !String.Equals(a.browser_download_url,"https://github.com/"+repo+"/releases/download/"+r.tag_name+"/Clearspace.exe",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
 r.FileAsset=a;return r;
 }
 static byte[] Download(string url,int limit){
 for(int i=0;i<5;i++){
 var uri=new Uri(url);
 if(uri.Scheme!="https"||!uri.IsDefaultPort||!(new[]{"api.github.com","github.com","release-assets.githubusercontent.com","objects.githubusercontent.com"}).Contains(uri.Host))throw new InvalidDataException();
 var req=(HttpWebRequest)WebRequest.Create(uri);
 req.UserAgent="Clearspace/"+Build.Number;req.Timeout=15000;req.ReadWriteTimeout=15000;req.AllowAutoRedirect=false;
 using(var resp=(HttpWebResponse)req.GetResponse()){
 if((int)resp.StatusCode>=300&&(int)resp.StatusCode<400){url=new Uri(uri,resp.Headers["Location"]).AbsoluteUri;continue;}
 if(resp.StatusCode!=HttpStatusCode.OK||resp.ContentLength>limit)throw new InvalidDataException();
 using(var stream=resp.GetResponseStream())using(var data=new MemoryStream()){
 byte[] buf=new byte[32768];int n;
 while((n=stream.Read(buf,0,buf.Length))>0){if(data.Length+n>limit)throw new InvalidDataException();data.Write(buf,0,n);}
 return data.ToArray();}
 }}
 throw new InvalidDataException();
 }
 internal static Release FromRedirect(string location,string repo,string current){
 string prefix="https://github.com/"+repo+"/releases/tag/v";
 if(location==null||!location.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))return null;
 string number=location.Substring(prefix.Length);
 Version v;
 if(!Regex.IsMatch(number,@"^[0-9]+\.[0-9]+\.[0-9]+\z")||!Version.TryParse(number,out v)||v<=new Version(current))return null;
 return new Release{tag_name="v"+number};
 }
 internal static Release PublicPage(){
 var req=(HttpWebRequest)WebRequest.Create("https://github.com/"+Build.Repo+"/releases/latest");
 req.Method="HEAD";req.UserAgent="Clearspace/"+Build.Number;
 req.AllowAutoRedirect=false;req.Timeout=10000;
 using(var response=(HttpWebResponse)req.GetResponse()){
 if(response.StatusCode!=HttpStatusCode.Redirect)return null;
 return FromRedirect(response.Headers["Location"],Build.Repo,Build.Number);
 }
 }
 internal static TimeSpan RetryDelay(WebException error){
 var response=error.Response as HttpWebResponse;
 long epoch;
 if(response!=null&&long.TryParse(response.Headers["X-RateLimit-Reset"],out epoch)&&epoch>0&&epoch<4102444800){
 var delay=DateTimeOffset.FromUnixTimeSeconds(epoch)-DateTimeOffset.UtcNow+TimeSpan.FromSeconds(10);
 if(delay.TotalSeconds>=30&&delay.TotalMinutes<=65)return delay;
 }
 return TimeSpan.FromMinutes(5);
 }


 public static Release Latest(){
 ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
 return Parse(System.Text.Encoding.UTF8.GetString(Download("https://api.github.com/repos/"+Build.Repo+"/releases/latest",1024*1024)),Build.Repo,Build.Number);
 }
 public void Install(){Replace(Assembly.GetExecutingAssembly().Location,Download(FileAsset.browser_download_url,(int)FileAsset.size));}
 internal void Replace(string exe,byte[] data){
 using(var sha=SHA256.Create()){
 if(data.LongLength!=FileAsset.size||"sha256:"+BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant()!=FileAsset.digest)throw new InvalidDataException();
 }
 string stage=exe+"."+Guid.NewGuid().ToString("N")+".tmp",old=exe+"."+Guid.NewGuid().ToString("N")+".bak";
 using(var output=new FileStream(stage,FileMode.CreateNew,FileAccess.Write,FileShare.None)){output.Write(data,0,data.Length);}
 try{
 var meta=AssemblyName.GetAssemblyName(stage);
 if(meta.Name!="Clearspace"||meta.Version.ToString(3)!=tag_name.Substring(1))throw new InvalidDataException();
 File.Move(exe,old);
 try{
 File.Move(stage,exe);
 try{Process.Start(new ProcessStartInfo(exe){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)});}
 catch{File.Move(exe,stage);throw;}
 }catch{File.Move(old,exe);throw;}
 }finally{if(File.Exists(stage))File.Delete(stage);}
 }
}
partial class App {
 static Release latest;
 static bool installing;
 static void RefreshUpdate(){
 var b=Get<Button>("upgrade");
 b.Visibility=latest==null?Visibility.Collapsed:Visibility.Visible;
 b.IsEnabled=latest!=null&&!busy&&!installing;
 b.Content=installing?T("Установка…","Installing…"):T("Обновить приложение","Update app");
 b.ToolTip=latest==null?null:"Clearspace "+latest.tag_name+(latest.FileAsset==null?T(" · Ссылка на релиз"," · Release link"):"");
 b.Background=B("#85E6D0");
 b.Foreground=B("#151A2B");
 }
 static async Task Check(){
 for(int attempt=0;attempt<2;attempt++){
 TimeSpan retry=TimeSpan.FromMinutes(5);
 try{
 var result=await Task.Run(()=>Release.Latest());
 if(!installing){latest=result;RefreshUpdate();}
 return;
 }catch(WebException ex){
 retry=Release.RetryDelay(ex);
 if(ex.Response!=null)ex.Response.Dispose();
 }catch(Exception){return;}
 if(attempt!=0||installing)return;
 try{
 var page=await Task.Run(()=>Release.PublicPage());
 if(page!=null&&!installing){latest=page;RefreshUpdate();}
 }catch(WebException ex){if(ex.Response!=null)ex.Response.Dispose();}
 catch(Exception){return;}
 await Task.Delay(retry);
 if(installing||!w.IsVisible)return;
 }
 }
 static async Task Install(){
 if(busy||installing||latest==null)return;
 var chosen=latest;
 if(chosen.FileAsset==null){
 string link="https://github.com/"+Build.Repo+"/releases/tag/"+chosen.tag_name;
 if(MessageBox.Show(w,T("Доступна версия ","Version ")+chosen.tag_name+T(". Автоматическая установка временно недоступна. Скопировать ссылку на релиз?", " is available. Automatic installation is temporarily unavailable. Copy the release link?")+"\n\n"+link,"Clearspace",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes){
 try{Clipboard.SetText(link);}catch{MessageBox.Show(w,link,"Clearspace");}
 }
 return;
 }

 if(MessageBox.Show(w,T("Скачать и установить ","Download and install ")+latest.tag_name+T(" из "," from ")+Build.Repo+T("?\nClearspace перезапустится. Выбор папок сбросится.","?\nClearspace will restart and clear your selection."),"Clearspace",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
 installing=true;RefreshUpdate();w.IsEnabled=false;
 try{await Task.Run(()=>chosen.Install());installing=false;w.Close();}
 catch{installing=false;w.IsEnabled=true;RefreshUpdate();MessageBox.Show(w,T("Не удалось установить обновление. Проверьте доступ к папке или скачайте релиз вручную.","Update failed. Check folder permissions or download the release manually.")+"\nhttps://github.com/"+Build.Repo+"/releases/latest","Clearspace");}
 }
}


