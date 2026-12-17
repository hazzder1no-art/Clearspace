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
partial class App {
 static Window w;
 static List<Entry> items=new List<Entry>(),visible=new List<Entry>();
 static string filter="Все";
 static bool busy,cleaning;
 static T Get<T>(string n)where T:class{return w.FindName(n) as T;}
 static void Label(string n,string s){Get<TextBlock>(n).Text=s;}
 static Dictionary<string,Brush> brushes=new Dictionary<string,Brush>();
 static Brush B(string hex){
 Brush value;
 if(!brushes.TryGetValue(hex,out value)){value=(Brush)new BrushConverter().ConvertFromString(hex);value.Freeze();brushes.Add(hex,value);}
 return value;
 }
 public static string Fmt(long n){
 double x=n;int i=0;while(x>=1024&&i<4){i++;x/=1024;}
 return x.ToString(i==0?"0":"0.##")+" "+new[]{T("Б","B"),T("КБ","KB"),T("МБ","MB"),T("ГБ","GB"),T("ТБ","TB")}[i];
 }
 static void Drive(){
 var d=new DriveInfo("C");long free=d.AvailableFreeSpace,cap=d.TotalSize;
 Label("capacity",T("Свободно ","Free space: ")+Fmt(free)+T(" из "," of ")+Fmt(cap));
 Get<Border>("usage").Width=Get<Grid>("track").ActualWidth*(1-(double)free/cap);
 }
 static void Update(){
 var sel=items.Where(x=>x.Selected).ToList();
 Label("chosen",T("Выбрано: ","Selected: ")+Fmt(sel.Sum(x=>x.Size))+T("   ·   Файлов: ","   ·   Files: ")+sel.Sum(x=>x.Files.Count).ToString("N0"));
 Get<Button>("clean").IsEnabled=!busy&&sel.Count>0;
 Get<CheckBox>("all").IsChecked=visible.Any(x=>x.Files.Count>0)&&visible.All(x=>x.Selected||x.Files.Count==0);
 }
 static TextBlock Txt(string s,double size,string color,bool bold=false){
 return new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center,ToolTip=s};
 }
 static void Draw(){
 var tabs=Get<StackPanel>("tabs");tabs.Children.Clear();
 foreach(string g in new[]{"Все","Браузеры","Приложения","Графика","Система"}){
 var tab=new Button{Content=Translate(g),Padding=new Thickness(11,7,11,7)};
 if(g==filter){tab.Background=B("#342E51");tab.Foreground=B("#C6B4FF");}
 tab.Click+=(s,a)=>{filter=g;Draw();};tabs.Children.Add(tab);}
 visible=items.Where(x=>filter=="Все"||x.Group==filter).ToList();
 var panel=Get<StackPanel>("rows");panel.Children.Clear();Get<ScrollViewer>("scroll").ScrollToTop();
 foreach(var e in visible){
 var grid=new Grid{Margin=new Thickness(19,0,1,0),Height=66};
 foreach(int n in new[]{43,-55,-34,112,51})grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(Math.Abs(n),n<0?GridUnitType.Star:GridUnitType.Pixel)});
 Action<UIElement,int> put=(u,i)=>{Grid.SetColumn(u,i);grid.Children.Add(u);};
 var line=new Border{Child=grid,Background=B("#191C29"),BorderBrush=B("#2B2F42"),BorderThickness=new Thickness(0,1,0,0)};
 line.MouseEnter+=(s,a)=>line.Background=B("#222638");line.MouseLeave+=(s,a)=>line.Background=B("#191C29");
 var box=e.Box=new CheckBox{IsChecked=e.Selected,VerticalAlignment=VerticalAlignment.Center,ToolTip=T("Выбрать ","Select ")+Translate(e.Name),IsEnabled=e.Files.Count>0};
 box.Click+=(s,a)=>{e.Selected=box.IsChecked==true;Update();};put(box,0);
 var desc=new DockPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,12,0),Cursor=System.Windows.Input.Cursors.Hand};
 desc.MouseLeftButtonUp+=(s,a)=>{if(box.IsEnabled){box.IsChecked=e.Selected=!e.Selected;Update();}};
 var symbol=Txt(e.Icon,21,e.Color);symbol.FontFamily=new FontFamily("Segoe MDL2 Assets");symbol.HorizontalAlignment=HorizontalAlignment.Center;symbol.ToolTip=Translate(e.Group);
 desc.Children.Add(new Border{Width=42,Height=42,CornerRadius=new CornerRadius(12),Background=B("#19"+e.Color.Substring(1)),Child=symbol,Margin=new Thickness(0,0,13,0)});
 var title=new StackPanel{VerticalAlignment=VerticalAlignment.Center};title.Children.Add(Txt(Translate(e.Name),15,"#F5F5FF",true));
 var info=Txt(Translate(e.Info),13,"#A7AFC6");info.Margin=new Thickness(0,4,0,0);title.Children.Add(info);desc.Children.Add(title);put(desc,1);
 string path=e.Path.Replace(Cache.L,"%LocalAppData%").Replace(Cache.R,"%AppData%");
 var folder=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,8,0)};
 folder.Children.Add(Txt(Path.GetFileName(path),14,"#D6DAEE"));
 var parent=Txt(Path.GetDirectoryName(path),12,"#A7AFC6");parent.Margin=new Thickness(0,4,0,0);folder.Children.Add(parent);
 foreach(TextBlock t in folder.Children){t.ToolTip=e.Path+T("\nНажмите, чтобы скопировать путь","\nClick to copy the path");t.Cursor=System.Windows.Input.Cursors.Hand;t.MouseLeftButtonUp+=(s,a)=>{try{Clipboard.SetText(e.Path);Label("status",T("Путь скопирован.","Path copied."));}catch{Label("status",T("Буфер обмена занят.","Clipboard is busy."));}};}
 put(folder,2);
 var size=new StackPanel{VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Right};
 var weight=Txt((e.Partial?"≥ ":"")+Fmt(e.Size),15,"#F3F4FF",true);weight.HorizontalAlignment=HorizontalAlignment.Right;size.Children.Add(weight);
 var count=Txt(e.Partial?T("Не все доступны","Partial scan"):T("Файлов: ","Files: ")+e.Files.Count.ToString("N0"),12,"#A7AFC6");count.HorizontalAlignment=HorizontalAlignment.Right;count.Margin=new Thickness(0,4,0,0);size.Children.Add(count);put(size,3);
 var open=new Button{Padding=new Thickness(5),Content=new System.Windows.Shapes.Path{Data=Geometry.Parse("M1,3 L7,3 9,5 18,5 18,16 1,16 Z M1,8 L18,8"),Stroke=B("#B4BCD5"),StrokeThickness=1.5,StrokeLineJoin=PenLineJoin.Round},FontFamily=new FontFamily("Segoe MDL2 Assets"),VerticalAlignment=VerticalAlignment.Center,FontSize=16,ToolTip=T("Открыть папку\n","Open folder\n")+e.Path};
 open.Click+=(s,a)=>{try{if(Cache.Safe(e.Path))Process.Start("explorer.exe","\""+e.Path+"\"");else throw new IOException();}catch{Label("status",T("Папка недоступна. Повторите сканирование.","Folder unavailable. Scan again."));}};put(open,4);
 panel.Children.Add(line);}
 if(visible.Count==0)panel.Children.Add(new TextBlock{Text=T("В этой категории нет доступных файлов.","No files available in this category."),Margin=new Thickness(24),Foreground=B("#C6CBE0")});
 Update();
 }
 static async Task Run(List<Entry> remove=null){
 cleaning=remove!=null;busy=true;Get<Button>("language").IsEnabled=false;RefreshUpdate();foreach(string n in new[]{"scan","tabs","all","rows","clean"})Get<UIElement>(n).IsEnabled=false;
 Label("status",remove==null?T("Проверяем папки на диске C…","Scanning folders on drive C…"):T("Удаляем выбранные файлы…","Deleting selected files…"));
 Label("total",remove==null?T("Поиск…","Scanning…"):T("Очистка…","Cleaning…"));Label("summary","");string result=T("Перед очисткой закройте выбранные приложения.","Close the selected apps before cleaning.");
 try{
 if(remove!=null){
 var state=new Cache.ProgressState();
 int total=remove.Sum(e=>e.Files.Count);
 var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(150)};
 Action display=()=>{
 int n=System.Threading.Volatile.Read(ref state.Processed);
 Label("total",(100L*n/Math.Max(1,total))+"%");
 Label("summary",T("Обработано: ","Processed: ")+n.ToString("N0")+T(" из "," of ")+total.ToString("N0"));
 Label("status",T("Очистка · ","Cleaning · ")+Translate(state.Name));
 };
 Label("loc0",T("Очистка","Cleaning"));
 timer.Tick+=(sender,args)=>display();
 display();timer.Start();
 try{result=await Task.Run(()=>Cache.Remove(remove,state));}
 finally{timer.Stop();}
 display();
 Label("status",T("Проверяем, сколько файлов осталось…","Checking remaining files…"));
 }


 items.Clear();visible.Clear();Get<StackPanel>("rows").Children.Clear();remove=null;
 items=await Task.Run(()=>Cache.Scan());
 Label("total",Fmt(items.Sum(x=>x.Size)));Label("summary",T("Папок: ","Folders: ")+items.Count+T("    •    Файлов: ","    •    Files: ")+items.Sum(x=>x.Files.Count).ToString("N0"));
 Label("status",result);Drive();
 }catch(Exception ex){items.Clear();Label("total",T("Ошибка","Error"));Label("status",ex.Message);}
 cleaning=false;Label("loc0",T("Можно очистить","Available to clean"));busy=false;Get<Button>("language").IsEnabled=true;RefreshUpdate();foreach(string n in new[]{"scan","tabs","all","rows"})Get<UIElement>(n).IsEnabled=true;
 filter="Все";Draw();
 }
 [STAThread] public static void Main(string[] args){
 ReadLanguage();
#if TEST
 ru=args.Contains("ru");
#endif
 var application=new Application();
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("ui.xaml"))w=(Window)XamlReader.Load(stream);
 Setup();
 var area=SystemParameters.WorkArea;w.Width=Math.Min(area.Width,1200);w.Height=Math.Min(area.Height,780);
 Get<Button>("mini").Click+=(s,a)=>w.WindowState=WindowState.Minimized;
 Get<Button>("maxi").Click+=(s,a)=>w.WindowState=w.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
 Get<Button>("quit").Click+=(s,a)=>w.Close();
 Get<Grid>("track").SizeChanged+=(s,a)=>Drive();
 Get<CheckBox>("all").Click+=(s,a)=>{foreach(var e in visible)if(e.Box.IsEnabled)e.Box.IsChecked=e.Selected=Get<CheckBox>("all").IsChecked==true;Update();};
 Get<Button>("scan").Click+=async(s,a)=>await Run();
 Get<Button>("clean").Click+=async(s,a)=>{
 var selected=items.Where(x=>x.Selected).ToList();
 if(selected.Any(x=>x.Telegram)&&Cache.TelegramRunning()){
 selected.RemoveAll(x=>x.Telegram);
 if(selected.Count==0){
 MessageBox.Show(w,T("Полностью закройте Telegram через значок в трее и повторите очистку.","Quit Telegram from the system tray and try again."),"Clearspace");return;
 }
 if(MessageBox.Show(w,T("Telegram запущен. Пропустить его кэш и продолжить с остальными папками?","Telegram is running. Skip its cache and continue with the other folders?"),"Clearspace",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
 }
 string warning="";
 if(selected.Any(x=>x.Telegram))warning+=T("\n\nTelegram: сохраните важные файлы отдельно. Некоторые медиа могут быть недоступны для повторной загрузки.","\n\nTelegram: save important files separately. Some media may no longer be available for download.");
 if(selected.Any(x=>x.Dump))warning+=T("\n\nОтчёты о сбоях больше не будут доступны для диагностики.","\n\nCrash dumps will no longer be available for troubleshooting.");
 if(MessageBox.Show(w,T("Удалить без корзины ","Permanently delete ")+Fmt(selected.Sum(x=>x.Size))+"?\n\n"+string.Join("\n",selected.Take(12).Select(x=>Translate(x.Name)+"  —  "+Fmt(x.Size)))+(selected.Count>12?T("\nЕщё папок: ","\nOther folders: ")+(selected.Count-12):"")+warning+T("\n\nЗакройте выбранные приложения. Занятые и изменённые файлы будут пропущены.","\n\nClose the selected apps. Locked and modified files will be skipped."),T("Подтверждение очистки","Confirm cleanup"),MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes)await Run(selected);
 };
 w.Closing+=(s,a)=>{if(installing||cleaning)a.Cancel=true;};
 w.Loaded+=async(s,a)=>{await Run();
#if !TEST
 if(Build.Repo.Length>0)await Check();
#endif
#if TEST
 bool available=args.Contains("update");
 if(available){latest=new Release{tag_name="v1.1.6"};RefreshUpdate();}
 var testButton=Get<Button>("upgrade");
 if(testButton.IsVisible!=available || (available && (!testButton.IsEnabled || (string)testButton.Content!=T("Обновить приложение","Update app"))))throw new Exception("Update visibility");
 w.UpdateLayout();var bmp=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);bmp.Render(w);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));using(var file=File.Create((ru?"ru":"en")+(available?"-update":"")+".png"))png.Save(file);w.Close();
#endif
 };
 application.Run(w);
 }
}








