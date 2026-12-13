using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
partial class Config {
 public static void PreparePad(string dir){
  Directory.CreateDirectory(dir);
  foreach(string id in new[]{"SDL_LICENSE","SDL"}){
   string file=Path.Combine(dir,id=="SDL"?"SDL3.dll":"LICENSE.txt");
   string expected=id=="SDL"?"6cffcf8abea2d0368ac7685e1e9bdf02a4f8d02bc33f623801f5898de70c9aa1":"1c040b8271b37e5076359f8fd54240e371114112924d2df81ef87c7d6a1dfdfd";
   if(File.Exists(file)&&Marcao.Verified(File.ReadAllBytes(file),"sha256:"+expected))continue;
   using(var stream=typeof(Config).Assembly.GetManifestResourceStream(id))
   using(var buffer=new MemoryStream()){
    stream.CopyTo(buffer);var bytes=buffer.ToArray();
    if(!Marcao.Verified(bytes,"sha256:"+expected))throw new InvalidDataException("Falha na verificação da SDL3.");
    var tmp=file+"."+Guid.NewGuid().ToString("N");
    try{File.WriteAllBytes(tmp,bytes);if(File.Exists(file))File.Replace(tmp,file,file+".anterior");else File.Move(tmp,file);}
    finally{if(File.Exists(tmp))File.Delete(tmp);}
   }
  }
 }
 public string TitleFolder(){
  if(String.IsNullOrWhiteSpace(game))return null;
  var file=Path.Combine(game,"MicrosoftGame.config");
  if(!File.Exists(file))return null;
  var m=Regex.Match(File.ReadAllText(file),@"<TitleId>\s*([a-fA-F0-9]{8})\s*</TitleId>",RegexOptions.IgnoreCase);
  return m.Success?PathAt(Path.Combine("Dados",m.Groups[1].Value.ToUpperInvariant())):null;
 }
 static Dictionary<string,string> ReadValues(string path){
  var dict=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  if(File.Exists(path))foreach(var line in File.ReadAllLines(path)){
   var m=Regex.Match(line,@"^\s*(\w+)\s*=\s*([^;#]*)");
   if(m.Success)dict[m.Groups[1].Value]=m.Groups[2].Value.Trim();
  }
  return dict;
 }
 static void WriteValues(string path,Dictionary<string,string> values){
  if(values.Count==0)return;
  var lines=File.Exists(path)?File.ReadAllLines(path).ToList():new List<string>();
  foreach(var pair in values){
   int i=lines.FindLastIndex(l=>Regex.IsMatch(l,@"^\s*"+Regex.Escape(pair.Key)+@"\s*=",RegexOptions.IgnoreCase));
   string line=pair.Key+" = "+pair.Value;
   if(i<0)lines.Add(line);else lines[i]=line;
  }
  string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   File.WriteAllLines(temp,lines,new UTF8Encoding(false));
   if(File.Exists(path))File.Replace(temp,path,path+".marcao.bak");else File.Move(temp,path);
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 static readonly string[] modesIni={"balanced","quality","ultra quality","native"};
 static readonly string[] pads={"auto","mnk","pad"}, icons={"auto","keys","xbox","playstation","nintendo"};
 static readonly string[] langsIni={"pt-BR","default","en","es","fr"}, perf={"0","mini","1"};
 public void Menu(ProcessStartInfo p,string folder,bool reset=false){
  // Game-owned settings must not be pinned by CLANCY_* environment overrides.
  foreach(string key in "LANGUAGE RESOLUTION FRAME_RATE UPSCALER UPSCALER_SCALE SHARPENING HUD_SCALE EXPOSURE TEXTURE_DETAIL FIRST_PERSON WEATHER_FIX VSYNC HDR DISPLAY_MODE CONTROLS PROMPTS PERF_OVERLAY REFLEX ANTILAG2".Split(' '))p.EnvironmentVariables.Remove("CLANCY_"+key);
  if(!intel)p.EnvironmentVariables.Remove("CLANCY_FRAME_GENERATION");
  if(folder==null)return;
  Directory.CreateDirectory(folder);
  string stamp=Path.Combine(folder,"marcao-last.ini");
  var last=reset?new Dictionary<string,string>():ReadValues(stamp);
  var current=new Dictionary<string,string>();
  var picture=new Dictionary<string,string>{
   {"language",langsIni[language]},{"resolution",sizes[res]},{"frame_rate",caps[rate]},
   {"upscaler",Dlss?"dlss":"fsr"},{"upscaler_mode",modesIni[mode]},
   {"upscaler_sharpening",sharp==0?"off":Number(sharp/10.0)},{"hud_scale",hudSizes[hud]},
   {"exposure",((ev-4)/4.0).ToString("+0.0#;-0.0#;0.0",System.Globalization.CultureInfo.InvariantCulture)},
   {"texture_detail",new[]{"full","1 level down","2 levels down"}[texture]},
   {"first_person",first?"on":"off"},{"weather_fix",weather?"on":"off"},{"vsync",sync?"on":"off"},
   {"frame_generation","off"}
  };
  if(hw.Nvidia)picture["reflex"]=lag&&!intel?"on":"off";
  if(hw.vendor=="AMD")picture["antilag2"]=lag&&!intel?"on":"off";
  var menu=new Dictionary<string,string>{{"output",B(hdr)},{"display_mode",full?"borderless":"windowed"},
   {"controls",pads[controls]},{"prompts",icons[prompts]},{"perf_overlay",perf[stats]}};
  foreach(var group in new[]{picture,menu}){
   string path=Path.Combine(folder,group==picture?"settings.ini":"menu_style.ini");
   var existing=ReadValues(path);var edits=new Dictionary<string,string>();
   foreach(var kv in group){
    string old,now; current[kv.Key]=kv.Value;
    if(!existing.TryGetValue(kv.Key,out now)||now!=kv.Value&&(!last.TryGetValue(kv.Key,out old)||old!=kv.Value))edits[kv.Key]=kv.Value;
   }
   WriteValues(path,edits);
  }
  WriteValues(stamp,current);
 }
 public void ImportMenu(string folder){
  if(folder==null)return;
  var last=ReadValues(Path.Combine(folder,"marcao-last.ini"));
  var vals=ReadValues(Path.Combine(folder,"settings.ini"));
  foreach(var kv in ReadValues(Path.Combine(folder,"menu_style.ini")))vals[kv.Key]=kv.Value;
  var accepted=new Dictionary<string,string>();
  Func<string,string[],int,int> pick=(key,list,prior)=>{
   string v,old;
   if(!vals.TryGetValue(key,out v)||!last.TryGetValue(key,out old)||v==old)return prior;
   int ix=Array.FindIndex(list,x=>String.Equals(x,v,StringComparison.OrdinalIgnoreCase));if(ix>=0)accepted[key]=v;return ix<0?prior:ix;
  };
  res=pick("resolution",sizes,res);rate=pick("frame_rate",caps,rate);fsr=pick("upscaler_mode",modesIni,fsr);
  controls=pick("controls",pads,controls);prompts=pick("prompts",icons,prompts);
  language=pick("language",langsIni,language);hud=pick("hud_scale",hudSizes,hud);
  stats=pick("perf_overlay",perf,stats);overlay=stats!=0;
  tex=pick("texture_detail",new[]{"full","1 level down","2 levels down"},tex);
  full=pick("display_mode",new[]{"windowed","borderless"},full?1:0)==1;
  hdr=pick("output",new[]{"0","1"},hdr?1:0)==1;
  sharp=pick("upscaler_sharpening",new[]{"off","0.1","0.2","0.3","0.4","0.5","0.6","0.7","0.8","0.9","1"},sharp);
  ev=pick("exposure",new[]{"-1.0","-0.75","-0.5","-0.25","0.0","+0.25","+0.5","+0.75","+1.0"},ev);
  var sw=new[]{"off","on"};first=pick("first_person",sw,first?1:0)==1;
  sync=pick("vsync",sw,sync?1:0)==1;weather=pick("weather_fix",sw,weather?1:0)==1;
  if(hw.Rtx&&File.Exists(PathAt(@"bin\dlss\nvngx_dlss.dll")))dlss=pick("upscaler",new[]{"fsr","dlss"},dlss?1:0)==1;
  // Acknowledge imported choices so changing back to a previous value works.
  if(accepted.Count>0){Save();WriteValues(Path.Combine(folder,"marcao-last.ini"),accepted);}
 }
}

