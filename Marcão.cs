using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
[assembly:AssemblyTitle("Launcher do Marcão")]
[assembly:AssemblyProduct("Launcher do Marcão")]
[assembly:AssemblyVersion("2.2.0.0")]
class Hardware {
 public string gpu="GPU não identificada",cpu="Processador",vendor="Outra"; public int ram,mb;
 public bool Intel {get{return vendor=="Intel";}}
 public bool Nvidia {get{return vendor=="NVIDIA";}}
 public bool Rtx {get{return Nvidia&&gpu.ToUpperInvariant().Contains("RTX");}}
 public int Vram {get{return mb==0?0:(int)Math.Round(mb/1024.0);}}
 public string Summary {get{return (Vram==0?"VRAM desconhecida":Vram+" GB VRAM")+"  /  "+(ram>0?ram+" GB RAM":"RAM desconhecida");}}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
 struct Desc{[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string name;public uint vendor,id,sub,rev;public UIntPtr video,sys,shared; public long luid; public uint flags;}
 [DllImport("dxgi.dll")]static extern int CreateDXGIFactory1(ref Guid id,out IntPtr factory);
 [DllImport("kernel32.dll")]static extern bool GetPhysicallyInstalledSystemMemory(out ulong kb);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate int EnumGpu(IntPtr f,uint n,uint pref,ref Guid id,out IntPtr adapter);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate int GetDesc(IntPtr adapter,out Desc info);
 static Delegate Method(IntPtr p,int i,Type t){return Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(p),i*IntPtr.Size),t);}
 public static Hardware Detect(){
  var h=new Hardware();
  try{ulong kb;if(GetPhysicallyInstalledSystemMemory(out kb))h.ram=(int)((kb+524288)/1048576);
  h.cpu=Convert.ToString(Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0","ProcessorNameString","CPU")).Trim().Replace("AMD ","").Replace("Intel(R) ","").Replace(" Processor","").Replace("CPU ","");}catch{}
  if(h.ram==0)h.ram=Config.RamGiB();
  IntPtr f=IntPtr.Zero;
  try{var factory=new Guid("c1b6694f-ff09-44a9-b03c-77900a0a1d17");var adapter=new Guid("29038f61-3839-4626-91fd-086879011a05");
   if(CreateDXGIFactory1(ref factory,out f)<0)return h;
   var get=(EnumGpu)Method(f,29,typeof(EnumGpu));
   for(uint i=0;i<16;i++){IntPtr p;if(get(f,i,2,ref adapter,out p)<0)break;
    try{Desc d;if(((GetDesc)Method(p,10,typeof(GetDesc)))(p,out d)<0||(d.flags&2)!=0)continue;
     if(d.vendor!=0x10de&&d.vendor!=0x1002&&d.vendor!=0x8086)continue;
     h.gpu=d.name.Trim().Replace("NVIDIA GeForce ","GeForce ").Replace("AMD Radeon ","Radeon ");h.vendor=d.vendor==0x10de?"NVIDIA":d.vendor==0x8086?"Intel":"AMD";h.mb=(int)(d.video.ToUInt64()>>20);if(h.mb>=2048)break;
    }finally{Marshal.Release(p);}
   }
  }catch{}finally{if(f!=IntPtr.Zero)Marshal.Release(f);}
  return h;
 }
}
partial class Config {
 public static string root=AppDomain.CurrentDomain.BaseDirectory;
 public static string PathAt(string p){return Path.Combine(root,p);}
 public string game="";
 public static Hardware detected=Hardware.Detect();
 public Hardware hw=detected;
 public bool dlss=false,first=false,weather=false,mods=false;
 public int controls=0,prompts=0,hud=2,language=0;
 public bool Dlss {get{return hw.Rtx&&dlss;}}
 public string ModeName {get{return modes[mode].Replace("FSR",Dlss?"DLSS":"FSR");}}
 public string[] inputs={"Automático","Teclado e mouse","Controle"};
 public string[] buttons={"Automático","Teclado","Xbox","PlayStation","Nintendo"};
 public string[] langs={"Português (BR)","Sistema","English","Español","Français"};
 public string[] hudSizes={"50%","75%","100%","125%","150%"};
 public Config(){Recommended();}
 public string More(){return string.Join(",",new[]{dlss?1:0,first?1:0,weather?1:0,mods?1:0,controls,prompts,hud,language});}
 public void MoreRead(string data){var x=data.Split(',');var v=new int[8];int[] max={1,1,1,1,2,4,4,4};if(x.Length!=8)return;
  for(int i=0;i<8;i++)if(!int.TryParse(x[i],out v[i])||v[i]<0||v[i]>max[i])return;
  dlss=v[0]==1;first=v[1]==1;weather=v[2]==1;mods=v[3]==1;controls=v[4];prompts=v[5];hud=v[6];language=v[7];}
 public bool Pick(string path){if(!File.Exists(Path.Combine(path,"game_scarlett_master.exe")))return false;game=path;return true;}
 public string[] Cards {get{return hw.Vram>=16?new[]{"9000","10500","12500","14000"}:hw.Vram>=12?new[]{"7200","8200","9600","10400"}:hw.Vram>=10?new[]{"6400","7200","8000","8700"}:hw.Vram>0&&hw.Vram<8?new[]{"3000","3600","4200","4800"}:new[]{"5600","6000","6400","6800"};}}
 public int[] Streams {get{return hw.Vram>=12?new[]{2600,3000,3400,3800}:hw.Vram>=10?new[]{2400,2800,3100,3400}:hw.Vram>0&&hw.Vram<8?new[]{2000,2150,2300,2400}:new[]{2300,2600,2800,3000};}}
 public int[] Retain {get{return hw.ram>=32?new[]{3000,4000,5000,6000}:hw.ram>0&&hw.ram<16?new[]{900,1400,1800,2200}:new[]{1800,3000,3800,4500};}}
 public int preset=1, photo=0, rate=2; public bool intel=true,overlay=false,skip=true,fast=true,full=true;
 public string[] names={"Desempenho","Equilibrado","Qualidade","Máxima"};
 public string[] modes={"FSR Balanceado","FSR Qualidade","FSR Ultra Qualidade","FSR 100% • Series X"};
 public string[] caps={"30","40","60","120","240"};
 public int res=0, fsr=-1,tex=-1,sharp=0,version=0,streamId=-1,cardId=-1,keepId=-1,stats=0,ev=4;
 public bool sync=false,hdr=false,lag=false;
 public string[] sizes={"1920x1080","1664x936","1600x900","1280x720","2560x1440","3840x2160","3440x1440","2560x1080","3840x1600","5120x2160","5120x1440","3840x1080"};
 public string Resolution {get{return sizes[res].Replace("x"," × ");}}
 public int mode {get{return fsr<0?preset:fsr;}}
 public int texture {get{return tex<0?(preset==0?1:0):tex;}}
 public string[] textureNames={"Completas","1 nível abaixo","2 níveis abaixo"};
 public int stream {get{return Streams[streamId<0?Math.Min(2,preset):streamId];}}
 public int keep {get{return Retain[keepId<0?Math.Min(2,preset):keepId];}}
 public int card {get{return Math.Min(hw.mb>=2048?hw.mb:16384,int.Parse(Cards[cardId<0?(preset==0?1:2):cardId]));}}
 public string Number(double x){return x.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture);}
 public string Internal {
  get{double factor=new[]{.58,.667,.77,1.0}[mode];
  return string.Join(" × ",sizes[res].Split('x').Select(z=>{int p=int.Parse(z);return (16*Math.Min(p/16,(int)Math.Floor(p*factor/16+.5))).ToString();}));}
 }
 public bool custom {get{return mode!=preset||texture!=(preset==0?1:0)||stream!=Streams[Math.Min(preset,2)]||keep!=Retain[Math.Min(preset,2)]||card!=int.Parse(Cards[preset==0?1:2]);}}
 public void Choose(int n){preset=n;fsr=tex=streamId=cardId=keepId=-1;}
 public void Recommended(){Choose((hw.Vram>0&&hw.Vram<8)||(hw.ram>0&&hw.ram<16)?0:hw.Vram>=12&&hw.ram>=24?2:1);dlss=hw.Rtx&&File.Exists(PathAt(@"bin\dlss\nvngx_dlss.dll"));res=sharp=version=stats=0;ev=4;sync=hdr=lag=overlay=false;full=fast=intel=true;rate=2;}
 public int Step(int x,int count,int delta){return (x+count+delta)%count;}
 public void Adjust(int id,int d){
 switch(id){
 case 100:res=Step(res,sizes.Length,d);break;
 case 101:fsr=Step(mode,4,d);break;
 case 102:sharp=Step(sharp,11,d);break;
 case 103:int selected=Step(Dlss?3:version,hw.Rtx?4:3,d);dlss=selected==3;version=dlss?0:selected;break;
 case 104:ev=Step(ev,9,d);break;
 case 105:hdr=!hdr;break;
 case 106:intel=!intel;break;
 case 107:rate=Step(rate,caps.Length,d);break;
 case 108:sync=!sync;break;
 case 109:full=!full;break;
 case 110:stats=Step(stats,3,d);overlay=stats!=0;break;
 case 111:if(!intel)lag=!lag;break;
 case 112:tex=Step(texture,3,d);break;
 case 113:streamId=Step(streamId<0?Math.Min(preset,2):streamId,4,d);break;
 case 114:cardId=Step(cardId<0?(preset==0?1:2):cardId,4,d);break;
 case 115:keepId=Step(keepId<0?Math.Min(preset,2):keepId,4,d);break;
 case 116:fast=!fast;break;
 case 117:controls=Step(controls,3,d);break;
 case 118:prompts=Step(prompts,5,d);break;
 case 119:hud=Step(hud,5,d);break;
 case 120:first=!first;break;
 case 121:weather=!weather;break;
 case 122:language=Step(language,5,d);break;
 }}
 public string Extras(){return string.Join(",",new[]{res,fsr,tex,sharp,version,streamId,cardId,keepId,stats,ev,sync?1:0,hdr?1:0,lag?1:0});}
 public void Restore(string data){
 string[] a=data.Split(',');int[] max={sizes.Length-1,3,2,10,2,3,3,3,2,8,1,1,1};int[] v=new int[13];
 if(a.Length!=13)return;
 for(int i=0;i<13;i++)if(!int.TryParse(a[i],out v[i])||v[i]>max[i]||v[i]<((i==1||i==2||(i>=5&&i<=7))?-1:0))return;
 res=v[0];fsr=v[1];tex=v[2];sharp=v[3];version=v[4];streamId=v[5];cardId=v[6];keepId=v[7];stats=v[8];overlay=stats!=0;ev=v[9];sync=v[10]==1;hdr=v[11]==1;lag=v[12]==1;
 }
 public string ini=PathAt("Preferencias.txt");
 public void Read(){
  if(!File.Exists(ini))return;
  var t=File.ReadAllLines(ini); if(t.Length<9)return;
  int n;
  if(int.TryParse(t[0],out n)&&n>=0&&n<4)preset=n;
  if(int.TryParse(t[1],out n)&&n>=0&&n<3)photo=n;
  if(int.TryParse(t[2],out n)&&n>=0&&n<caps.Length)rate=n;
  intel=t[3]=="1";overlay=t[4]=="1";skip=t[5]=="1";fast=t[6]=="1";full=t[7]=="1";
  if(Directory.Exists(t[8]))Pick(t[8]);stats=overlay?1:0;if(t.Length>9)Restore(t[9]);if(t.Length>10)MoreRead(t[10]);
 }
 public string B(bool b){return b?"1":"0";}
 public void Save(){File.WriteAllLines(ini,new[]{preset.ToString(),photo.ToString(),rate.ToString(),B(intel),B(overlay),B(skip),B(fast),B(full),game,Extras(),More()},Encoding.UTF8);}
 public string Check(){
  if(string.IsNullOrEmpty(game))return "Selecione a pasta do jogo";
  if(Dlss&&!File.Exists(PathAt(@"bin\dlss\nvngx_dlss.dll")))return "DLSS ausente. Selecione FSR.";
  foreach(string file in new[]{@"bin\clancy.exe",@"bin\D3D12\D3D12Core.dll",@"bin\fsr\amd_fidelityfx_loader_dx12.dll",@"bin\fsr\amd_fidelityfx_upscaler_dx12.dll"})
   if(!File.Exists(PathAt(file)))return "Arquivo ausente • "+file;
  if(intel&&(!File.Exists(PathAt(@"bin\xess\libxess_fg.dll"))||!File.Exists(PathAt(@"bin\xess\libxell.dll"))))return "Bibliotecas Intel ausentes";
  if(!Directory.Exists(game)||!File.Exists(Path.Combine(game,"game_scarlett_master.exe")))return "Selecione a pasta do jogo em Ajustes";
  return "";
 }
 [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx([In, Out] uint[] buffer);
 public static int Workers(ulong mb){return Math.Min(Math.Max(1,Environment.ProcessorCount-1),mb>=12000?8:mb>=8000?6:mb>=6000?5:mb>=4200?4:mb>=3000?3:2);}
 public static int RamGiB(){var data=new uint[16];data[0]=64;return GlobalMemoryStatusEx(data)?(int)((((ulong)data[3]<<32)|data[2])+(1UL<<29)>>30):0;}
 public static ulong Available(){var data=new uint[16];data[0]=64;return GlobalMemoryStatusEx(data)?(((ulong)data[5]<<32)|data[4])>>20:0;}
 public ProcessStartInfo Plan(bool prep,ulong free){
  string path=Path.Combine(game,"game_scarlett_master.exe");
  var p=new ProcessStartInfo(PathAt(@"bin\clancy.exe"),"run \""+path+"\" --execute --console "+(mode==3?"series-x":"series-s")+" --stream-budget "+stream+" --card-budget "+card.ToString());
  p.WorkingDirectory=root;p.UseShellExecute=false;p.CreateNoWindow=true;
  p.RedirectStandardError=p.RedirectStandardOutput=true;
  var e=p.EnvironmentVariables;
  foreach(string k in e.Keys.Cast<string>().ToArray())if(k.StartsWith("CLANCY_",StringComparison.OrdinalIgnoreCase))e.Remove(k);
  Action<string,string> set=(k,v)=>e["CLANCY_"+k]=v;
  set("SDL_PATH",PathAt(@"bin\sdl"));set("GAME_DIR",game);set("CACHE_DIR",PathAt("Cache"));set("DATA_DIR",PathAt("Dados"));
  set("FSR_PATH",PathAt(@"bin\fsr"));set("SHADER_REPLACE",PathAt(@"bin\shader-replace"));
  set("UPSCALER",Dlss?"dlss":"fsr");if(Dlss)set("DLSS_PATH",PathAt(@"bin\dlss"));
  set("CONTROLS",new[]{"auto","mnk","pad"}[controls]);set("PROMPTS",new[]{"auto","keys","xbox","playstation","nintendo"}[prompts]);
  set("HUD_SCALE",hudSizes[hud]);set("LANGUAGE",new[]{"pt-BR","auto","en","es","fr"}[language]);
  set("WEATHER_FIX",B(weather));set("FIRST_PERSON",B(first));set("UPSCALER_SCALE",new[]{"0.58","0.667","0.77","1.0"}[mode]);
  set("RESOLUTION",sizes[res]);set("SHARPENING",Number(sharp/10.0));set("EXPOSURE",Number((ev-4)/4.0));
  set("HDR",B(hdr));set("VSYNC",B(sync));if(hw.Nvidia)set("REFLEX",lag&&!intel?"on":"off");else if(hw.vendor=="AMD")set("ANTILAG2",B(lag&&!intel));
  if(version>0&&!Dlss)set("FSR_VERSION",version==1?"3":"4");set("FRAME_RATE",caps[rate]);
  set("FRAME_GENERATION","off");set("XESS_FG",intel?"2":"0");set("XESS_PATH",PathAt(@"bin\xess"));
  set("TEXTURE_DETAIL",new[]{"full","1 level down","2 levels down"}[texture]);set("DISPLAY_MODE",full?"borderless":"windowed");
  set("PERF_OVERLAY",new[]{"off","mini","medium"}[stats]);set("SKIP_INTRO",B(skip));set("NO_MODS","1");if(hw.Intel)set("EVEN_PACING",B(lag&&!intel));
  set("HEAP_MB","64");set("TEXHEAP_MB","16");set("PACK_COPIES","1");set("ALIAS_REUSE","1");
  set("STREAM_LOAN","1");set("RECORD_PRIORITY","1");if(free>0&&free<3072)set("DSTORAGE_WORKERS","2");
  set("KEEP_DRAWN_PIPELINES","1");set("DRAWN_CAP",keep.ToString());set("KEEP_GRAPHICS_PIPELINES","0");
  set("PIPELINES_ALL","0");set("PIPELINE_BLOBS_MEMORY_MB",free>0&&free<3072?"128":"256");set("PIPELINE_BLOBS","1");
  set("WARM_MANIFEST","1");set("PIPELINE_SCAN","1");set("COMPILER_GUARD","1");
  set("PIPELINE_BACKGROUND_THREADS",free>0&&free<3072?"1":"2");set("PIPELINE_HOLD",!fast?"all":"drawn");
  set("PIPELINE_HOLD_PRIORITY",prep?"normal":"below");
  set("PRELOAD_THREADS",(prep?Workers(free):Math.Min(4,Workers(free))).ToString());
  set("PRELOAD",B(prep));return p;
 }
}
partial class Surface {
 public bool showPix;
 public readonly string pix=ReadPix();
 static string ReadPix(){
  try{string key=File.ReadAllText(Config.PathAt("Apoio.txt")).Trim();
   if(System.Text.RegularExpressions.Regex.IsMatch(key,@"^[a-zA-Z0-9@.+_-]{5,64}$"))return key;
  }catch(IOException){}catch(UnauthorizedAccessException){}
  return "";
 }
 public Config c=new Config();public int tab,page,hover=-1,focus=-1;
 public bool busy,preparing;public string note="",check=""; public ulong free;
 public Image image;public string[] pics={"Vice City","Historia","Leonida"};
 public List<Tuple<Rectangle,int>> zones=new List<Tuple<Rectangle,int>>();
 public void LoadPic(){if(image!=null)image.Dispose();image=null;try{image=Image.FromFile(Config.PathAt(@"Fotos\"+pics[c.photo]+".jpg"));}catch{}}
 public void ReleasePic(){if(image!=null)image.Dispose();image=null;}
 Graphics g; public static Color C(string h){return ColorTranslator.FromHtml("#"+h);}
 const string orange="FF792E",white="F7F5F3",grey="ABAAB0",dim="83838C",line="303035",panel="1D1D20",black="0D0D0F";
 public void R(int x,int y,int w,int h,string color,int r=0){
 using(var b=new SolidBrush(C(color))){
 if(r==0){g.FillRectangle(b,x,y,w,h);return;}
 using(var s=new GraphicsPath()){int a=2*r;s.AddArc(x,y,a,a,180,90);s.AddArc(x+w-a,y,a,a,270,90);s.AddArc(x+w-a,y+h-a,a,a,0,90);s.AddArc(x,y+h-a,a,a,90,90);s.CloseFigure();g.FillPath(b,s);}
 }}
 public void T(string txt,int x,int y,int w,int h,int size,string col,bool bold=false,bool center=false,string face="Segoe UI",bool italic=false){
 using(var b=new SolidBrush(C(col)))using(var f=new Font(face,size,(bold?FontStyle.Bold:0)|(italic?FontStyle.Italic:0),GraphicsUnit.Pixel))
 using(var sf=new StringFormat()){sf.Alignment=center?StringAlignment.Center:StringAlignment.Near;sf.LineAlignment=StringAlignment.Center;sf.FormatFlags=StringFormatFlags.NoWrap;sf.Trimming=StringTrimming.EllipsisCharacter;g.DrawString(txt,f,b,new RectangleF(x,y,w,h),sf);}}
 public void Hit(int id,int x,int y,int w,int h){zones.Add(Tuple.Create(new Rectangle(x,y,w,h),id));}
 public int At(int x,int y){foreach(var a in zones)if(a.Item1.Contains(x,y))return a.Item2;return -1;}
 bool Hot(int id){return hover==id||focus==id;}
 void Btn(int id,string s,int x,int y,int w,int h,bool primary=false){
 Hit(id,x,y,w,h);R(x,y,w,h,primary?(Hot(id)?"FF9B56":orange):(Hot(id)?"404045":"28282D"),8);
 T(s,x,y-1,w,h,15,primary?black:white,true,true);}
 void Header(string title,string sub){
 T(title,257,73,735,52,33,white,true);T(sub,259,126,740,26,15,grey);}
 void Row(int n,string label,string val,string desc,int id){
 int y=177+n*79;R(261,y+76,752,1,line);
 T(label,260,y+4,450,32,17,white,true);T(desc,260,y+35,511,24,13,grey);
 if(id>=0)Btn(id,val,787,y+14,226,44);else T(val,770,y+14,250,44,16,orange,true,true);
 }
 string On(bool value){return value?"Ativado":"Desativado";}
 void ControlRow(int i,int id,string name,string info,string value,bool multi=true,bool enabled=true){
 int y=185+i*65;
 T(name,260,y,461,29,16,enabled?white:grey,true);
 T(info,260,y+27,487,25,13,grey);
 R(260,y+59,752,1,line);
 if(enabled){Hit(id, multi?807:761,y+6,multi?205:251,42);if(multi)Hit(id+100,761,y+6,46,42);}
 R(761,y+6,251,42,enabled&&(Hot(id)||Hot(id+100))?"37373D":"232327",7);
 if(multi){
 T("‹",761,y+3,46,43,24,Hot(id+100)?white:orange,true,true);
 T("›",966,y+3,46,43,24,Hot(id)?white:orange,true,true);
 T(value,804,y+5,166,42,14,white,true,true);}
 else{T(value,775,y+5,173,42,14,enabled?white:dim,true);
 bool active=value=="Ativado"||value=="Intel XeSS 2×"||value=="Sem bordas";
 R(950,y+16,44,22,active?orange:"47474F",11);R(active?974:953,y+19,16,16,active?black:white,8);}
 }
 void GraphicsMenu(){
 T("Gráficos",256,61,275,47,32,white,true);
 T(c.hw.vendor+"   /   "+c.hw.Summary,466,68,345,33,12,grey,true);
 Btn(73,"Aplicar recomendado",820,65,192,40);
 string[] tabs={"Imagem","Fluidez","Memória"};
 R(260,164,752,1,line);
 for(int i=0;i<3;i++){int x=260+i*131;Hit(70+i,x,115,123,50);T(tabs[i],x,116,123,43,16,i==tab?orange:Hot(70+i)?white:grey,true,true);if(i==tab)R(x,162,123,3,orange,1);}
 T(c.mode==3?"Series X   /   100%":"Series S   /   "+c.ModeName,765,116,248,42,13,c.mode==3?orange:grey,true,true);
 if(tab==0){
 ControlRow(0,100,"Resolução de saída","F10 salva a saída para o próximo início. Interna ≈ "+c.Internal+".",c.Resolution);
 ControlRow(1,101,c.Dlss?"Escala do DLSS":"Escala do FSR",c.mode==3?"Series X exige mais VRAM e usa alinhamento de 16 pixels.":"Escalas menores reduzem a resolução interna.",new[]{"Balanceado","Qualidade","Ultra Qualidade","100% · Series X"}[c.mode]);
 ControlRow(2,102,"Nitidez","Aumente aos poucos para evitar contornos artificiais.",c.sharp==0?"Desativada":(c.sharp*10)+"%");
 ControlRow(3,103,"Reconstrução de imagem",c.hw.Rtx?"DLSS para GeForce RTX ou FSR.":"A seleção automática usa a versão disponível do FSR.",c.Dlss?"NVIDIA DLSS":new[]{"FSR automático","FSR 3.1","FSR 4"}[c.version]);
 ControlRow(4,104,"Exposição","Ajusta o brilho da cena sem alterar a resolução.",((c.ev-4)/4.0).ToString("+0.00;-0.00;0.00")+" EV");
 ControlRow(5,105,"HDR","Use apenas se a tela e o Windows estiverem com HDR ativo.",On(c.hdr),false);
 }else if(tab==1){
 ControlRow(0,106,"Geração de quadros","XeSS intercala imagens. Desative se notar instabilidade.",c.intel?"Intel XeSS 2×":"Desativada",false);
 ControlRow(1,107,"Limite de FPS","Aplica-se aos quadros renderizados antes da interpolação.",c.caps[c.rate]+" FPS");
 ControlRow(2,108,"Sincronização vertical","Evita cortes na imagem, mas pode aumentar o atraso.",On(c.sync),false);
 ControlRow(3,109,"Modo de exibição","Escolha entre tela sem bordas e janela.",c.full?"Sem bordas":"Janela",false);
 ControlRow(4,110,"Painel de desempenho","Mostra FPS, tempo de quadro e memória. Atalho F9.",new[]{"Desativado","Compacto","Completo"}[c.stats]);
 ControlRow(5,111,c.hw.Nvidia?"NVIDIA Reflex":c.hw.Intel?"Ritmo de quadros":"AMD Anti-Lag 2",c.intel?"Desative a geração de quadros para usar esta opção.":"Requer placa e driver compatíveis.",c.intel||c.hw.vendor=="Outra"?"Indisponível":On(c.lag),false,!c.intel&&c.hw.vendor!="Outra");
 }else{
 ControlRow(0,112,"Detalhe das texturas","Reduza um nível se faltar memória ao dirigir pela cidade.",c.textureNames[c.texture]);
 ControlRow(1,113,"Streaming de texturas e geometria","Orçamento dentro da memória da placa.",c.stream+" MB");
 ControlRow(2,114,"Orçamento de VRAM","O Windows pode impor um limite menor.",c.card+" MB");
 ControlRow(3,115,"Pipelines na memória","Limita quantas pipelines recentes ficam prontas para reuso.",c.keep.ToString("N0"));
 ControlRow(4,116,"Início rápido","Prioriza as pipelines já usadas e conclui o resto em paralelo.",On(c.fast),false);
 T("VRAM configurada  •  "+c.card+" MB"+(c.hw.mb>0?" de "+c.hw.mb.ToString("N0")+" MB":""),260,510,461,29,14,white,true);
 T("Orçamento, não consumo em tempo real",705,510,308,29,12,grey,false,true);
 R(260,551,752,9,"37373F",4);R(260,551,Math.Min(752,752*c.card/Math.Max(1,c.hw.mb>0?c.hw.mb:8192)),9,orange,4);
 }
 }
 public void Draw(Graphics target){
 g=target;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
 zones.Clear();R(0,0,1060,700,"151517");R(0,0,221,700,black);R(221,0,839,47,black);
 R(0,0,4,47,orange);T("LAUNCHER DO",26,30,180,20,13,white,true);
 T("MARCÃO",22,44,196,52,36,orange,true,false,"Arial",true);
 T("GRAND THEFT AUTO VI",25,94,184,21,11,dim,true);
 string[] nav={"Início","Predefinições","Gráficos","Shaders","Ajustes","Controles","Sobre","Launchers"};
 string[] icons={"\uE80F","\uE71D","\uE7F4","\uE950","\uE713","\uE7FC","\uE946","\uE8A9"};
 for(int i=0;i<8;i++){int y=128+44*i;Hit(i,14,y,191,42);
 if(i==page||Hot(i))R(14,y,191,42,i==page?"342116":panel,8);
 if(i==page)R(14,y+9,3,27,orange,1);
 T(icons[i],29,y,28,45,17,i==page?orange:grey,false,true,"Segoe MDL2 Assets");
 T(nav[i],67,y-1,136,45,15,i==page?orange:white,i==page);}
 R(27,489,163,1,line);T("SEU COMPUTADOR",25,506,184,24,11,dim,true);
 T(c.hw.gpu,25,536,190,24,14,white,true);T(c.hw.cpu,25,562,186,22,13,grey);T(c.hw.Summary,25,586,190,22,11,grey);
 T("MARCÃO   /   2.2.0",25,642,178,25,12,dim,true);
 T("MARCÃO    /    PORTÁTIL",257,0,255,47,12,grey,true);T("F1    Início      F2    Gráficos      F3    Launchers",553,0,393,47,13,grey,false,true);
 Hit(90,966,0,47,47);Hit(91,1013,0,47,47);
 if(Hot(90))R(966,0,47,47,line);if(Hot(91))R(1013,0,47,47,"A13727");
 T("−",966,0,47,45,22,white,false,true);T("×",1013,0,47,45,22,white,false,true);
 if(page==0){
 if(image==null){
 using(var bg=new LinearGradientBrush(new Rectangle(220,46,842,300),C("351927"),C("FE7D31"),15f))g.FillRectangle(bg,221,47,839,296);
 using(var sun=new SolidBrush(C("FFD36E")))g.FillEllipse(sun,765,72,185,185);
 for(int i=0;i<12;i++)R(742,162+i*10,230,1+i/3,"ED7336");
 Random rng=new Random(62);
 for(int j=0;j<2;j++)for(int x=525;x<1060;){int w=rng.Next(18,58),y=310-rng.Next(28,154)+j*45;
 R(x,y,w,344-y,j==0?"622B36":"281D2A");if(j==0)R(x+w/2,y-21,2,21,"622B36");
 for(int yy=y+7;yy<314;yy+=9)for(int xx=x+4;xx<x+w-6;xx+=7)if(rng.Next(4)==0)R(xx,yy,3,3,"FFB05C");x+=w+3;}
 }
 if(image!=null){
 var src=new RectangleF(0,0,image.Width,image.Height);
 float h=image.Width*296f/839f;if(h<=image.Height){src.Y=(image.Height-h)*(c.photo==1?.02f:.34f);src.Height=h;}
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(image,new Rectangle(221,47,839,296),src,GraphicsUnit.Pixel);}
 using(var shade=new LinearGradientBrush(new Rectangle(220,46,842,300),Color.FromArgb(228,9,8,10),Color.FromArgb(8,9,8,10),0f))g.FillRectangle(shade,221,47,839,296);
 using(var shade=new LinearGradientBrush(new Rectangle(220,226,842,120),Color.Transparent,C("151517"),90f))g.FillRectangle(shade,221,227,839,116);
 T("MODO HISTÓRIA",258,89,320,25,13,orange,true);
 T("Grand Theft",254,119,500,62,51,white,true,false,"Arial",true);
 T("Auto VI",254,171,470,62,51,white,true,false,"Arial",true);
 T(c.Resolution+"   /   "+(c.intel?"Intel XeSS FG 2×":"Sem geração de quadros"),259,246,460,29,16,white,true);
 if(image!=null){Btn(20,"‹",924,266,40,36);Btn(21,"›",973,266,40,36);}
 T(c.custom?"Perfil personalizado":"Perfil de jogo",258,347,370,40,23,white,true);
 int preview=hover>=10&&hover<14?hover:focus;string[] tips={"Menos carga na GPU com escala de 58% e texturas leves.","Escala de 67% com texturas completas para equilibrar qualidade e FPS.","Escala de 77% e mais memória para texturas.","Escala de 100% com maior uso de VRAM."};T(preview>=10&&preview<14?tips[preview-10]:summary,259,388,752,25,15,grey);Btn(73,"Ajustar ao meu PC",824,344,189,40);
 for(int i=0;i<4;i++){int x=261+190*i;Hit(10+i,x,435,181,48);
 R(x,435,181,48,c.preset==i&&!c.custom?orange:Hot(10+i)?"3A3A40":"26262B",8);
 T(c.names[i],x,434,181,48,15,c.preset==i&&!c.custom?black:white,true,true);}
 string[] keys={"RENDERIZAÇÃO","TEXTURAS","LIMITE DE FPS"};
 string[] vals={c.ModeName,c.textureNames[c.texture],c.caps[c.rate]+" FPS de base"};
 for(int i=0;i<3;i++){int x=260+255*i;Hit(330+i,x,502,242,79);R(x,502,242,79,Hot(330+i)?"35271F":panel,10);T(keys[i],x+12,512,212,23,11,dim,true);T(vals[i],x+12,537,204,30,15,white,true);T("›",x+215,523,23,33,22,orange,true);}
 }else if(page==1){
 Header("Predefinições","O perfil define escala, texturas e memória. A resolução escolhida é mantida.");
 string[] desc={"Texturas reduzidas e menor orçamento de streaming.","Texturas completas e reconstrução em Qualidade.","Ultra Qualidade e mais espaço para texturas.","Series X em escala 100%. Usa mais VRAM e pode travar."};
 for(int i=0;i<4;i++)Row(i,c.names[i],c.preset==i&&!c.custom?"✓   Selecionado":"Usar perfil",desc[i],10+i);
 T("Na saída Full HD, a escala de 100% pode resultar em 1920 × 1072 internos.",259,520,740,28,14,grey);
 }else if(page==2){
 GraphicsMenu();
 }else if(page==3){
 Header("Shaders e pipelines","Reutilize o cache entre partidas e reduza a espera na entrada do jogo.");
 Row(0,"Preparação antecipada","Cache em disco","O motor prepara pipelines conhecidos e sai antes da partida.",-1);
 Row(1,"Início rápido",c.fast?"Ativado":"Desativado","Prioriza os já usados e deixa duas tarefas em segundo plano.",34);
 Row(2,"Compilação antecipada","Até "+Config.Workers(free)+" tarefas","Ajuste automático com "+free.ToString("N0")+" MB de RAM livre.",-1);
 Row(3,"Pipelines residentes","Até "+c.keep,"Limite de retenção na memória para este perfil.",-1);
 Row(4,"Cache de compilação","Abrir cache","O cache é exclusivo deste launcher. A primeira vez pode demorar.",51);
 }else if(page==5){
 Header("Controles e jogo","No jogo, F10 abre o menu. Use o direcional, A ou ✕ para escolher e B ou ○ para voltar.");
 ControlRow(0,117,"Dispositivo de entrada","Automático acompanha o teclado ou o controle em uso.",c.inputs[c.controls]);
 ControlRow(1,118,"Ícones de botões","Automático identifica Xbox, PlayStation ou Nintendo.",c.buttons[c.prompts]);
 ControlRow(2,119,"Tamanho do radar","Escala experimental do radar no canto da tela.",c.hudSizes[c.hud]);
 ControlRow(3,120,"Câmera em primeira pessoa","Requer a versão 1.0.2.1 do jogo. Atalho F7.",On(c.first),false);
 ControlRow(4,121,"Correção do clima","Experimental. Use se o clima parar de mudar.",On(c.weather),false);
 ControlRow(5,122,"Idioma do motor","Altera os menus do Clancy, sem mudar o idioma do jogo.",c.langs[c.language]);
 }else if(page==7){Library();}else if(page==6){
 Header("Sobre o launcher","Versão 2.2.0   /   Windows x64   /   Confira os requisitos de DirectX 12 do Clancy.");
 Row(0,"João Pedro","@joao.pedromag","Desenvolvedor do Launcher do Marcão  •  Instagram",84);
 Row(1,"Apoiar via Pix",pix==""?"Pedir pelo Instagram":showPix?"Copiar chave":"Mostrar chave",pix==""?"Contribuição opcional. Peça a chave ao desenvolvedor.":showPix?pix:"Confira o destinatário no aplicativo do banco antes de pagar.",85);
 Row(2,"Clancy 1.8.2","Ver projeto","Motor de compatibilidade e compilação de pipelines.",80);
 Row(3,"Inspirações e créditos","Ver créditos","MiniXS Launcher, Sherex AMD e LarpCity.",82);
 Row(4,"Edição portátil","Ver atualizações","Sem instalação. Atualizações são opcionais e verificadas.",86);
 }else{
 Header("Ajustes","Busca automática de versões ao abrir. A instalação pede confirmação.");Btn(86,"Ver atualizações",820,70,190,43);
 Row(0,"Pasta do jogo","Selecionar pasta",c.game==""?"Escolha a pasta que contém game_scarlett_master.exe.":c.game,40);
 Row(1,"Pular introdução",c.skip?"Ativado":"Desativado","Mantém as cenas do modo história.",35);
 Row(2,"Dados e saves","Abrir pasta","Pasta própria. Os saves de outros launchers não são importados.",52);
 Row(3,"Diagnóstico","Abrir registros","Veja a saída do motor e os erros da última execução.",53);
 Row(4,"Preferências","Restaurar padrão","Restaura os controles sem apagar saves ou shaders.",41);}
 R(221,610,839,90,black);R(221,610,839,1,line);
 string state=note!=""?note:missing?"Primeiro uso  •  baixe o motor":check!=""?check:c.hw.Vram<8?"Confira os requisitos em Sobre":"Pronto para jogar";
 R(261,651,9,9,c.hw.Vram<8||busy||check!=""||note!=""?orange:"69D9A2",4);
 T(state,278,632,340,46,14,white,true);
 if(fetching){T("Baixando na pasta do launcher…",656,630,357,50,16,orange,true,true);}else if(!busy){if(missing){Btn(40,"Pasta do jogo",626,630,167,50);Btn(87,"Preparar motor",807,630,206,50,true);}else if(String.IsNullOrEmpty(c.game)){Btn(4,"Ajustes",630,630,176,50);Btn(40,"Selecionar pasta",820,630,193,50,true);}else{Btn(50,"Preparar shaders",630,630,176,50);Btn(60,"▶    JOGAR",820,630,193,50,true);}}
 else T(preparing?"Preparando pipelines…":"Jogo em execução",653,630,350,50,17,orange,true,true);
 if(focus>=0)foreach(var z in zones)if(z.Item2==focus){var a=z.Item1;a.Inflate(2,2);using(var pen=new Pen(Color.White,1))g.DrawRectangle(pen,a);}
 }
}

partial class Marcao:Form{
 Surface v=new Surface();float scale;Process proc;StreamWriter log;object sync=new object();Timer tick=new Timer();DateTime start;Point down;bool dragging;int pressed=-1;
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [STAThread] static int Main(string[] args){
  if(args.Length==2&&args[0]=="--validar"){
   try{var t=new Surface();t.free=Config.Available();t.check=t.c.Check();var report=new List<string>();report.Add("RAM livre: "+t.free);
    report.Add(t.c.hw.gpu+" | "+t.c.hw.cpu+" | "+t.c.hw.Summary);
    report.Add(t.c.Check()==""?"Arquivos OK":t.c.Check());
    foreach(string vendor in new[]{"AMD","NVIDIA","Intel"})foreach(int memory in new[]{4,6,8,10,12,16,24}){
     var x=new Config();x.hw=new Hardware{gpu=vendor=="AMD"?"Radeon":vendor=="Intel"?"Intel Arc":"GeForce RTX",vendor=vendor,mb=memory*1024,ram=memory>=12?32:16};x.Recommended();x.dlss=true;
     var test=x.Plan(false,5090);
     if(x.card>memory*1024&&memory>=6||test.EnvironmentVariables["CLANCY_UPSCALER"]!=(vendor=="NVIDIA"?"dlss":"fsr"))throw new Exception("GPU");
    }
    report.Add("21 cenários de GPU OK");
    for(int i=0;i<4;i++)foreach(bool prep in new[]{false,true})foreach(bool intel in new[]{false,true}){
     t.c.Choose(i);t.c.intel=intel;var p=t.c.Plan(prep,5000);var e=p.EnvironmentVariables;
     if(e["CLANCY_PRELOAD"]!=t.c.B(prep)||e["CLANCY_XESS_FG"]!=(intel?"2":"0")||e["CLANCY_PRELOAD_THREADS"]!="4"||!p.Arguments.Contains(i==3?"series-x":"series-s")||e["CLANCY_FRAME_GENERATION"]!="off")throw new Exception("Configuração");
    }
    if(Config.Workers(1500)>2||Config.Workers(8000)>6)throw new Exception("RAM");
    report.Add("16 perfis de processo OK");t.c=new Config();
    var cold=t.c.Plan(true,8500).EnvironmentVariables;var warm=t.c.Plan(false,4100).EnvironmentVariables;
    foreach(string k in cold.Keys)if(k.StartsWith("CLANCY_")&&cold[k]!=warm[k]&&k!="CLANCY_PRELOAD"&&k!="CLANCY_PIPELINE_HOLD_PRIORITY"&&k!="CLANCY_PRELOAD_THREADS")throw new Exception("Cache "+k);
    report.Add("Identidade do cache OK");
    for(int i=0;i<13;i++){
     t.page=i==12?7:i==11?0:i>8?i-4:i>6?2:i<5?i:0;t.missing=i==0;t.tab=i>6?i-6:0;t.c.photo=i<5||i>6?0:i-4;if(i!=11)t.LoadPic();
     using(var img=new Bitmap(1060,700))using(var g=Graphics.FromImage(img)){
      t.Draw(g);img.Save(Path.Combine(args[1],"tela"+i+".png"),System.Drawing.Imaging.ImageFormat.Png);
      if(t.At(910,650)!=(t.missing?87:40)||t.At(700,650)!=(t.missing?40:4)||t.At(75,165)!=0)throw new Exception("Controles");
     }t.ReleasePic();
    }report.Add("13 telas OK");if(Surface.ValidApp(@"\\remote\file.exe")||!Surface.ValidApp(@"C:\Jogos\App.exe")||!Surface.Summarize("60.0 fps, 16.7 ms/frame a 131 draws/frame").Contains("FPS")||t.c.Plan(false,2400).EnvironmentVariables["CLANCY_PIPELINE_BACKGROUND_THREADS"]!="1")throw new Exception("Portátil");report.Add("Biblioteca, resumo e RAM baixa OK");
    var u=new Config();u.ini=Path.Combine(args[1],"test-prefs.txt");u.Save();
    File.WriteAllLines(u.ini,File.ReadAllLines(u.ini).Take(9));u.Read();if(u.mode!=1||!u.intel)throw new Exception("Formato antigo");
    for(int j=100;j<=122;j++){
     u.hw=new Hardware{vendor="AMD",mb=8192,ram=16};u.Recommended();if(j==111)u.intel=false;
     var before=u.Plan(false,4096);u.Adjust(j,1);u.Save();var check=new Config();check.hw=u.hw;check.ini=u.ini;check.Read();
     var after=check.Plan(false,4096);
     if(check.Extras()!=u.Extras()||before.Arguments==after.Arguments&&!after.EnvironmentVariables.Keys.Cast<string>().Any(k=>k.StartsWith("CLANCY_")&&before.EnvironmentVariables[k]!=after.EnvironmentVariables[k]))throw new Exception("Ajuste "+j);
    }
    u.Recommended();if(u.Internal!="1280 × 720"||u.card!=6400||!u.intel)throw new Exception("Perfil");
    Config.PreparePad(Path.Combine(args[1],"sdl"));MenuTest(args[1]);report.Add("F10, controles automáticos, persistência e SHA-256 OK");report.Add("23 controles e preferências OK");File.WriteAllLines(Path.Combine(args[1],"teste.txt"),report);return 0;
   }catch(Exception ex){File.WriteAllText(Path.Combine(args[1],"teste.txt"),ex.ToString());return 1;}
  }
  SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  bool fresh;using(var mutex=new System.Threading.Mutex(true,"Local\\MarcaoTA6Clancy182",out fresh)){if(fresh)Application.Run(new Marcao());}
  return 0;
 }
 public Marcao(){
  Text="Launcher do Marcão";FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.CenterScreen;
  AutoScaleMode=AutoScaleMode.None;BackColor=Color.Black;DoubleBuffered=true;KeyPreview=true;
  var a=Screen.PrimaryScreen.WorkingArea;scale=Math.Min(1f,Math.Min((a.Width-12)/1060f,(a.Height-12)/700f));
  ClientSize=new Size((int)(1060*scale),(int)(700*scale));Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  try{v.c.Read();v.LoadApps();v.Metrics();}catch{v.note="Falha ao ler preferências";}v.LoadPic();UpdateInfo();
  tick.Interval=1300;tick.Tick+=(s,e)=>{if(WindowState==FormWindowState.Minimized)return;if(v.busy){v.note=(v.preparing?"Preparação":"Partida")+"  •  "+(DateTime.Now-start).ToString(@"hh\:mm\:ss");Invalidate();}else if(v.page==3){UpdateInfo();Invalidate();}};
  tick.Start();Shown+=(s,e)=>Updates(false);
 }
 void UpdateInfo(){v.missing=new[]{@"bin\clancy.exe",@"bin\D3D12\D3D12Core.dll",@"bin\fsr\amd_fidelityfx_loader_dx12.dll",@"bin\fsr\amd_fidelityfx_upscaler_dx12.dll",@"bin\xess\libxess_fg.dll",@"bin\xess\libxell.dll"}.Any(f=>!File.Exists(Config.PathAt(f)))||(v.c.Dlss&&!File.Exists(Config.PathAt(@"bin\dlss\nvngx_dlss.dll")));v.check=v.c.Check();v.free=Config.Available();}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.ScaleTransform(scale,scale);v.Draw(e.Graphics);}
 protected override void OnMouseDown(MouseEventArgs e){if(e.Button!=MouseButtons.Left)return;pressed=v.At((int)(e.X/scale),(int)(e.Y/scale));dragging=pressed<0&&e.Y<47*scale;down=e.Location;}
 protected override void OnMouseMove(MouseEventArgs e){
  if(dragging&&e.Button==MouseButtons.Left){Left+=e.X-down.X;Top+=e.Y-down.Y;return;}
  int h=v.At((int)(e.X/scale),(int)(e.Y/scale));if(h!=v.hover){v.hover=h;v.focus=-1;Cursor=h<0?Cursors.Default:Cursors.Hand;Invalidate();}}
 protected override void OnMouseUp(MouseEventArgs e){dragging=false;int h=v.At((int)(e.X/scale),(int)(e.Y/scale));if(e.Button==MouseButtons.Left&&pressed==h&&h>=0)Act(h);pressed=-1;}
 protected override bool ProcessCmdKey(ref Message m,Keys key){
  if(key==Keys.F1||key==Keys.F2||key==Keys.F3){Act(key==Keys.F1?0:key==Keys.F2?2:7);return true;}if(key==(Keys.Control|Keys.O)){Act(40);return true;}if(key==Keys.Tab||key==(Keys.Tab|Keys.Shift)){var ids=v.zones.Select(z=>z.Item2).Distinct().ToList();if(ids.Count>0)v.focus=ids[(ids.IndexOf(v.focus)+(key==Keys.Tab?1:-1)+ids.Count)%ids.Count];Invalidate();return true;}
  if((key==Keys.Enter||key==Keys.Space)&&v.focus>=0){Act(v.focus);return true;}if(key==Keys.Escape){Act(0);return true;}return base.ProcessCmdKey(ref m,key);}
 protected override void OnFormClosing(FormClosingEventArgs e){if((installing||v.fetching)&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;WindowState=FormWindowState.Minimized;return;}if(v.busy&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;WindowState=FormWindowState.Minimized;}else v.ReleasePic();base.OnFormClosing(e);}
 void Act(int id){
  try{
   if(installing)return;if(v.fetching&&id!=90)return;if(id==87){Fetch();return;}if(id==86){Updates(true);return;}v.focus=-1;if(id==91){Close();return;}if(id==90){WindowState=FormWindowState.Minimized;return;}
   if(id<8){v.showPix=false;v.page=id;v.note="";UpdateInfo();if(id==0&&v.image==null)v.LoadPic();Invalidate();return;}
   if(v.busy)return;
   var c=v.c;v.note="";
   if(id>=300&&id<=322){Launchers(id);return;}if(id>=330&&id<=332){v.page=2;v.tab=new[]{0,2,1}[id-330];Invalidate();return;}if(id>=10&&id<14)c.Choose(id-10);
   if(id>=70&&id<73){v.tab=id-70;Invalidate();return;}
   if(id==73){c.Recommended();v.note="Perfil recomendado aplicado";}
   if(id>=100&&id<=122)c.Adjust(id,1);
   if(id>=200&&id<=222)c.Adjust(id-100,-1);
   if(id==20||id==21){c.photo=(c.photo+(id==20?2:1))%3;v.LoadPic();}

   if(id==34)c.fast=!c.fast;if(id==35)c.skip=!c.skip;
   if(id==40)using(var dialog=new FolderBrowserDialog()){dialog.Description="Selecione a pasta que contém game_scarlett_master.exe";dialog.ShowNewFolderButton=false;
    if(Directory.Exists(c.game))dialog.SelectedPath=c.game;
    if(dialog.ShowDialog(this)==DialogResult.OK){if(!c.Pick(dialog.SelectedPath)){v.note="Pasta sem o executável do jogo";v.page=4;Invalidate();return;}v.page=0;}}
   if(id==84||(id==85&&v.pix=="")){Process.Start(new ProcessStartInfo("https://www.instagram.com/joao.pedromag/"){UseShellExecute=true});return;}
   if(id==85){if(v.showPix){Clipboard.SetText(v.pix);v.note="Chave Pix copiada";v.showPix=false;}else{v.showPix=true;v.note="Confira o destinatário no banco";}Invalidate();return;}
   if(id>=80&&id<=82){
    string target=new[]{"https://github.com/ka1qux/clancy-larp/releases/tag/v1.8.2","https://github.com/Androtim/MiniXS-Launcher","https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/blob/main/Creditos.txt"}[id-80];
    Process.Start(new ProcessStartInfo(target){UseShellExecute=true});return;
   }
   if(id==41){resetMenu=true;var game=c.game;v.c=c=new Config();c.game=game;v.LoadPic();}
   if(id>=51&&id<=53){string dir=Config.PathAt(new[]{"Cache","Dados","Registros"}[id-51]);Directory.CreateDirectory(dir);Process.Start(new ProcessStartInfo(dir){UseShellExecute=true});return;}
   c.Save();UpdateInfo();
   if(id==50||id==60){if(v.check!=""){v.page=4;}else if((c.hw.Vram<8||c.hw.vendor=="Outra")&&MessageBox.Show(this,"A placa detectada pode não atender aos requisitos do Clancy. Continuar?",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes){return;}else Run(id==50);}
  }catch(Exception ex){v.note="Erro ao executar a ação";MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
  Invalidate();
 }
 void Write(object sender,DataReceivedEventArgs e){if(e.Data==null)return;lock(sync)try{if(log!=null){log.WriteLine(e.Data);if(e.Data.Contains("ms/frame")||e.Data.Contains("ERROR"))log.Flush();}}catch(IOException){}}
 void Run(bool prep){
  if(v.busy)return;
  string name=prep?"preparo":"partida";
  foreach(string sub in new[]{"Cache","Dados","Registros"})Directory.CreateDirectory(Config.PathAt(sub));
  string path=Config.PathAt("Registros\\"+name+".log");
  Config.PreparePad(Config.PathAt(@"bin\sdl"));var plan=v.c.Plan(prep,v.free);string title=v.c.TitleFolder();v.c.Menu(plan,title,resetMenu);resetMenu=false;
  log=new StreamWriter(path,false,Encoding.UTF8);log.AutoFlush=false;
  log.WriteLine("Launcher do Marcão | Clancy 1.8.2 | "+DateTime.Now+" | "+v.c.names[v.c.preset]+" | workers "+plan.EnvironmentVariables["CLANCY_PRELOAD_THREADS"]);
  proc=new Process();proc.StartInfo=plan;proc.OutputDataReceived+=Write;proc.ErrorDataReceived+=Write;
  try{proc.Start();}catch{log.Close();log=null;proc.Dispose();throw;}
  v.busy=true;v.preparing=prep;start=DateTime.Now;v.note=prep?"Iniciando preparação…":"Iniciando jogo…";
  proc.BeginOutputReadLine();proc.BeginErrorReadLine();
  System.Threading.ThreadPool.QueueUserWorkItem(delegate{
   proc.WaitForExit();int code=proc.ExitCode;
   lock(sync){try{log.Close();}catch{}log=null;}
   BeginInvoke((Action)delegate{
    proc.Dispose();proc=null;v.busy=false;v.note=code==0?(prep?"Preparação encerrada":"Partida encerrada"):"Falha • veja Ajustes e Registros";
    if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;
    try{v.c.ImportMenu(title);if(!prep)v.Metrics();}catch{v.note="Confira os ajustes do F10";}v.LoadPic();UpdateInfo();Invalidate();});
  });
  if(!prep){WindowState=FormWindowState.Minimized;v.ReleasePic();}
 }
}
