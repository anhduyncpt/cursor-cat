using System;
using System.Drawing;
using System.Drawing.Imaging;
partial class Pounce {
 public static void Check(){
  var c=new Chase();double x=242,y=120,max=0;
  Rectangle area=new Rectangle(0,0,400,290);
  using(var sheet=new Bitmap(4000,3480))using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(240,236,225));
   for(int i=-480;i<480;i++){
    double t=i/120.0,a=t*Math.PI/2;
    Point p=new Point(200+(int)(125*Math.Cos(a)),145+(int)(83*Math.Sin(a)));
    double old=c.head;c.Step(ref x,ref y,p,area,88,1.0/120);max=Math.Max(max,Math.Abs(c.head-old));
    if(i<0||i%4!=0)continue;
    int n=i/4;g.ResetTransform();g.TranslateTransform(400*(n%10),290*(n/10));
    g.FillEllipse(Brushes.White,p.X-8,p.Y-8,16,16);g.FillEllipse(Brushes.Black,p.X-5,p.Y-5,10,10);
    using(var b=Render(88,0,t,c.body,c.pace,c.stride,0,0,0,0,c.head,c.tail))g.DrawImage(b,(float)x-44,(float)y-44,88,88);
   }
   sheet.Save("ChaseFrames.png",ImageFormat.Png);
  }
  for(int i=0;i<240;i++){
   double old=c.head;c.Step(ref x,ref y,new Point(90,140),area,88,1.0/120);max=Math.Max(max,Math.Abs(c.head-old));
  }
  double gap=Math.Sqrt((90-x)*(90-x)+(140-y)*(140-y));
  Console.WriteLine("Max angle per step: {0:F3} rad, settled distance: {1:F2}px, speed: {2:F3}",max,gap,c.speed);
  if(max>.11||Math.Abs(gap-53.68)>1||c.speed>1)throw new Exception("Chase failed");
 }
}
class TestRunner {static void Main(){Pounce.Check();}}
