using System;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
partial class App {
 static bool ru;
 static string pref=Path.Combine(Cache.L,"Clearspace","language.txt");
 internal static string T(string r,string en){return ru?r:en;}
 internal static bool Russian(string saved,string code){return saved=="ru"||(saved!="en"&&code=="ru");}
 static void ReadLanguage(){
 string saved="";
 try{saved=File.ReadAllText(pref).Trim();}catch{}
 ru=Russian(saved,CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
 }
 static string Translate(string s){
 if(ru)return s;
  s=s.Replace("Все","All");
 s=s.Replace("Браузеры","Browsers");
 s=s.Replace("Приложения","Apps");
 s=s.Replace("Графика","Graphics");
 s=s.Replace("Система","System");
 s=s.Replace("Яндекс Браузер","Yandex Browser");
 s=s.Replace(" · скрипты"," · scripts");
 s=s.Replace("Временные файлы","Temporary files");
 s=s.Replace("pip · пакеты Python","pip · Python packages");
 s=s.Replace("npm · пакеты Node.js","npm · Node.js packages");
 s=s.Replace("Копии страниц и изображений загрузятся заново.","Pages and images will be downloaded again.");
 s=s.Replace("Сайты заново подготовят код при открытии.","Websites will recompile scripts when reopened.");
 s=s.Replace("Копии изображений и ресурсов интерфейса.","Cached images and interface resources.");
 s=s.Replace("Следующий запуск может занять больше времени.","The next launch may take longer.");
 s=s.Replace("При повторной компиляции запуск задач CUDA может замедлиться.","CUDA tasks may start more slowly while code recompiles.");
 s=s.Replace("Шейдеры игр. Возможны задержки при первом запуске.","Game shaders. Games may stutter on the next launch.");
 s=s.Replace("Играм придётся заново собрать шейдеры.","Games will need to rebuild shaders.");
 s=s.Replace("Кэш графики игр и 3D-приложений создастся заново.","Games and 3D apps will rebuild the graphics cache.");
 s=s.Replace("Только файлы .tmp старше 7 дней без вложенных папок.","Only .tmp files older than 7 days, excluding subfolders.");
 s=s.Replace("При установке пакеты скачаются заново.","Packages will download again during installation.");
 s=s.Replace("При установке зависимости скачаются заново.","Dependencies will download again during installation.");
 s=s.Replace(" · старый кэш"," · old cache");
 s=s.Replace("Предыдущие копии страниц и изображений.","Older copies of web pages and images.");
 s=s.Replace("Telegram · файлы","Telegram · files");
 s=s.Replace("Telegram · медиа","Telegram · media");
 s=s.Replace("Перед очисткой полностью закройте Telegram через трей.","Quit Telegram from the system tray before clearing its cache.");
 s=s.Replace("Отчёты о сбоях","Crash reports");
 s=s.Replace("Файлы .dmp нужны для диагностики ошибок.","Keep .dmp files if you need to diagnose crashes.");
 s=s.Replace(" · код"," · compiled code");
 s=s.Replace("Кэш редактора создастся при следующем запуске.","The editor will rebuild its cache on the next launch.");
 return s;
 }
 static void Localize(){
 CultureInfo.CurrentCulture=new CultureInfo(T("ru-RU","en-US"));
 Get<Button>("language").Content=T("Русский  ▾","English  ▾");
 Get<Button>("clean").Content=T("Очистить выбранное","Clean selected");
 Get<CheckBox>("all").ToolTip=T("Выбрать все видимые категории","Select all visible categories");
  Label("loc0",T("Можно очистить","Available to clean"));
 Label("loc1",T("Локальный диск (C:)","Local disk (C:)"));
 Label("loc2",T("Сканировать","Scan"));
 Label("loc3",T("Кэш и файлы","Cache & files"));
 Label("loc4",T("Категория","Category"));
 Label("loc5",T("Папка","Folder"));
 Label("loc6",T("Размер  ↓","Size  ↓"));

 Label("developerText",T("Телеграмм разработчика","Developer’s Telegram"));
 System.Windows.Automation.AutomationProperties.SetName(Get<Button>("developer"),Get<TextBlock>("developerText").Text);
 RefreshUpdate();
 }
 static void Setup(){
 Label("version","v"+Build.Number);
 Localize();
 var lang=Get<Button>("language");
 lang.Click+=(s,a)=>{
 var menu=new ContextMenu{PlacementTarget=lang,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,VerticalOffset=5,HasDropShadow=false,Template=(ControlTemplate)w.FindResource("LanguageMenu")};
 foreach(bool russian in new[]{true,false}){
 var opt=new MenuItem{Header=russian?"Русский":"English",IsChecked=ru==russian,Cursor=System.Windows.Input.Cursors.Hand,Template=(ControlTemplate)w.FindResource("LanguageOption")};
 opt.Click+=(o,b)=>{
 ru=russian;Localize();Drive();Draw();
 Label("summary",T("Папок: ","Folders: ")+items.Count+T("    •    Файлов: ","    •    Files: ")+items.Sum(x=>x.Files.Count).ToString("N0"));
 Label("total",Fmt(items.Sum(x=>x.Size)));
 Label("status",T("Перед очисткой закройте выбранные приложения.","Close the selected apps before cleaning."));
 try{Directory.CreateDirectory(Path.GetDirectoryName(pref));File.WriteAllText(pref,T("ru","en"));}catch{Label("status",T("Не удалось сохранить язык.","Could not save language."));}
 };
 menu.Items.Add(opt);
 }
 menu.IsOpen=true;
 };
 SetupUpdate();
 }
}



