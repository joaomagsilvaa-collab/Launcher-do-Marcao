using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Collections.Generic;

partial class Surface {
 public bool fetching,missing;
 public string[] apps={"","",""};
 public string summary="Jogue uma partida para ver o resumo.";
 public string listFile=Config.PathAt("Launchers.txt");
 public void LoadApps(){
  if(File.Exists(listFile)){
   var lines=File.ReadAllLines(listFile);
   for(int i=0;i<Math.Min(3,lines.Length);i++)if(ValidApp(lines[i]))apps[i]=lines[i];
  }
 }
 public static bool ValidApp(string path){
  try{return Regex.IsMatch(path,@"^[A-Za-z]:\\")&&path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)
   &&!String.Equals(Path.GetFullPath(path),Application.ExecutablePath,StringComparison.OrdinalIgnoreCase)
   &&Path.GetFullPath(path)==path;}catch{return false;}
 }
 public void Library(){
  Header("Outros launchers","Adicione um executável do seu PC. Os atalhos ficam só nesta pasta.");
  for(int i=0;i<3;i++){
   int y=179+i*91;string path=apps[i];bool has=path!="";
   R(260,y,753,80,Hot(300+i)?"282427":panel,12);
   R(276,y+16,48,48,has?"432718":"2C2C31",10);
   T(has?Path.GetFileName(path).Substring(0,1).ToUpperInvariant():"+",276,y+15,48,48,24,has?orange:grey,true,true);
   T(has?Path.GetFileNameWithoutExtension(path):"Adicionar launcher",340,y+10,392,30,17,white,true);
   T(has?(File.Exists(path)?path:"Arquivo não encontrado. Remova o atalho e escolha outro."):"Selecione um arquivo .exe de confiança.",340,y+40,390,27,13,grey);
   if(has)Btn(310+i,"Remover",746,y+19,113,42);
   Btn(300+i,has?"Abrir  ↗":"Escolher",871,y+19,123,42,has);
  }
  T("PROJETOS NO GITHUB",259,469,500,22,12,orange,true);
  Btn(320,"Clancy  ↗",260,506,241,50);Btn(321,"MiniXS Launcher  ↗",515,506,241,50);Btn(322,"LarpCity  ↗",770,506,242,50);
  T("Os links abrem o GitHub. Remover um atalho mantém o aplicativo no computador.",259,566,755,24,13,grey);
 }
 public void Metrics(){
  try{
   string f=Config.PathAt(@"Registros\partida.log");if(!File.Exists(f))return;
   using(var stream=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)){
    if(stream.Length>1048576)stream.Position=stream.Length-1048576;
    using(var reader=new StreamReader(stream))summary=Summarize(reader.ReadToEnd());
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 public static string Summarize(string log){
  var matches=Regex.Matches(log,@"\b(\d{1,4}\.\d+) fps, (\d{1,5}\.\d+) ms/frame[^\r\n]*? (\d+) draws/frame");
  var samples=matches.Cast<Match>().Where(m=>m.Groups[3].Value!="0"&&m.Groups[3].Value!="1").Reverse().Take(12).ToArray();
  if(samples.Length==0)return "Sem amostras de partida suficientes.";
  double ms=samples.Average(m=>Double.Parse(m.Groups[2].Value,CultureInfo.InvariantCulture));
  return ms<=0?"Sem amostras válidas.":String.Format("Última partida   /   ≈ {0:0.#} FPS   ·   {1:0.0} ms   ·   {2} amostras recentes",1000/ms,ms,samples.Length);
 }
}
partial class Marcao {
 async void Fetch(){
  if(v.fetching||v.busy||installing)return;
  v.fetching=true;v.note="Preparando componentes…";Invalidate();
  try{
   var progress=new Progress<string>(s=>{if(v.fetching){v.note=s;Invalidate();}});
   bool nv=v.c.hw.Rtx;
   await Task.Run(()=>Componentes.Prepare(Config.root,null,nv,((IProgress<string>)progress).Report));
   UpdateInfo();v.note=v.missing?"Ainda faltam componentes":"Motor pronto";
   if(nv&&v.c.game=="")v.c.Recommended();
  }catch(Exception ex){v.note="Falha ao baixar componentes";MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
  finally{v.fetching=false;Invalidate();}
 }
 void Launchers(int id){
  if(id>=320){
   Process.Start(new ProcessStartInfo("https://github.com/"+new[]{"ka1qux/clancy-larp","Androtim/MiniXS-Launcher","larpcity/larp"}[id-320]){UseShellExecute=true});return;
  }
  int i=id%10;
  if(id>=310)v.apps[i]="";
  else if(v.apps[i]==""){
   using(var dialog=new OpenFileDialog{Filter="Aplicativos Windows (*.exe)|*.exe",Title="Escolha um launcher",CheckFileExists=true,RestoreDirectory=true}){
    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
    if(!Surface.ValidApp(dialog.FileName))throw new InvalidDataException("Escolha outro aplicativo local.");
    v.apps[i]=dialog.FileName;
   }
  }else{
   string path=v.apps[i];
   if(!File.Exists(path))throw new FileNotFoundException("O atalho está indisponível.");
   if(MessageBox.Show(this,"Abrir este aplicativo?"+Environment.NewLine+path,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
    Process.Start(new ProcessStartInfo(path){WorkingDirectory=Path.GetDirectoryName(path),UseShellExecute=true});
   return;
  }
  File.WriteAllLines(v.listFile,v.apps);Invalidate();
 }
}
