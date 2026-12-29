using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Pounce {
 static Bitmap Draw(int size,int coat,string state,double t,int side){
  double yaw=side>0?2.85:.29;
  return Render(size,coat,t,yaw,state=="walk"||state=="drag"?1:0,t*19,state=="nap"?1:0,state=="swat"||state=="drag"?-side:0,state=="dizzy"?.52:0,state=="roll"?-side*t:0,yaw,yaw);
 }
 static float Sin(double a){return (float)Math.Sin(a);}
 static float Ease(double a,double b,double t){
  double f=Math.Max(0,Math.Min(1,(t-a)/(b-a)));return (float)(f*f*(3-2*f));
 }
 static void Stars(Graphics g,double t,float strength){
  using(var edge=new Pen(Color.White,1.8f)){
   edge.LineJoin=LineJoin.Round;
   for(int i=0;i<3;i++){
    double angle=t*15+i*Math.PI*2/3;
    float radius=(5.3f+Sin(angle))*strength;
    float x=-10+22*Sin(angle),y=-22+6*Sin(angle+Math.PI/2)+2*Sin(t*31);
    PointF[] points=new PointF[10];
    for(int j=0;j<10;j++){
     double a=j*Math.PI/5+angle*.65;float r=radius*(j%2==0?1:.46f);
     points[j]=new PointF(x+r*Sin(a),y+r*Sin(a+Math.PI/2));
    }
    g.DrawPolygon(edge,points);g.FillPolygon(Brushes.Gold,points);
   }
  }
 }
 static Color Tint(Color c,int n){return Color.FromArgb(Math.Max(0,Math.Min(255,c.R+n)),Math.Max(0,Math.Min(255,c.G+n)),Math.Max(0,Math.Min(255,c.B+n)));}
 static Bitmap Render(int size,int coat,double t,double yaw,double gait,double phase,double sleep,double reach,double fall,double roll,double gaze,double trail){
  return Pose(size,coat,t,yaw,gait,phase,sleep,reach,fall,roll,gaze,trail,PointF.Empty,0);
 }
 static float Hit(double ms){return Ease(66,128,ms)*(1-Ease(194,310,ms));}
  static PointF Contact(double angle,double distance=42){
   // Let the paw cross the centerline. Only lean when the click is out of reach.
   float radius=(float)Math.Min(42,distance);
   return new PointF(radius*(float)Math.Cos(angle),radius*Sin(angle));
 }
 static Point Placement(double x,double y,int size,Point target,PointF contact,float hit){
  // Move the shoulder with the strike, not the pointer. Match the renderer's scale.
  double scale=size*.0097;
  return new Point((int)Math.Round(x+hit*(target.X-contact.X*scale-x))-size/2,
                   (int)Math.Round(y+hit*(target.Y-contact.Y*scale-y))-size/2);
 }
 static Bitmap FlatPose(int size,int coat,double t,double yaw,double gait,double phase,double sleep,double reach,double fall,double roll,double gaze,double trail,PointF contact,float hit,double remaining){
  var image=new Bitmap(size,size,PixelFormat.Format32bppPArgb);
  float stagger=Ease(0,.12,fall)*(1-Ease(.8,1,fall));
  float flop=Ease(.58,.666,fall)*(1-Ease(.84,.945,fall));
  float impact=Ease(.639,.666,fall)*(1-Ease(.666,.714,fall));
   var orbit=DizzyOrbit(fall);
   float wobble=-Ease(.34,.58,fall)*(1-flop);
   float shakeOff=ShakeOff(fall)*Sin(6*Math.PI*(fall-1)*DizzyMs/RecoveryMs);
  float hop=Sin(Math.PI*Ease(.76,.96,fall));
  float run=(float)gait*(1-stagger),nap=(float)sleep,paw=(float)Math.Abs(reach);
  int spin=Math.Cos(yaw)<0?-1:1;
  float heldTuck=Tuck(roll,remaining);roll%=1;
  float curl=heldTuck,breath=Sin(t*2.9),lift=run*(1-Sin(phase*2)) * 1.35f;
  float u=(float)Math.Cos(yaw),v=Sin(yaw),look=(float)Math.Cos(gaze),depth=Sin(gaze);
  u*=1-stagger;v+=(1-v)*stagger;look*=1-stagger;depth+=(1-depth)*stagger;
  float hx=(u*.62f+look*.38f)*(8+10*run+5*nap+2*paw-8*curl);
  float hy=-10+9*run+30*nap-lift*.67f+breath*.9f+6*curl+depth*(3+9*run)*(1-nap);
  float bx=-u*(3+run*3),by=14-4*run+7*nap-lift-11*curl-v*run*4;
  hx+=9*orbit.X-6*flop+4*shakeOff;hy+=6*orbit.Y-9*flop;
  float w=23+run*(6*u*u-3)+5*nap+breath*.48f,h=22-4*run+2*run*v*v-7*nap+2*curl+breath*.8f;
  Color fur=Color.FromArgb(unchecked((int)0xff000000)|colors[coat]);
  using(var g=Graphics.FromImage(image))
  using(var white=new Pen(Color.FromArgb(255,251,243),3.8f))
  using(var body=new LinearGradientBrush(new PointF(-9,by-h),new PointF(8,by+h+2),Tint(fur,28),Tint(fur,1)))
  using(var face=new LinearGradientBrush(new PointF(0,-27),new PointF(0,22),Tint(fur,38),Tint(fur,3)))
  using(var nose=new SolidBrush(Feature(Nose,coat)))
  using(var pupil=new SolidBrush(Feature(Pupils,coat)))
  using(var shine=new SolidBrush(Feature(Highlights,coat)))
  using(var head=new GraphicsPath()){
   g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
   g.TranslateTransform(size*.5f,size*.5f);g.ScaleTransform(size/100f,size/100f);
   g.TranslateTransform(4*wobble,15*flop-3*curl-9*hop+4*impact);
   g.ScaleTransform(1+.06f*impact,1-.2f*impact);
   g.RotateTransform((float)(spin*360*roll)-flop*(83+3*Sin(28*fall))+13*wobble);
   float shrink=.97f-.22f*curl-.16f*flop-.05f*stagger;g.ScaleTransform(shrink,shrink);
   float twitch=(float)Math.Pow(Math.Max(0,Sin(t*2.2)),22);
    double angle=Math.Atan2(look,depth);
    angle-=.19*Math.Sin(2*angle);
    float forward=(float)Math.Cos(angle),profile=Sin(angle);
    head.AddBezier(-22,0,-22,-13,-13,-20,0,-20);
    head.AddBezier(0,-20,13,-20,22,-13,22,0);
   // Small overlapping locks break up the cheek silhouette at cursor scale.
   head.AddBezier(22,0,26,3,25,6,22,7);
   head.AddBezier(22,7,26,12,21,14,18,14);
   head.AddBezier(18,14,16,22,-16,22,-18,14);
   head.AddBezier(-18,14,-21,14,-26,12,-22,7);
   head.AddBezier(-22,7,-25,6,-26,3,-22,0);head.CloseFigure();white.LineJoin=LineJoin.Round;
    // Project each joint from the hip frame. Only the distal joints trail a turn.
    double lag=Math.Atan2(Math.Sin(trail-yaw),Math.Cos(trail-yaw));
    lag=Math.Max(-.68,Math.Min(.68,lag));
    double middle=yaw+.36*lag,end=yaw+.78*lag;
    float swish=Sin(2.5*t+.12*run*Sin(phase));
    float rear=Ease(0,.95,-v),facingAway=rear*(1-curl)*(1-flop);
    float rootX=bx-12*u,rootY=by+5-2*v;
    float lateral=-(float)Math.Cos(middle);
    float c1x=bx-25*u+3*v*swish,c1y=34-27*run-3*v;
    float c2x=39*lateral+Sin(middle)*(8-3*swish);
    float c2y=39-44*run-6*Sin(middle);
    float tip=-36*(float)Math.Cos(end)-Sin(end)*(6+6*swish);
    float tipY=20+4*swish-47*run-6*Sin(end);
    // Foreshorten an upright tail in depth, without pinning it to either side.
    float vertical=Sin(end);
    float low=vertical*vertical;
    float restingHeight=vertical<0?40-3*run:10-19*run;
    tipY+=(restingHeight-tipY)*low;
    c2y+=((vertical<0?39-5*run:12)-c2y)*low;
    c1y+=(30-c1y)*low;
    float tuck=Math.Max(curl,flop);
    c1x+=(18-c1x)*flop;c1y+=(26-c1y)*tuck;
    c2x+=(28-c2x)*flop;c2y+=(8-c2y)*tuck;
    tip+=(11+8*Sin(fall*33)-tip)*flop;
    tipY+=(-15-tipY)*tuck;
    float thickness=13-2*rear;
    // Outline the whole silhouette first so joints never show white seams.
   for(int pass=0;pass<2;pass++){
    bool outline=pass==0;
      using(var tailPath=new GraphicsPath()){
       tailPath.AddBezier(rootX,rootY,c1x,c1y,c2x,c2y,tip,tipY);
        using(var tail=new Pen(outline?white.Color:Tint(fur,10),thickness+(outline?4:0))){
      tail.StartCap=tail.EndCap=LineCap.Round;
      tail.LineJoin=LineJoin.Round;
       g.DrawPath(tail,tailPath);
    }
    for(int i=0;i<4;i++){
     bool front=i%2==0,near=i>=2;
     double a=phase+(near?Math.PI:0)+(front?0:Math.PI*.72);
      float root=bx+(front?12:-10)*u+(near?1:-1)*(3+5*v*v);
      float swing=run*10*Sin(a),fx=root+(3+swing)*u;
       float fy=32-run*9*Math.Max(0,Sin(a+Math.PI/2))-2*nap-19*curl+v*run*((front?3:-5)+swing*.4f);
       fx+=((near?23:13)+5*Sin(fall*39+i*2)-fx)*flop;
       fy+=((front?2:29)+4*Sin(fall*42+i)-fy)*flop;
       bool lifting=front&&near==(reach>0)&&paw>.001f;
       float side=reach>0?1:-1;
       if(lifting){
        root+=(side*15-root)*paw;
        float down=Ease(15,40,contact.Y);
        fx+=(side*(35+4*Math.Abs(u)-24*down)-fx)*paw+side*4*Sin(paw*Math.PI);
        fy+=(-8+4*Math.Abs(u)+25*down-fy)*paw;
        fx+=(contact.X-fx)*hit;
        fy+=(contact.Y-fy)*hit;
       }
      using(var leg=new Pen(outline?white.Color:Tint(fur,near?10:-4),outline?16:12)){
       leg.StartCap=leg.EndCap=LineCap.Round;
       leg.LineJoin=LineJoin.Round;
        float elbow=lifting?paw*side:0;
        g.DrawBezier(leg,root,by+1,root+elbow*14,by+10-6*Math.Abs(elbow),fx-3*u,fy+7*Math.Abs(elbow),fx,fy);
     }
    }
     if(outline)g.DrawEllipse(white,bx-w,by-h,w*2,h*2);else g.FillEllipse(body,bx-w,by-h,w*2,h*2);
     // Reveal only the overlapping part of the same curve as the rump turns toward us.
     if(!outline&&facingAway>.001f){
      var savedRump=g.Save();
      using(var rump=new GraphicsPath())
      using(var shadow=new Pen(Color.FromArgb((int)(64*facingAway),20,13,26),thickness+.5f))
       using(var strand=new LinearGradientBrush(new PointF(bx,by),new PointF(Math.Abs(lateral)<.001f?bx:bx+26*lateral,by+9),
       Color.FromArgb((int)(255*facingAway),Tint(fur,26)),Color.FromArgb((int)(255*facingAway),Tint(fur,10)))){
       strand.WrapMode=WrapMode.TileFlipXY;
        using(var baseFur=new Pen(strand,thickness)){
       rump.AddEllipse(bx-w,by-h,w*2,h*2);g.SetClip(rump,CombineMode.Intersect);
       shadow.StartCap=shadow.EndCap=baseFur.StartCap=baseFur.EndCap=LineCap.Round;
       shadow.LineJoin=baseFur.LineJoin=LineJoin.Round;
       g.TranslateTransform(0,1.5f);g.DrawPath(shadow,tailPath);
       g.TranslateTransform(0,-1.5f);g.DrawPath(baseFur,tailPath);
       }
      }
      g.Restore(savedRump);
     }
     }
       var saved=g.Save();g.TranslateTransform(hx,hy);g.RotateTransform(look*(5-run*5+10*nap-8*paw)+2*breath+8*Sin(gaze-yaw)*(1-stagger)+17*orbit.X+18*flop);
      g.ScaleTransform(1+.07f*depth,1-.21f*nap+.06f*depth);
      // Draw the farther ear first. The rounded skull covers both ear roots.
      for(int j=0;j<2;j++){
       int sign=(profile<0?-1:1)*(j==0?1:-1);
       float away=sign*profile,far=Math.Max(0,away);
       float center=sign*(13-9*profile*profile)-profile*3;
       float width=8-3*far*far;
       float lean=sign*(5-4*profile*profile)-profile*2+(sign>0?twitch*2:0);
       float top=-28+3*far*far+Math.Min(0,away)*2+Math.Abs(profile)*Sin(t*4+sign)*.6f;
       using(var shell=new GraphicsPath()){
        shell.AddBezier(center-width,-10,center-width-1,-17,center+lean-3,top,center+lean,top);
        shell.AddBezier(center+lean,top,center+lean+3,top,center+width+1,-17,center+width,-10);
        shell.CloseFigure();
        if(outline){g.DrawPath(white,shell);continue;}
        using(var shade=new LinearGradientBrush(new PointF(0,top),new PointF(0,-9),Tint(fur,(int)(47-18*far)),Tint(fur,13)))g.FillPath(shade,shell);
        float aperture=Ease(-.08,.83,forward-away*.57);
        if(aperture<.015f)continue;
        var slot=g.Save();g.SetClip(shell,CombineMode.Intersect);
        float earTip=center+lean*.85f+profile*1.4f;
        using(var inner=new GraphicsPath()){
         inner.AddBezier(center+profile*2-5*aperture,-12,earTip-3*aperture,top+1,earTip+3*aperture,top+1,center+profile*2+5*aperture,-12);
          using(var ear=new SolidBrush(Feature(sign<0?LeftEar:RightEar,coat)))g.FillPath(ear,inner);
        }
        g.Restore(slot);
       }
      }
     if(outline)g.DrawPath(white,head);
    else{
      g.FillPath(face,head);
      g.SetClip(head,CombineMode.Intersect);
      float blink=(float)Math.Min(1,Math.Abs(t%3.85-3.62)*13);
      float open=(1-nap)*(1-impact)*Math.Max(Math.Max(stagger,run),blink);
       g.TranslateTransform(0,depth*2.5f);
       foreach(float eyeSide in new[]{-1f,1f})using(var iris=new SolidBrush(Feature(eyeSide<0?LeftEye:RightEye,coat))){
         double longitude=angle+eyeSide*.49;
         float normal=(float)Math.Cos(longitude);
         if(normal<=.005f)continue;
         float ex=19*Sin(longitude);
         float eye=5.6f;
         var eyeTransform=g.Save();
         g.TranslateTransform(ex,0);
         g.ScaleTransform(Math.Min(1,normal*1.65f),1);
         g.TranslateTransform(-ex,0);
         using(var blush=new SolidBrush(Color.FromArgb(87,Feature(Cheeks,coat))))
        g.FillEllipse(blush,ex+eyeSide*2-3,8,6,2.5f);
       if(open<.18f){using(var lid=new Pen(iris,1.5f))g.DrawArc(lid,ex-4,1,8,4,0,180);}
      else{
        g.FillEllipse(iris,ex-eye,2-eye*open,eye*2,eye*2*open);
         float px=ex+1.1f*look+stagger*1.4f*Sin(fall*44),py=2+open*(depth*(1-stagger)+stagger*1.3f*Sin(fall*44+1.57));
       g.FillEllipse(pupil,px-eye*.71f,py-eye*.72f*open,eye*1.42f,eye*1.44f*open);
           g.FillEllipse(shine,px-2.7f,py-3.4f*open,2.55f,2.55f*open);
       }
       g.Restore(eyeTransform);
      }
        if(forward>0)g.FillEllipse(nose,21*profile-1.8f*forward,7,3.6f*forward,2.4f);
    }
     g.Restore(saved);
   }
    float sparkle=Ease(.28,.39,fall)*(1-Ease(.71,.85,fall));
    if(sparkle>.05f){g.ResetTransform();g.TranslateTransform(size*.5f,size*.5f);g.ScaleTransform(size/100f,size/100f);Stars(g,fall,sparkle);}
    if(nap>.55f){
    g.ResetTransform();g.ScaleTransform(size/100f,size/100f);
    using(var f=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel)){
      string mark="z Z";float y=11+4*Sin(t*3);
       g.DrawString(mark,f,Brushes.White,54,y+1);g.DrawString(mark,f,Brushes.Black,53,y);
    }
   }
  }return image;
 }
}
