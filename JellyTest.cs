using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
partial class Pounce {
 public static void VerifySurface(){
  Strict=true;
  Preview();Actions();Check();
  int selected=LoadCoat(coatPath);LoadFace(facePath);
  using(var preview=new Bitmap(2400,1440))using(var g=Graphics.FromImage(preview)){
   g.Clear(Color.FromArgb(235,236,240));
   var sw=Stopwatch.StartNew();
   for(int i=0;i<120;i++){
    double t=i/30.0,angle=i*Math.PI/60+Math.PI/2;
    g.ResetTransform();g.TranslateTransform((i%10)*240,(i/10)*120);
    using(var a=Render(120,selected,t,angle,1,angle*10,0,0,0,0,angle+.12,angle-.2))g.DrawImageUnscaled(a,0,0);
    double step=t%2;
    float lift=Ease(.1,.2,step)*(1-Ease(.3,.45,step));
    using(var b=Render(120,selected,t,1.3,0,0,0,lift,0,step>.8&&step<1.44?(step-.8)/.64:0,1.3,1.3))g.DrawImageUnscaled(b,120,0);
   }
   Console.WriteLine("120px average render and composite: {0:F2} ms",sw.Elapsed.TotalMilliseconds/240);
   preview.Save("JellyFrames.png",ImageFormat.Png);
  }
  for(int k=0;k<8;k++){
   int old=faceColors[k];int count=0;
   using(var a=Render(136,selected,1,1.57,0,0,0,0,0,0,1.57,1.57)){
    faceColors[k]=(Feature(k,selected).ToArgb()^0xffffff)&0xffffff;
    using(var b=Render(136,selected,1,1.57,0,0,0,0,0,0,1.57,1.57)){
     for(int y=0;y<136;y++)for(int x=0;x<136;x++)if(a.GetPixel(x,y)!=b.GetPixel(x,y))count++;
    }
   }
   faceColors[k]=old;if(count==0)throw new Exception("Missing face color: "+k);
  }
  Console.WriteLine("All eight custom face channels rendered.");
  surface.Dispose();
 }
}
class JellyRunner {static void Main(){try{Pounce.VerifySurface();}catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}}}
