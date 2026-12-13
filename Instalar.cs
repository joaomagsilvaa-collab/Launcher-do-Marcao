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
static class Componentes {
 static string Hash(string file){using(var f=File.OpenRead(file))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");}
 static void Extract(string zip,string dest,string source,string file){
 using(var z=ZipFile.OpenRead(zip)){var item=z.GetEntry(source);if(item==null)throw new Exception(source);
 string output=Path.Combine(dest,file);Directory.CreateDirectory(Path.GetDirectoryName(output));item.ExtractToFile(output);}}
 public static void Prepare(string root,string local,bool nvidia,Action<string> say){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  string dir=Path.Combine(root,"Motor")+".tmp-"+Guid.NewGuid().ToString("N");
  Directory.CreateDirectory(dir);
  string tmp=Path.Combine(dir,"downloads");Directory.CreateDirectory(tmp);
  Func<string,string,string,string> download=(file,url,hash)=>{
   string output=Path.Combine(tmp,file);
   if(local!=null)File.Copy(Path.Combine(local,file),output);else using(var client=new WebClient()){
    client.Headers[HttpRequestHeader.UserAgent]="MarcaoLauncher/2.2";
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
   string bin=Path.Combine(dir,"bin");
   foreach(string f in new[]{"LICENSE","NOTICE","VERSION"}){
    string source=Path.Combine(dir,f);
    if(File.Exists(source))File.Move(source,Path.Combine(bin,"Clancy-"+f));
   }
   Config.PreparePad(Path.Combine(bin,"sdl"));
   string target=Path.Combine(root,"bin");
   if(!Directory.Exists(target))Directory.Move(bin,target);
   else foreach(var item in Directory.GetFiles(bin,"*",SearchOption.AllDirectories)){
    var dest=Path.Combine(target,item.Substring(bin.Length+1));
    if(File.Exists(dest))continue;
    Directory.CreateDirectory(Path.GetDirectoryName(dest));
    File.Move(item,dest);
   }
  }finally{
   // Only the private staging directory generated for this request.
   try{Directory.Delete(dir,true);}catch(IOException){}catch(UnauthorizedAccessException){}
  }
 }
}