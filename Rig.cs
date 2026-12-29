using System;
using System.Drawing;
using System.Numerics;

partial class Pounce {
 static Surface surface;
 static Exception graphicsError;
 static readonly Vector3 Down=new Vector3(0,.9165f,-.4f);
 static Vector3 Heading(double a){return new Vector3((float)Math.Cos(a),.4f*Sin(a),.9165f*Sin(a));}
 static void Put(float[] b,int i,Vector3 v,float w){int n=i*4;b[n]=v.X;b[n+1]=v.Y;b[n+2]=v.Z;b[n+3]=w;}
 static void Pigment(float[] b,int i,Color c){Put(b,i,new Vector3(c.R,c.G,c.B)/255f,0);}
 static float bounce,bounceRate;
 double lastSpeed;
 void Spring(double dt){
  double delta=chase.speed-lastSpeed;lastSpeed=chase.speed;
  bounceRate+=(float)Math.Max(-1.5,Math.Min(1.5,delta*.0018));
  int n=(int)Math.Ceiling(dt*120);float h=(float)(dt/n);
  for(int i=0;i<n;i++){
   bounceRate-=h*(220*bounce+16*bounceRate);bounce+=h*bounceRate;
   bounce=Math.Max(-.13f,Math.Min(.13f,bounce));
  }
 }
 static Vector3 GripAnchor(double yaw){
  // Reach farther along the screen plane without rotating the camera or the hips.
  Vector3 target=Heading(yaw)*36+Down*25;
  float away=Math.Max(0,-Sin(yaw));
  target.Y-=38*away*away;
  return target;
 }
 static Vector3 RearStep(double yaw,double phase,int side,float walk){
  float swing=side*Sin(phase),lift=Math.Max(0,side*Sin(phase+Math.PI/2));
  return Heading(yaw)*(-18+10*swing*walk)+Down*(31-10*lift*walk)+Heading(yaw-Math.PI/2)*(side*9);
 }
 static Bitmap Pose(int size,int coat,double t,double yaw,double gait,double phase,double sleep,double reach,double fall,double roll,double gaze,double trail,PointF contact,float hit,double remaining=-1,float grip=0,float busy=0){
  roll=Math.Abs(roll);if(remaining<0)remaining=1-roll;
  if(graphicsError==null){
   try{
    if(surface==null)surface=new Surface();
     return Jelly(size,coat,t,yaw,gait,phase,sleep,reach,fall,roll,gaze,trail,contact,hit,remaining,grip,busy);
   }catch(Exception ex){
    graphicsError=ex;if(surface!=null)surface.Dispose();surface=null;
    if(Strict)throw;
   }
  }
  return FlatPose(size,coat,t,yaw,gait,phase,sleep,reach,fall,roll,gaze,trail,contact,hit,remaining);
 }
 static bool Strict;
 static Vector2 DizzyOrbit(double fall){
  // One and a half circles around the neck, finishing on the left shoulder.
  double u=Math.Min(1,fall/.58),a=Math.PI*3*(.84*u+.16*u*u);
  float radius=Ease(0,.1,fall)*(.58f+.42f*(float)u)*(1-Ease(.58,.666,fall));
  return new Vector2((float)Math.Cos(a),Sin(a))*radius;
 }
  static float Tuck(double elapsed,double remaining){return Ease(0,.16,elapsed)*Ease(0,.18,remaining);}
  // Track the pose relative to the rump: movement of the window must not stretch the tail.
  static readonly Vector3[] plume=new Vector3[7],plumeVelocity=new Vector3[7];
  static double plumeTime=double.NegativeInfinity;
  static float plumeTurn;
  static Vector3 SoftTail(int index,Vector3 target,double dt,float freedom){
   if(dt<=0||dt>.12||freedom<.001f){
    plume[index]=target;plumeVelocity[index]=Vector3.Zero;return target;
   }
   float along=index/6f;
   float omega=52-34*along;
   int steps=(int)Math.Ceiling(dt*180);float h=(float)(dt/steps);
   for(int n=0;n<steps;n++){
    plumeVelocity[index]+=h*((target-plume[index])*(omega*omega)-plumeVelocity[index]*(1.52f*omega));
    plume[index]+=h*plumeVelocity[index];
   }
   Vector3 offset=plume[index]-target;
   float bound=along*10;
   if(offset.LengthSquared()>bound*bound&&bound>0)offset=Vector3.Normalize(offset)*bound;
   return target+offset*freedom;
  }
 static float ShakeOff(double fall){
  double u=(fall-1)*DizzyMs/RecoveryMs;
  return Ease(0,.13,u)*(1-Ease(.51,.95,u));
 }
  static Bitmap Jelly(int size,int coat,double t,double yaw,double gait,double phase,double sleep,double reach,double fall,double roll,double gaze,double trail,PointF contact,float hit,double remaining,float grip,float busy){
  float[] b=new float[256];
  float dizzy=Ease(0,.055,fall)*(1-Ease(.91,1,fall));

  float flop=Ease(.58,.666,fall)*(1-Ease(.84,.945,fall));
  float impact=Ease(.639,.666,fall)*(1-Ease(.666,.714,fall));
  Vector2 orbit=DizzyOrbit(fall);
  float recline=Ease(0,.21,fall)*(1-Ease(.55,.666,fall));
  float wobble=-Ease(.34,.58,fall)*(1-flop);
  float settle=ShakeOff(fall);
  double shakeTime=(fall-1)*DizzyMs/RecoveryMs;
  float shake=settle*Sin(2*Math.PI*3*shakeTime);
  float hop=Sin(Math.PI*Ease(.855,.962,fall));
  double time=roll%1;
  float curl=Tuck(roll,remaining);
  float launch=Ease(0,.1,roll)*(1-Ease(.1,.23,roll));
  float landing=Ease(0,.11,remaining)*(1-Ease(.11,.21,remaining));
  float run=(float)gait*(1-dizzy)*(1-curl)*(1-grip)*(1-busy),nap=(float)sleep,paw=(float)Math.Abs(reach);
  float stretchWave=Sin(t*2*Math.PI/2.8),waitWave=Sin(t*2*Math.PI/3.2);
  float awayGrip=Math.Max(0,-Sin(yaw)),walk=(float)gait;
  Put(b,29,new Vector3(busy,(float)(t%3.2),0),0);

  float breath=Sin(t*3.15),beat=Sin(phase*2),bob=run*(1+beat)*1.25f;
  float squash=1+(1-hit)*(.013f*breath+.043f*run*beat-.105f*impact-.06f*paw-bounce*(1-dizzy)*(1-curl)-.105f*launch-.13f*landing+.06f*hop);
  float tumble=(float)time;
  float angle=(-flop*(87+2*Sin(28*fall))+13*wobble-6*impact)*.0174533f;
  float scale=.97f-.018f*curl-.075f*flop;
  squash+=(1-squash)*grip;
  Put(b,0,new Vector3(size,scale,squash),angle);
  float lean=3*wobble-3*flop+Ease(.666,.75,fall)*flop;
  Put(b,28,new Vector3(lean,15*flop-7*hop+3*impact+2*landing+2*launch+6*curl+3*wobble*wobble,0),0);
  // Local forward and right axes rotate around the floor normal. The camera looks slightly down.
  double turn=Math.Atan2(Math.Sin(gaze-yaw),Math.Cos(gaze-yaw));


  yaw+=Ease(0,.26,fall)*(1-Ease(.84,.945,fall))*Math.Atan2(Math.Cos(yaw),Math.Sin(yaw));
  yaw+=busy*Math.Atan2(Math.Cos(yaw),Math.Sin(yaw))*.7;

  gaze=yaw+(1-dizzy)*(1-curl)*Math.Max(-.88,Math.Min(.88,turn));
  gaze+=.33*Math.Cos(gaze)*(1-dizzy)*(1-curl);
  gaze+=(yaw-gaze)*grip*.85;
  gaze+=busy*(.14+.13*waitWave);
  gaze+=.54*shake-.43*orbit.X;
  Vector3 f=Heading(yaw),s=Heading(yaw-Math.PI/2),look=Heading(gaze),right=Heading(gaze-Math.PI/2);
  float pitch=-.31f+.1f*nap+.12f*paw+.035f*Sin(t*2.5+.8)+.055f*run*Sin(phase*2-.6)+.23f*curl-.09f*flop;
  pitch+=grip*(.26f+.045f*stretchWave)-busy*.09f+.36f*orbit.Y-.12f*recline;
  Vector3 forward=look*(float)Math.Cos(pitch)+Down*Sin(pitch),vertical=Down*(float)Math.Cos(pitch)-look*Sin(pitch);
  float tilt=-.16f*Sin(gaze-yaw)+.09f*run*Sin(phase)+.24f*orbit.X+.24f*flop+.32f*settle*Sin(6*Math.PI*shakeTime-.65);
  Vector3 across=right*(float)Math.Cos(tilt)+vertical*Sin(tilt),below=vertical*(float)Math.Cos(tilt)-right*Sin(tilt);
  Vector3 hips=-f*(6+5*run+nap-5*curl)+Down*(16-6*run+5*nap-bob-11*curl);
  Vector3 chest=f*(5+5*run-3*curl)+Down*(8+2*run+13*nap-bob-7*curl)+s*(run*Sin(phase)*1.25f);
  Vector3 head=f*(5+5*run)+look*(5+7*run+4*nap+2*paw-5*curl)+Down*(-10+8*run+28*nap+6*curl-bob*.65f+.7f*breath);
  chest-=f*(5*recline);
  head+=new Vector3(8*orbit.X+3*shake,6*orbit.Y+2*settle,orbit.Y*3)-f*(7*recline)-paw*(look*5+Down*5);
  // Round the back and fold the feet into the belly for the somersault.
  hips=Vector3.Lerp(hips,-f*8+Down,curl);
  chest=Vector3.Lerp(chest,Down*4,curl);
  head=Vector3.Lerp(head,f*10-Down*4,curl);
  hips=Vector3.Lerp(hips,new Vector3(-2,16,-4),flop);
  chest=Vector3.Lerp(chest,new Vector3(-1,4,0),flop);
  head=Vector3.Lerp(head,new Vector3(-4+Sin(32*fall),-17,8),flop);
  hips=Vector3.Lerp(hips,-f*15+Down*(5+stretchWave-2*walk*Math.Abs(Sin(phase)))+s*(1.6f*walk*Sin(phase)),grip);
  chest=Vector3.Lerp(chest,f*9+Down*(16+.8f*stretchWave),grip);
  head=Vector3.Lerp(head,f*(16-7*awayGrip)+Down*(2+1.4f*stretchWave+3*awayGrip),grip);
  hips=Vector3.Lerp(hips,-f*8+Down*18,busy);
  head=Vector3.Lerp(head,f*7+Down*(-13+waitWave),busy);
  Put(b,1,head,0);Put(b,2,across,0);Put(b,3,below,0);Put(b,4,forward,0);
  Put(b,5,new Vector3(21.8f,18.7f-3*nap,18.6f),0);
  Put(b,6,chest,16.3f-run+nap+5*curl);Put(b,7,hips,18.8f-run+nap+4*curl);
  for(int i=0;i<4;i++){
   bool front=i<2;int side=i%2==0?-1:1;
   double a=phase+(side==1?Math.PI:0)+(front?0:Math.PI*.8);
   float swing=Sin(a)*run*9,raise=Math.Max(0,Sin(a+Math.PI/2))*run*10;
   Vector3 shoulder=(front?chest:hips)+s*(side*8)+f*(front?3:-2)+Down*2;
   Vector3 foot=f*((front?12:-10)+swing)+s*(side*9)+Down*(32-raise-3*nap-20*curl);
    shoulder=Vector3.Lerp(shoulder,s*(side*7)+Down*(front?2:8)+f*3,curl);
    foot=Vector3.Lerp(foot,s*(side*6)+Down*(front?10:14)+f*(front?9:6),curl);
     float kick=Sin(51*fall+i*2.5)*3*(1-Ease(.62,.76,fall));
    shoulder=Vector3.Lerp(shoulder,new Vector3(7,front?2:17,side*8),flop);
    foot=Vector3.Lerp(foot,new Vector3(21+side*3+kick,(front?1:22)+side*5+kick*.5f,side*11+5),flop);
   int active=Sin(yaw)<0?-Math.Sign(reach):Math.Sign(reach);
   if(front&&side==active&&paw>0){
    float sign=Math.Sign(reach);
    float down=Ease(15,40,contact.Y);
    shoulder=Vector3.Lerp(shoulder,new Vector3(sign*(12-5*down),13+5*down,14),paw);
    Vector3 raised=new Vector3(sign*(34+4*Math.Abs(f.X)),1,19);
    raised=Vector3.Lerp(raised,new Vector3(sign*12,17,24),down);
    foot=Vector3.Lerp(foot,raised,paw);
    foot=Vector3.Lerp(foot,new Vector3(contact.X,contact.Y,19),hit);
   }
   shoulder=Vector3.Lerp(shoulder,(front?chest:hips)+s*(side*7)+Down*3,grip);
    foot=Vector3.Lerp(foot,front?GripAnchor(yaw)+s*(side*5):RearStep(yaw,phase,side,walk),grip);
   Put(b,8+i,shoulder,6.2f);Put(b,12+i,foot,5.8f);
  }
  double lag=Math.Max(-.64,Math.Min(.64,Math.Atan2(Math.Sin(trail-yaw),Math.Cos(trail-yaw))));
  lag*=1-dizzy;
  Vector3 root=hips-f*12+Down*1.5f;
  Vector3 bend=root-f*12+Down*(17-20*run);
  float rear=Ease(.2,1,-Sin(yaw));
  float sweep=Sin(2.15*t+.09*Sin(phase));
  Vector3 outer=-Heading(yaw+.38*lag)*34+Down*(30-35*run)+s*(4+rear*7);
  Vector3 tip=-Heading(yaw+.8*lag)*32+Down*(13-40*run+rear*(13*run-5))+s*(9+rear*12+5*sweep);
  // Foreshorten the upright plume when looking along it, rather than letting it
  // silhouette as a third ear. The tip still follows the delayed tail heading.
  float overlap=1-Ease(9,32,Math.Abs(tip.X));
  float lower=overlap*run*(1-curl)*(1-flop);
  tip+=Down*(lower*(rear*15+Ease(.05,.95,Sin(yaw))*31));
  outer+=Down*(lower*9);
  bend=Vector3.Lerp(bend,-f*39+Down*4,grip);
  outer=Vector3.Lerp(outer,-f*37-Down*19+s*5,grip);
  tip=Vector3.Lerp(tip,-f*(27-7*awayGrip)-Down*(29+stretchWave*2-12*awayGrip)+s*(9+4*sweep),grip);
  tip=Vector3.Lerp(tip,-f*21+s*(24+9*waitWave)+Down*30,busy);
  outer=Vector3.Lerp(outer,-f*31+s*10+Down*31,busy);
  if(tip.X*tip.X>1444)tip.X=Math.Sign(tip.X)*38;
  root=Vector3.Lerp(root,hips-f*9+Down*2,curl);
  bend=Vector3.Lerp(bend,-f*24+Down*8,curl);
  outer=Vector3.Lerp(outer,-f*15+Down*23,curl);
  tip=Vector3.Lerp(tip,f*6+Down*17,curl);
  root=Vector3.Lerp(root,hips+new Vector3(-4,8,-6),flop);
  bend=Vector3.Lerp(bend,new Vector3(-13,34,-6),flop);
  outer=Vector3.Lerp(outer,new Vector3(-17,38,-8),flop);
  tip=Vector3.Lerp(tip,new Vector3(-16+2*Sin(fall*37),44,-7),flop);
   double tailDt=t-plumeTime;plumeTime=t;
   float free=(1-curl)*(1-flop)*(1-nap*.8f);
   float turnPull=(float)Math.Sin(lag)*free;
   if(tailDt<=0||tailDt>.12)plumeTurn=turnPull;
   else plumeTurn+=(turnPull-plumeTurn)*(float)(1-Math.Exp(-tailDt*10));
   for(int i=0;i<=6;i++){
   float a=i/6f,q=1-a;
   Vector3 joint=root*(q*q*q)+bend*(3*q*q*a)+outer*(3*q*a*a)+tip*(a*a*a);
    // A traveling bend leads into a smaller, delayed flick at the very end.
    float wave=Sin(3.5*t-4.4*a)+.4f*Sin(5.4*t-5.7*a);
    float flick=Sin(6.4*t-5*a)*Ease(.62,1,a);
    joint+=free*a*(s*(6*wave+a*(2*flick+6*plumeTurn))+Down*(2.6f*Sin(3.5*t-4.4*a+1.57)+1.3f*flick)+f*(4*wave));
    joint=root+SoftTail(i,joint-root,tailDt,free*a);
    joint.X=Math.Max(-39,Math.Min(39,joint.X));joint.Y=Math.Max(-40,Math.Min(44,joint.Y));
    Put(b,16+i,joint,5.1f+1.55f*Sin(a*Math.PI)-.85f*a*a);
  }
  for(int i=0;i<2;i++){
   int side=i==0?-1:1;float twitch=(float)Math.Pow(Math.Max(0,Sin(t*2.1+side)),16)+settle*Sin(6*Math.PI*shakeTime-1)*side;
   Put(b,23+i,new Vector3(side*12,-10,-2),8.5f);
   Put(b,25+i,new Vector3(side*(16+2*twitch),-25+4*nap+2*twitch+5*curl+2*flop,-2),2.5f);
  }
  // Rotate around the cat's own left-right axis, including the head basis.
  if(curl>0){
    var axis=Vector3.Normalize(-s);
    var rotation=Quaternion.CreateFromAxisAngle(axis,tumble*6.2831853f);
   for(int i=1;i<=22;i++)if(i!=5){
    int n=i*4;Vector3 joint=new Vector3(b[n],b[n+1],b[n+2]);
    Put(b,i,Vector3.Transform(joint,rotation),b[n+3]);
   }
  }
  float blink=(1-nap)*(1-impact)*Math.Max(Math.Max(run,dizzy),(float)Math.Min(1,Math.Abs(t%3.85-3.62)*13));
  Put(b,27,new Vector3(blink*(1-Ease(.06,.42,settle)),dizzy*Sin(fall*44),dizzy*Sin(fall*44+1.57)),0);
  Pigment(b,30,Color.FromArgb(colors[coat]));for(int i=0;i<8;i++)Pigment(b,31+i,Feature(i,coat));
  Bitmap result=surface.Draw(size,b);
  float sparkle=Ease(.64,.69,fall)*(1-Ease(.815,.87,fall));
  if(sparkle>.05f||nap>.55f)using(var g=Graphics.FromImage(result)){
   g.ScaleTransform(size/100f,size/100f);
    if(sparkle>.05f){g.TranslateTransform(42,47);Stars(g,fall*2,sparkle);}
   else using(var font=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel)){
    g.DrawString("z Z",font,Brushes.White,54,13+breath*3);g.DrawString("z Z",font,Brushes.Black,53,12+breath*3);
   }
  }
  return result;
 }
}
