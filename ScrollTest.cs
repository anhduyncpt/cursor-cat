using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Numerics;
partial class Pounce {
 public static void ScrollCheck(){
  Strict=true;int coat=LoadCoat(coatPath);LoadFace(facePath);
  foreach(int interval in new[]{16,60,120,180}){
   long end=0;
   for(int t=0;t<=3200;t++){
    if(t%interval==0)end=RollEnd(0,t);
    if(t>105&&Tuck(t/640.0,(end-t)/640.0)<.999)throw new Exception("Uncurled during scrolling");
   }
   if(end%640!=0||Tuck(end/640.0,0)!=0)throw new Exception("Landing failed");
  }
  for(int k=0;k<8;k++){
   double a=k*Math.PI/4;
   var q=Quaternion.CreateFromAxisAngle(Vector3.Normalize(-Heading(a-Math.PI/2)),(float)Math.PI/2);
   if(Vector3.Dot(Vector3.Transform(-Down,q),Heading(a))<.999f)throw new Exception("Wrong roll axis");
  }
  Console.WriteLine("4 scroll cadences and 8 directions passed");
  using(var s=new Bitmap(1600,1300))using(var g=Graphics.FromImage(s))using(var samples=new Bitmap(1200,400))using(var gs=Graphics.FromImage(samples)){
   g.Clear(Color.FromArgb(236,237,239));gs.Clear(Color.FromArgb(236,237,239));
   for(int i=0;i<52;i++)for(int k=0;k<4;k++){
    double a=new[]{2.95,Math.PI/2,-.78,1.57}[k];
    double roll=k==3?0:Math.Min(i/16.0,3),fall=k==3?i/51.0:0;
    using(var img=Pose(100,coat,k==3?fall*4.55:i*.04,a,0,0,0,0,fall,roll,a,a,PointF.Empty,0,3-roll)){
     g.DrawImageUnscaled(img,(i%4)*400+k*100,(i/4)*100);
     if(k==3&&i%4==0&&i<48)gs.DrawImageUnscaled(img,i/4*100,300);
     if(k<3&&i%2==0&&i<24)gs.DrawImageUnscaled(img,i/2*100,k*100);
    }
   }
   s.Save("ScrollFrames.png",ImageFormat.Png);samples.Save("ScrollCheck.png",ImageFormat.Png);
  }
  surface.Dispose();
 }
}
class ScrollRunner {static void Main(){Pounce.ScrollCheck();}}
