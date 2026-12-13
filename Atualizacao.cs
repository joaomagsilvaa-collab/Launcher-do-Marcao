using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
partial class Marcao {
 const string Repo="joaomagsilvaa-collab/Launcher-do-Marcao";
 public class Asset {public string name{get;set;} public string digest{get;set;} public string browser_download_url{get;set;}}
 public class Release {public string tag_name{get;set;} public Asset[] assets{get;set;}}
 class Client:WebClient {
  protected override WebRequest GetWebRequest(Uri uri){var r=base.GetWebRequest(uri);r.Timeout=12000;return r;}
  public Client(){Headers["User-Agent"]="Launcher-Marcao/2.1.0";}
 }
 bool checking,installing,resetMenu;
 public static bool Verified(byte[] bytes,string digest){
  using(var sha=SHA256.Create())return digest=="sha256:"+BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
 }
 async void Updates(bool manual){
  if(checking||v.busy)return;
  checking=true;
  try{
   if(manual){v.note="Consultando GitHub…";Invalidate();}
   var rel=await Task.Run(()=>{using(var web=new Client())return new JavaScriptSerializer().Deserialize<Release>(web.DownloadString("https://api.github.com/repos/"+Repo+"/releases/latest"));});
   if(IsDisposed||v.busy)return;
   Version next;
   if(!Version.TryParse(rel.tag_name.TrimStart('v'),out next))throw new InvalidDataException();
   if(next<=System.Reflection.AssemblyName.GetAssemblyName(Application.ExecutablePath).Version){if(manual)v.note="Versão atualizada";return;}
   var item=rel.assets.FirstOrDefault(x=>x.name=="Launcher-Marcao.exe");
   string url="https://github.com/"+Repo+"/releases/download/"+rel.tag_name+"/Launcher-Marcao.exe";
   if(item==null||item.browser_download_url!=url||String.IsNullOrEmpty(item.digest)){
    v.note="Nova versão no GitHub";
    if(manual)System.Diagnostics.Process.Start("https://github.com/"+Repo+"/releases/latest");
    return;
   }
   v.note="Disponível "+rel.tag_name;
   if(MessageBox.Show(this,"Atualizar o launcher para "+rel.tag_name+"? O novo executável será verificado e usado na próxima abertura. Seus saves serão mantidos.",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Information)!=DialogResult.Yes)return;
   installing=true;v.note="Baixando atualização…";Invalidate();
   byte[] bytes=await Task.Run(()=>{using(var web=new Client())return web.DownloadData(url);});
   if(IsDisposed||v.busy||!Verified(bytes,item.digest))throw new InvalidDataException();
   string app=Application.ExecutablePath,tmp=app+"."+Guid.NewGuid().ToString("N")+".exe",backup=app+".anterior";
   try{
    File.WriteAllBytes(tmp,bytes);
    var assembly=System.Reflection.AssemblyName.GetAssemblyName(tmp);if(assembly.Version!=new Version(next.Major,next.Minor,Math.Max(0,next.Build),Math.Max(0,next.Revision))||assembly.Name!=typeof(Marcao).Assembly.GetName().Name)throw new InvalidDataException();
    if(File.Exists(backup))File.Delete(backup);
    File.Move(app,backup);
    try{File.Move(tmp,app);}catch{File.Move(backup,app);throw;}
    v.note="Atualizado • reabra o launcher";
   }finally{if(File.Exists(tmp))File.Delete(tmp);}
  }catch{if(manual||installing)v.note="Falha ao atualizar • tente novamente";}
  finally{checking=installing=false;if(!IsDisposed)Invalidate();}
 }
 static void MenuTest(string root){
  var c=new Config();string folder=Path.Combine(root,Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(folder);
  var file=Path.Combine(folder,"settings.ini");
  File.WriteAllText(file,"; teste\r\noutra_opcao = on\r\nresolution = default\r\n");
  var p=c.Plan(false,5000);c.Menu(p,folder);
  foreach(string k in new[]{"RESOLUTION","PROMPTS","CONTROLS","VSYNC","UPSCALER_SCALE","FRAME_RATE"})if(p.EnvironmentVariables.ContainsKey("CLANCY_"+k))throw new Exception("F10 "+k);
  var menu=Path.Combine(folder,"menu_style.ini");
  if(!File.ReadAllText(menu).Contains("prompts = auto")||!File.ReadAllText(menu).Contains("controls = auto"))throw new Exception("Auto");
  File.WriteAllText(file,File.ReadAllText(file).Replace("resolution = 1920x1080","resolution = 1280x720"));
  File.WriteAllText(menu,File.ReadAllText(menu).Replace("prompts = auto","prompts = playstation"));
  c.ini=Path.Combine(folder,"teste.txt");c.ImportMenu(folder);
  if(c.res!=3||c.prompts!=3)throw new Exception("Leitura F10");
  c.Menu(p,folder);if(!File.ReadAllText(file).Contains("1280x720"))throw new Exception("Persistência");
  c.res=0;c.prompts=2;c.Menu(p,folder);
  if(!File.ReadAllText(menu).Contains("prompts = xbox")||!File.ReadAllText(file).Contains("1920x1080")||!File.ReadAllText(file).Contains("outra_opcao = on"))throw new Exception("Retorno");
  if(Verified(new byte[]{1},"sha256:errado")||!Verified(new byte[0],"sha256:e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"))throw new Exception("SHA");
 }
}
