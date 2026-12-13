using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Reflection;
[assembly:AssemblyTitle("Instalar Launcher do Marcão")]
[assembly:AssemblyVersion("2.1.1.0")]
class Setup:Form{
 const string app="Launcher do Marcão";
 TextBox path=new TextBox();Label status=new Label();Button go=new Button(),browse=new Button();CheckBox shortcut=new CheckBox(),nv=new CheckBox();bool running;
 static string Hash(string file){using(var f=File.OpenRead(file))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");}
 static void Embedded(string name,string dest){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))using(var f=File.Create(dest)){s.CopyTo(f);}}
 static void Extract(string zip,string dest,string source,string file){
 using(var z=ZipFile.OpenRead(zip)){var item=z.GetEntry(source);if(item==null)throw new Exception(source);
 string output=Path.Combine(dest,file);Directory.CreateDirectory(Path.GetDirectoryName(output));item.ExtractToFile(output);}}
 static void Install(string final,string local,bool nvidia,Action<string> say){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  if(!Path.IsPathRooted(final)||Directory.Exists(final)||File.Exists(final))throw new Exception("Escolha uma pasta nova para preservar instalações e saves existentes.");
  string dir=final+".tmp-"+Guid.NewGuid().ToString("N");
  Directory.CreateDirectory(dir);
  string tmp=Path.Combine(dir,"downloads");Directory.CreateDirectory(tmp);
  Func<string,string,string,string> download=(file,url,hash)=>{
   string output=Path.Combine(tmp,file);
   if(local!=null)File.Copy(Path.Combine(local,file),output);else using(var client=new WebClient()){
    client.Headers[HttpRequestHeader.UserAgent]="MarcaoLauncher-Setup/2.0";
    client.DownloadFile(url,output);}
   if(Hash(output)!=hash)throw new Exception("Falha na verificação de "+file);
   return output;
  };
  try{
   say("1 / 5   •   Motor Clancy 1.8.2");
   var zip=download("clancy.zip","https://github.com/ka1qux/clancy-larp/releases/download/v1.8.2/Clancy-1.8.2.zip","EF7FCAC7CAEA6EDE138619C1FBC1C950BA0E4D78AD8232633919216E637F748A");
   using(var z=ZipFile.OpenRead(zip))foreach(var item in z.Entries){
    if(item.Name==""||!(item.FullName.StartsWith("bin/",StringComparison.Ordinal)||new[]{"LICENSE","NOTICE","VERSION"}.Contains(item.FullName)))continue;
    string output=Path.GetFullPath(Path.Combine(dir,item.FullName));
    if(!output.StartsWith(Path.GetFullPath(dir)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new Exception("Caminho inválido");
    Directory.CreateDirectory(Path.GetDirectoryName(output));item.ExtractToFile(output);
   }
   say("2 / 5   •   DirectX 12 Agility");
   zip=download("agility.zip","https://www.nuget.org/api/v2/package/Microsoft.Direct3D.D3D12/1.620.2","70489669C2BBEAF318B62D72B0AC3E753D521387BFC848C9763791C4E920BFCC");
   foreach(string f in new[]{"D3D12Core.dll","d3d12SDKLayers.dll","LICENSE.txt","LICENSE-CODE.txt"})
    Extract(zip,dir,(f.EndsWith(".dll")?"build/native/bin/x64/":"")+f,"bin/D3D12/"+f);
   say("3 / 5   •   AMD FidelityFX");
   string fsr="https://raw.githubusercontent.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/v2.4.0/Kits/FidelityFX/signedbin/";
   Action<string,string,string,string> dll=(folder,file,url,sha)=>{
    Directory.CreateDirectory(Path.Combine(dir,"bin",folder));
    File.Move(download(file,url+file,sha),Path.Combine(dir,"bin",folder,file));};
   dll("fsr","amd_fidelityfx_loader_dx12.dll",fsr,"E2191D3C0828BE45EB8AFFD4E3EC0378F2293ADC345B772A7170EDCF3B021ECB");
   dll("fsr","amd_fidelityfx_upscaler_dx12.dll",fsr,"AAD4FCCCCB29084A655F9A4F9F613BD22C8C03FB4A0F8840148CC6543B4CCACE");
   dll("fsr","amd_fidelityfx_framegeneration_dx12.dll",fsr,"E6843252F58B0341A0D80F6A20BC0D840643EE95BC48C22CAC08745344577BB6");
   say("4 / 5   •   Intel XeSS e XeLL");
   zip=download("xess.zip","https://github.com/intel/xess/releases/download/v3.0.2/XeSS_SDK_3.0.2.zip","88B8A373F30E33F3558A77A93E634F11B8132FC3047EA1A8EDEEAD32B8471990");
   foreach(string f in new[]{"libxess_fg.dll","libxell.dll","LICENSE.txt"})Extract(zip,dir,(f.EndsWith(".dll")?"bin/":"")+f,"bin/xess/"+f);
   say(nvidia?"5 / 5   •   NVIDIA DLSS":"5 / 5   •   Finalizando");
   if(nvidia)dll("dlss","nvngx_dlss.dll","https://raw.githubusercontent.com/NVIDIA/DLSS/v310.9.16/lib/Windows_x86_64/rel/","D00B5B0AB29C3CA101B70C3A5ECB3A01B7EF33766A3383A28A18623083E6123E");
   Directory.CreateDirectory(Path.Combine(dir,"Fonte"));
   Embedded("App",Path.Combine(dir,app+".exe"));Embedded("Credits",Path.Combine(dir,"Fonte","Creditos.txt"));
   Embedded("Readme",Path.Combine(dir,"LEIA-ME.md"));
   File.Copy(Application.ExecutablePath,Path.Combine(dir,"Instalar "+app+".exe"));
   foreach(string f in Directory.GetFiles(tmp))File.Delete(f);Directory.Delete(tmp);
   Directory.Move(dir,final);
  }catch{say("Instalação interrompida. Pasta temporária: "+dir);throw;}
 }
 Label Caption(string s,int y,int h,int size,Color color){var l=new Label{Text=s,Left=28,Top=y,Width=528,Height=h,ForeColor=color,Font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel)};Controls.Add(l);return l;}
 public Setup(){
  Text="Instalar "+app;ClientSize=new Size(590,407);BackColor=Color.FromArgb(20,20,22);ForeColor=Color.White;Font=new Font("Segoe UI",10);
  MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedDialog;StartPosition=FormStartPosition.CenterScreen;
  Caption("LAUNCHER DO MARCÃO",21,43,28,Color.Coral);Caption("Instalar para este usuário   /   Windows x64   /   2.1.1",67,28,15,Color.White);
  Caption("O instalador baixa Clancy, DirectX, FSR e XeSS das fontes oficiais. O jogo não está incluído. Selecione uma pasta nova.",103,48,14,Color.Silver);
  path.SetBounds(30,157,430,30);path.Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs",app);
  browse.SetBounds(467,155,92,31);browse.Text="Alterar";browse.FlatStyle=FlatStyle.Flat;
  browse.Click+=(s,e)=>{using(var d=new FolderBrowserDialog()){d.Description="Escolha onde criar a pasta do launcher";if(d.ShowDialog()==DialogResult.OK)path.Text=Path.Combine(d.SelectedPath,app);}};
  nv.SetBounds(30,202,520,25);nv.Text="Incluir NVIDIA DLSS para GeForce RTX";nv.Checked=true;
  shortcut.SetBounds(30,233,520,25);shortcut.Text="Criar atalho na área de trabalho";shortcut.Checked=true;
  status.SetBounds(30,270,530,55);status.Text="Requer internet e cerca de 700 MB livres para a instalação.";
  go.SetBounds(345,332,213,48);go.FlatStyle=FlatStyle.Flat;go.FlatAppearance.BorderSize=0;go.BackColor=Color.Coral;go.ForeColor=Color.Black;go.Text="Instalar launcher";
  Controls.AddRange(new Control[]{path,browse,nv,shortcut,status,go});go.Click+=Start;
  FormClosing+=(s,e)=>{if(running)e.Cancel=true;};
 }
 void Start(object sender,EventArgs args){
  if(running)return;
  string dest=path.Text.Trim().TrimEnd('\\');bool include=nv.Checked,link=shortcut.Checked;
  if(!Path.IsPathRooted(dest)||dest.StartsWith(@"\\")||!dest.Contains(@":\")){status.Text="Escolha uma pasta local.";return;}
  running=true;path.Enabled=go.Enabled=browse.Enabled=nv.Enabled=shortcut.Enabled=false;
  System.Threading.ThreadPool.QueueUserWorkItem(delegate{
   string err="";
   try{Install(dest,null,include,msg=>BeginInvoke((Action)(()=>status.Text=msg)));}catch(Exception ex){err=ex.Message;}
   BeginInvoke((Action)delegate{
    running=false;
    if(err!=""){status.Text=err;path.Enabled=go.Enabled=browse.Enabled=nv.Enabled=shortcut.Enabled=true;return;}
    status.Text="Instalação concluída. No launcher, selecione a pasta do jogo.";
    if(link)try{string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),app+".lnk");
     if(File.Exists(file))status.Text+=" O atalho anterior foi preservado.";
     else{dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));dynamic cut=shell.CreateShortcut(file);
      cut.TargetPath=Path.Combine(dest,app+".exe");cut.WorkingDirectory=dest;cut.Save();}}
     catch{status.Text+=" Atalho não criado.";}
    go.Click-=Start;go.Text="Concluir";go.Enabled=true;go.Click+=(s,e)=>Close();
   });
  });
 }
 [STAThread]static int Main(string[] args){
  if(args.Length==3&&args[0]=="--testar-pacote"){
   try{Install(Path.GetFullPath(args[2]),args[1],true,m=>{});return 0;}
   catch(Exception e){File.WriteAllText(Path.Combine(args[1],"falha.txt"),e.ToString());return 1;}}
  Application.EnableVisualStyles();Application.Run(new Setup());return 0;
 }
}