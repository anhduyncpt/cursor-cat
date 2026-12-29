using System;
using System.Drawing;

sealed class Chase {
 public double body=2.35,head=2.35,tail=2.35,speed,pace,stride;
 double vx,vy;
 public void Brake(ref double x,ref double y,double dt){
  double damp=Math.Exp(-dt*28);
  x+=Bound(vx,420)*(1-damp)/28;y+=Bound(vy,420)*(1-damp)/28;
  vx*=damp;vy*=damp;speed*=damp;pace*=damp;
 }
 static double Delta(double a){return Math.Atan2(Math.Sin(a),Math.Cos(a));}
 static double Bound(double x,double limit){return Math.Max(-limit,Math.Min(limit,x));}
 public void Step(ref double x,ref double y,Point p,Rectangle area,int size,double dt){
  // Integrate in small steps so a late frame doesn't change the turn radius.
  int n=(int)Math.Ceiling(dt*120);double h=dt/n,r=size*.5;
  for(int i=0;i<n;i++){
   double dx=p.X-x,dy=p.Y-y,d=Math.Sqrt(dx*dx+dy*dy);
   double aim=d>3?Math.Atan2(dy,dx):head;
   double gap=d-size*.61;
   double goal=Bound(gap*12,Math.Max(2100,d*3.8));
   // Keep some lateral momentum when the pointer doubles back.
   double bend=Bound(Delta(aim-body),1)*Math.Min(1,Math.Max(0,gap/size));
   double steer=aim-.47*bend;
   double k=1-Math.Exp(-h*22);
   vx+=(goal*Math.Cos(steer)-vx)*k;vy+=(goal*Math.Sin(steer)-vy)*k;
   double ox=x,oy=y;
   x=Math.Max(area.Left+r,Math.Min(area.Right-r,x+vx*h));
   y=Math.Max(area.Top+r,Math.Min(area.Bottom-r,y+vy*h));
   if(x==ox)vx=0;if(y==oy)vy=0;
   speed=Math.Sqrt((x-ox)*(x-ox)+(y-oy)*(y-oy))/h;
   double turn=Delta(aim-head);
   head+=Bound(turn*(1-Math.Exp(-h*18)),h*13);
   body+=Delta(head-body)*(1-Math.Exp(-h*12));
   tail+=Delta(body-tail)*(1-Math.Exp(-h*8));
   pace+=(Math.Min(1,speed/100)-pace)*(1-Math.Exp(-h*16));
   stride+=h*Math.Min(25,2*Math.PI*speed/(size*.68));
  }
 }
}
