using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
partial class Pounce {
 public static void GripTest(){
  Strict=true;int coat=LoadCoat(coatPath);LoadFace(facePath);
  if(!IsBusy(Cursors.WaitCursor.Handle)||!IsBusy(Cursors.AppStarting.Handle)||IsBusy(Cursors.Arrow.Handle))throw new Exception("Cursor types");
  using(var sheet=new Bitmap(1280,320))using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(236,237,239));
   for(int k=0;k<2;k++)for(int i=0;i<8;i++){
    double a=i*Math.PI/4;
    var anchor=GripAnchor(a);
    using(var b=Pose(144,coat,i*.4,a,0,0,0,0,0,0,a,a,PointF.Empty,0,1,1-k,k)){
     int x=160*i+8,y=160*k+8;g.DrawImageUnscaled(b,x,y);
     if(k==0)g.FillEllipse(Brushes.Red,x+72+anchor.X*1.3968f-2,y+72+anchor.Y*1.3968f-2,4,4);
    }
   }
   sheet.Save("GripCheck.png",ImageFormat.Png);
  }
  foreach(int size in new[]{56,80,104,136})for(int i=0;i<32;i++){
   double a=i*Math.PI/16;var p=GripAnchor(a);Point target=new Point(224,117);
   Point pos=Placement(30,55,size,target,new PointF(p.X,p.Y),1);
   using(var b=Pose(size,coat,i*.1,a,1,i*.45,0,0,0,0,a,a,PointF.Empty,0,1,1,0)){
    if(b.GetPixel(target.X-pos.X,target.Y-pos.Y).A<160)throw new Exception("Miss "+size+" "+i);
   }
  }
  Console.WriteLine("128 grip targets and three cursor types passed");
  for(int i=0;i<32;i++){
   double yaw=i*Math.PI/16;
   foreach(int side in new[]{-1,1}){
    if(RearStep(yaw,0,side,0)!=RearStep(yaw,Math.PI,side,0))throw new Exception("Idle step");
    var travel=RearStep(yaw,0,side,1)-RearStep(yaw,Math.PI,side,1);
    if(Math.Abs(travel.Y+side*9.165)>0.01)throw new Exception("Step out of phase");
   }
  }
  Console.WriteLine("Alternating foot lift and stationary feet passed at 32 angles");
  using(var sheet=new Bitmap(2400,1200))using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(236,237,239));
   for(int i=0;i<100;i++){
    double t=i*.032,a=Math.PI*.5+2*Math.PI*i/100,phase=16*Math.PI*i/100;
    int x=i%10*240,y=i/10*120;
    using(var d=Pose(110,coat,t,a,1,phase,0,0,0,0,a,a-.1,PointF.Empty,0,1,1,0))g.DrawImageUnscaled(d,x+5,y+5);
    using(var b=Pose(110,coat,t,2.92,1,phase,0,0,0,0,2.92,2.92,PointF.Empty,0,1,1,0))g.DrawImageUnscaled(b,x+125,y+5);
   }
   sheet.Save("DragWalkFrames.png",ImageFormat.Png);
  }
  surface.Dispose();
 }
}
class GripRunner {static void Main(){try{Pounce.GripTest();}catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}}}
