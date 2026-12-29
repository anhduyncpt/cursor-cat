using System;
using System.Drawing;
using System.Drawing.Imaging;
partial class Pounce {
 public static void Tumbles(){
  Strict=true;int coat=LoadCoat(coatPath);LoadFace(facePath);
  using(var s=new Bitmap(1440,1440))using(var g=Graphics.FromImage(s))using(var poses=new Bitmap(1200,360))using(var pg=Graphics.FromImage(poses)){
   g.Clear(Color.FromArgb(234,235,238));pg.Clear(Color.FromArgb(234,235,238));
   for(int i=0;i<48;i++)for(int k=0;k<3;k++){
    double a=k==1?.28:2.86;
    double t=k==2?i*3.6/48:i*.64/24,roll=k==2?0:(k==0?-1:1)*(i%24)/24.0,fall=k==2?i/48.0:0;
    using(var img=Render(120,coat,t,a,0,0,0,0,fall,roll,a,a)){
     g.DrawImageUnscaled(img,(i%4)*360+k*120,(i/4)*120);
     if(k==2?i%5==0:i<24&&i%2==0&&i<20)pg.DrawImageUnscaled(img,(i/(k==2?5:2))*120,k*120);
    }
   }
   s.Save("Tumbles.png",ImageFormat.Png);poses.Save("TumblePoses.png",ImageFormat.Png);
  }
  surface.Dispose();
 }
}
class TumbleRunner {static void Main(){Pounce.Tumbles();}}
