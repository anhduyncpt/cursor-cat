using System;
using System.Drawing;
using System.Drawing.Imaging;
partial class Pounce {
 public static void Actions(){
  Point target=new Point(80,80);
  foreach(int size in new[]{56,80,104,136})for(int i=0;i<16;i++){
   double angle=i*Math.PI/8;int side=Math.Cos(angle)<.08?-1:1;
   PointF spot=Contact(angle);
   Point pos=Placement(200,180,size,target,spot,Hit(155));
   using(var b=Pose(size,0,.5,angle,0,0,0,side,0,0,angle,angle,spot,Hit(155))){
    var pixel=b.GetPixel(target.X-pos.X,target.Y-pos.Y);
    if(pixel.A<240||pixel.R>125)throw new Exception("Miss: "+size+" "+i);
   }
  }
  Console.WriteLine("64 strike positions passed");
  foreach(int size in new[]{56,80,104,136})for(int dx=-3;dx<=3;dx++){
   double dy=size*.61,angle=Math.Atan2(dy,dx);
   for(int ms=0;ms<350;ms++){
    Point loc=Placement(target.X-dx,target.Y-dy,size,target,Contact(angle),Hit(ms));
    if(Math.Abs(loc.X+size/2-target.X+dx)>1)throw new Exception("Lateral drift");
   }
  }
  using(var s=new Bitmap(1200,360))using(var g=Graphics.FromImage(s)){
   g.Clear(Color.FromArgb(236,237,239));
   for(int i=0;i<30;i++){
    g.ResetTransform();g.TranslateTransform(i%10*120,i/10*120);
    double ms=i*20;float hit=Hit(ms);Point click=new Point(60,99);
    PointF end=Contact(Math.PI/2);Point pos=Placement(60,50,80,click,end,hit);
    g.FillEllipse(Brushes.Black,57,96,6,6);
    using(var b=Pose(80,0,i*.02,Math.PI/2,0,0,0,Ease(0,80,ms)*(1-Ease(194,320,ms)),0,0,Math.PI/2,Math.PI/2,end,hit))g.DrawImageUnscaled(b,pos);
   }
   s.Save("Downward.png",ImageFormat.Png);
  }
  using(var sheet=new Bitmap(2160,960))using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.SlateGray);
   for(int i=0;i<48;i++){
    g.ResetTransform();g.TranslateTransform(i%6*360,i/6*120);
    double age=(i%24)*25;float hit=Hit(age);
    Point click=new Point(23,68);PointF end=Contact(Math.PI);
    var loc=Placement(78,60,80,click,end,hit);
    g.FillEllipse(Brushes.White,18,63,10,10);g.FillEllipse(Brushes.Black,20,65,6,6);
    using(var b=Pose(80,0,i*.025,Math.PI,0,0,0,-Ease(0,80,age)*(1-Ease(194,320,age)),0,0,Math.PI,Math.PI,end,hit))g.DrawImageUnscaled(b,loc);
    foreach(int sign in new[]{-1,1}){
     double yaw=sign<0?Math.PI:0;
     using(var b=Render(110,0,i*.025,yaw,0,0,0,0,0,sign*Math.Min(1,i/32.0),yaw,yaw))g.DrawImageUnscaled(b,sign<0?125:245,5);
    }
   }
   sheet.Save("ActionFrames.png",ImageFormat.Png);
  }
 }
}
class ActionRunner {static void Main(){Pounce.Actions();}}
