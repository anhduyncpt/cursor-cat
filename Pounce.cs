using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;

partial class Pounce:Form {
 [DllImport("user32")] static extern bool SetProcessDPIAware();
 [DllImport("user32")] static extern bool RegisterHotKey(IntPtr h,int id,int mod,int key);
 [DllImport("user32")] static extern bool RegisterRawInputDevices(ref Device d,uint count,int size);
 [DllImport("user32")] static extern uint GetRawInputData(IntPtr h,uint cmd,IntPtr data,ref uint len,int header);
 [StructLayout(LayoutKind.Sequential)] struct Device {public ushort page,usage;public uint flags;public IntPtr target;}
 [DllImport("user32")] static extern bool DestroyIcon(IntPtr h);
 [DllImport("user32")] static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dest,ref Point p,ref Size sz,IntPtr src,ref Point zero,int key,ref uint blend,int flags);
 [DllImport("gdi32")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32")] static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32")] static extern bool DeleteDC(IntPtr dc);
 [DllImport("winmm")] static extern uint timeBeginPeriod(uint ms);
 [DllImport("winmm")] static extern uint timeEndPeriod(uint ms);
 const int Custom=4;
 static int[] colors={0x171720,0xEE9653,0xFFF1D9,0x839EE6,0x171720};
 static readonly string coatPath=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PounceCat","coat.txt");
 static int LoadCoat(string path){
  try{
   string[] parts=System.IO.File.ReadAllLines(path);
   int selected,rgb;
   if(parts.Length==2 && int.TryParse(parts[0],out selected) && selected>=0 && selected<=Custom &&
      int.TryParse(parts[1],out rgb) && rgb>=0 && rgb<=0xffffff){colors[Custom]=rgb;return selected;}
  }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
  return 0;
 }
 static void SaveCoat(string path,int selected){
  System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
  System.IO.File.WriteAllLines(path,new[]{selected.ToString(),colors[Custom].ToString()});
 }
 void RefreshIcon(){
  using(var b=Draw(48,coat,"sit",1,1)){
   IntPtr i=b.GetHicon();var old=tray.Icon;
   try{tray.Icon=(Icon)Icon.FromHandle(i).Clone();}finally{DestroyIcon(i);}
   if(old!=null)old.Dispose();
  }
 }
 int[] sizes={56,80,104,136};
 double stride,pace,sleep,reach,fall,previousTime;
 static bool test;
 int frames;
 int coat,scale=1,dir,turns;
 bool paused,down,drag;
 long moved,pressed=-500,roll,dizzy,turn,last;
 Point prev=Cursor.Position,origin;
 double x,y;
 string pose="";
 Stopwatch clock=Stopwatch.StartNew();
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 NotifyIcon tray=new NotifyIcon();
 ContextMenuStrip menu=new ContextMenuStrip();
 ToolStripMenuItem pause=new ToolStripMenuItem("Pause");
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var p=base.CreateParams;
  // Layered, click-through, tool window, no activation.
  p.ExStyle|=0x80000|0x20|0x80|0x8000000;return p;}}
 [STAThread] static void Main(string[] args){
  SetProcessDPIAware();Application.EnableVisualStyles();
  if(args.Length>0 && args[0]=="/preview"){Strict=true;Preview();return;}
  test=args.Length>0 && args[0]=="/test";Strict=test;
  bool first;using(var guard=new Mutex(true,test?"Local\\PounceTest":"Local\\PounceDesktopCat",out first))if(first)Application.Run(new Pounce());
 }
 Pounce(){
  FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
  StartPosition=FormStartPosition.Manual;Location=prev;Size=new Size(100,100);
  x=prev.X+38;y=prev.Y-39;
  if(RegisterHotKey(Handle,1,0x4003,(int)Keys.P))pause.ShortcutKeyDisplayString="Ctrl+Alt+P";
  Device d=new Device{page=1,usage=2,flags=0x100,target=Handle};
  RegisterRawInputDevices(ref d,1,Marshal.SizeOf(d));
  coat=LoadCoat(coatPath);LoadFace(facePath);RefreshIcon();
  menu.Items.Add("Pounce   /   Desktop cat").Enabled=false;
  menu.Items.Add(new ToolStripSeparator());pause.Click+=(s,e)=>Toggle();menu.Items.Add(pause);
  Choices("Coat",new[]{"Midnight","Marmalade","Cloud","Blueberry","Custom color..."},true);
  FaceMenu();
  Choices("Size",new[]{"Tiny","Small","Medium","Large"},false);
  menu.Items.Add("Do a roll",null,(s,e)=>{if(paused)Toggle();StartRoll(clock.ElapsedMilliseconds);});
  menu.Items.Add("Try dizzy",null,(s,e)=>{if(paused)Toggle();StartDizzy(clock.ElapsedMilliseconds);});
  menu.Items.Add("Try loading",null,(s,e)=>{if(paused)Toggle();busyUntil=clock.ElapsedMilliseconds+3500;});
  menu.Items.Add(new ToolStripSeparator());menu.Items.Add("Quit Pounce",null,(s,e)=>Close());
  tray.Text=surface==null?"Pounce - compatibility mode":"Pounce - 3D";tray.ContextMenuStrip=menu;tray.DoubleClick+=(s,e)=>Toggle();tray.Visible=true;
  timer.Tick+=(s,e)=>AnimateCat();timer.Interval=8;Shown+=(s,e)=>{timeBeginPeriod(1);clock.Restart();AnimateCat();timer.Start();};
  FormClosed+=(s,e)=>{timeEndPeriod(1);timer.Dispose();tray.Visible=false;tray.Icon.Dispose();tray.Dispose();menu.Dispose();if(surface!=null)surface.Dispose();};
 }
 void Choices(string name,string[] labels,bool fur){
  var group=new ToolStripMenuItem(name);menu.Items.Add(group);
  for(int i=0;i<labels.Length;i++){
   int index=i;var item=new ToolStripMenuItem(labels[i]);item.Checked=i==(fur?coat:scale);
   if(fur&&index==Custom&&coat==Custom)item.Text+="  #"+colors[Custom].ToString("X6");
   item.Click+=(s,e)=>{
    if(fur){
     if(index==Custom){
      using(var picker=new ColorDialog()){
       picker.FullOpen=true;picker.AnyColor=true;
       picker.Color=Color.FromArgb(colors[coat]|unchecked((int)0xff000000));
       picker.CustomColors=Array.ConvertAll(colors,rgb=>ColorTranslator.ToWin32(Color.FromArgb(rgb)));
       if(picker.ShowDialog()!=DialogResult.OK)return;
       colors[Custom]=picker.Color.ToArgb()&0xffffff;
       item.Text="Custom color...  #"+colors[Custom].ToString("X6");
      }
     }
     coat=index;RefreshIcon();
     try{SaveCoat(coatPath,coat);}
     catch(Exception err){
      if(!(err is System.IO.IOException || err is UnauthorizedAccessException))throw;
      tray.ShowBalloonTip(3000,"Pounce","Color applied but could not be saved.",ToolTipIcon.Warning);
     }
    }else scale=index;
    foreach(ToolStripMenuItem a in group.DropDownItems)a.Checked=a==item;
    pose="";
   };group.DropDownItems.Add(item);
  }
 }
 void Toggle(){paused=!paused;pause.Text=paused?"Resume":"Pause";
  if(paused){timer.Stop();Hide();}else{moved=clock.ElapsedMilliseconds;pose="";Show();timer.Start();}}
 protected override void WndProc(ref Message m){
  if(m.Msg==0x312 && m.WParam.ToInt32()==1){Toggle();return;}
  if(m.Msg==0xff && !paused){
   // Capture short clicks that begin and end between animation frames.
   int header=8+2*IntPtr.Size;uint len=64;IntPtr buf=Marshal.AllocHGlobal(64);
   try{uint n=GetRawInputData(m.LParam,0x10000003,buf,ref len,header);
    if(n<=64 && n>=header+6 && Marshal.ReadInt32(buf)==0){
     int buttons=Marshal.ReadInt16(buf,header+4);long now=clock.ElapsedMilliseconds;
     if((buttons&5)!=0)Strike(now,Cursor.Position);
     if((buttons&0xc00)!=0 && now-pressed>=350)StartRoll(now);
    }
   }finally{Marshal.FreeHGlobal(buf);}
  }
  base.WndProc(ref m);
 }
  readonly Chase chase=new Chase();
 [StructLayout(LayoutKind.Sequential)] struct CursorInfo {public int size,flags;public IntPtr cursor;public Point position;}
 [DllImport("user32.dll")] static extern bool GetCursorInfo(ref CursorInfo info);
 static bool IsBusy(IntPtr cursor){return cursor==Cursors.WaitCursor.Handle||cursor==Cursors.AppStarting.Handle;}
 long busyUntil,nextCursorCheck;
 float grip,loading;
 double gripYaw,gripPace,gripStride;
 Point gripPoint;
 int liftSide=1;
   long rollStart;
  const int RollMs=640;
  double actionYaw;
 PointF contact;
  void StartRoll(long time){
    if(time<dizzy)return;
    if(time>=roll)rollStart=time;
    // Extend the same phase clock. Allow a quiet interval before the final untuck.
    roll=RollEnd(rollStart,time);
    moved=time;pressed=time-351;
  }
  static long RollEnd(long start,long wheel){return start+((wheel-start+300+RollMs-1)/RollMs)*RollMs;}
 void Strike(long time,Point target){
  pressed=moved=time;origin=target;drag=false;roll=0;
   double dx=target.X-x,dy=target.Y-y;
   if(Math.Abs(dx)>3)liftSide=dx<0?-1:1;
   contact=Contact(Math.Atan2(dy,dx),Math.Sqrt(dx*dx+dy*dy)/(sizes[scale]*.0097));
 }
   const int DizzyMs=3520,RecoveryMs=680;
 void StartDizzy(long t){
  if(t<dizzy)return;
   actionYaw=chase.body;dizzy=t+DizzyMs+RecoveryMs;turns=0;roll=0;moved=t;
 }
 void AnimateCat(){
  long t=clock.ElapsedMilliseconds;Point p=Cursor.Position;
  if(test){
   if(t>=2300){Environment.ExitCode=frames/2;Close();return;}
   p.Offset((int)(70*Math.Sin(t*.009)),0);
  }
   int dx=p.X-prev.X,dy=p.Y-prev.Y;
  bool held=(MouseButtons&(MouseButtons.Left|MouseButtons.Right))!=0;
  if(held&&!down&&t-pressed>35)Strike(t,p);
   if(held && Math.Abs(p.X-origin.X)+Math.Abs(p.Y-origin.Y)>6)drag=true;
   if(held&&drag){gripPoint=p;roll=0;}
   if(t>=nextCursorCheck){
    var info=new CursorInfo{size=Marshal.SizeOf(typeof(CursorInfo))};
    if(GetCursorInfo(ref info)&&(info.flags&1)!=0&&IsBusy(info.cursor))busyUntil=Math.Max(busyUntil,t+150);
    nextCursorCheck=t+50;
   }
  if(p!=prev||held||down)moved=t;
   if(!held&&t>=roll&&(dizzy==0||t>dizzy+450)&&Math.Abs(dx)>12 && dir!=Math.Sign(dx)){
   if(t-turn>260)turns=0;dir=Math.Sign(dx);turn=t;if(++turns>=6)StartDizzy(t);
  }
  double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.08,Math.Max(.001,now-previousTime));previousTime=now;
  prev=p;down=held;int size=sizes[scale];
  Rectangle area=Screen.FromPoint(p).Bounds;
  fall=t<dizzy?1+(RecoveryMs-(dizzy-t))/(double)DizzyMs:0;
  if(t<dizzy)chase.Brake(ref x,ref y,dt);
  else chase.Step(ref x,ref y,p,area,size,dt);
   string state=t<dizzy?"dizzy":held&&drag?"drag":!drag&&t-pressed<350?"swat":t<roll?"roll":t<busyUntil?"busy":chase.speed>9?"walk":t-moved>6500?"nap":"sit";
   if(state=="busy")moved=t;
   grip=Math.Max(0,Math.Min(1,grip+(float)(dt*(state=="drag"?10:-6))));
   loading=Math.Max(0,Math.Min(1,loading+(float)(dt*(state=="busy"?6:-8))));
   float stretch=Ease(0,1,grip),wait=Ease(0,1,loading)*(1-stretch);
   if(state=="swat"){stretch=0;grip=0;}
  bool idle=state=="sit"||state=="nap";
   Spring(dt);pace=chase.pace;stride=chase.stride;
   if(stretch>0){
    if(pose!="drag"&&state=="drag"){gripYaw=chase.body;gripStride=stride;gripPace=pace;}
    double delta=Math.Atan2(Math.Sin(chase.body-gripYaw),Math.Cos(chase.body-gripYaw));
    gripYaw+=Math.Max(-6*dt,Math.Min(6*dt,delta*(1-Math.Exp(-dt*15))));
    double travel=Math.Sqrt((double)dx*dx+(double)dy*dy);
    gripPace+=(Math.Min(1,travel/(size*.85*dt))-gripPace)*(1-Math.Exp(-dt*18));
    gripStride+=Math.Min(23*dt,travel*2*Math.PI/(size*.62));
    pace+=(gripPace-pace)*stretch;
    stride+=stretch*Math.Atan2(Math.Sin(gripStride-stride),Math.Cos(gripStride-stride));
   }
  sleep+=((state=="nap"?1:0)-sleep)*(1-Math.Exp(-dt*(state=="nap"?4:17)));
  double age=t-pressed;
  float hit=state=="swat"?Hit(age):0;
  if(state=="swat")reach=liftSide*Ease(0,80,age)*(1-Ease(194,320,age));
   else reach*=Math.Exp(-dt*48);
  bool settled=idle&&pace<.01&&Math.Abs(reach)<.01&&fall<.01&&(sleep<.01||sleep>.99)&&chase.speed<1;
  timer.Interval=settled?16:10;
  if(state==pose&&settled&&t-last<45)return;
  pose=state;last=t;
    double yaw=fall>0&&fall<.78?actionYaw:chase.body;
    yaw+=stretch*Math.Atan2(Math.Sin(gripYaw-yaw),Math.Cos(gripYaw-yaw));
    Point pos=Placement(x,y,size,origin,contact,hit),zero=Point.Empty;
   if(stretch>0){
     var anchor=GripAnchor(yaw);
    pos=Placement(x,y,size,gripPoint,new PointF(anchor.X,anchor.Y),stretch);
   }
   double progress=state=="roll"?(t-rollStart)/(double)RollMs:0;
   double remaining=state=="roll"?(roll-t)/(double)RollMs:1;
   using(var image=Pose(size,coat,now,yaw,pace*(1-hit),stride,sleep,reach,fall,progress,chase.head,chase.tail,contact,hit,remaining,stretch,wait)){
   Size dim=image.Size;
   IntPtr dc=CreateCompatibleDC(IntPtr.Zero),bmp=image.GetHbitmap(Color.FromArgb(0)),old=SelectObject(dc,bmp);
   uint blend=0x01ff0000;
   try{if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref dim,dc,ref zero,0,ref blend,2))Close();else if(test&&t>=300)frames++;}
   finally{SelectObject(dc,old);DeleteObject(bmp);DeleteDC(dc);}
  }
 }
 static void Preview(){
  string[] states={"sit","walk","swat","drag","roll","dizzy","nap"};
  using(var sheet=new Bitmap(7*124,4*124))using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(106,125,146));
   for(int j=0;j<4;j++)for(int i=0;i<7;i++)using(var b=Draw(124,j,states[i],.22,1))g.DrawImageUnscaled(b,i*124,j*124);
   sheet.Save("JellyPreview.png",System.Drawing.Imaging.ImageFormat.Png);
  }
 }
}
