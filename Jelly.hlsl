cbuffer Rig : register(b0) { float4 j[64]; }
RWBuffer<uint> pixels : register(u0);

float merge(float a,float b,float width) {
 float k=max(width-abs(a-b),0);
 return min(a,b)-k*k*(.25/width);
}
float limb(float3 p,float4 a,float4 b) {
 float3 v=b.xyz-a.xyz,w=p-a.xyz;
 float f=saturate(dot(w,v)/max(dot(v,v),.001));
 return length(w-v*f)-lerp(a.w,b.w,f);
}
float3 localHead(float3 p) {
 float3 q=p-j[1].xyz;
 return float3(dot(q,j[2].xyz),dot(q,j[3].xyz),dot(q,j[4].xyz));
}
float skull(float3 q) {
 float3 r=j[5].xyz;
 return (length(q/r)-1)*min(r.y,r.z);
}
float field(float3 p) {
 float3 q=localHead(p);
 float head=skull(q);
 head=merge(head,min(limb(q,j[23],j[25]),limb(q,j[24],j[26])),3.8);
 float body=limb(p,j[6],j[7]);
 float legs=100,tail=100;
 [unroll] for(int i=0;i<4;i++) legs=min(legs,limb(p,j[8+i],j[12+i]));
 [unroll] for(int k=16;k<22;k++) tail=min(tail,limb(p,j[k],j[k+1]));
 body=merge(body,legs,5.8);
 body=merge(body,tail,3.5);
 return merge(body,head,5.2);
}
float3 normalAt(float3 p) {
 float2 e=float2(.48,-.48);
 return normalize(e.xyy*field(p+e.xyy)+e.yyx*field(p+e.yyx)+e.yxy*field(p+e.yxy)+e.xxx*field(p+e.xxx));
}
float disk(float2 p,float radius,float aa) {return 1-smoothstep(radius-aa,radius+aa,length(p));}
float3 shade(float3 p,float aa,float2 rot) {
 float3 n=normalAt(p);
 float3 light=float3(-.44,-.76,.48);
 light.xy=float2(dot(light.xy,rot),dot(light.xy,float2(-rot.y,rot.x)));
 float diffuse=saturate(.52+.48*dot(n,light));
 float occlusion=1-.38*saturate(1-field(p+n*5)/5)-.28*saturate(1-field(p+n*12)/12);
 float edge=pow(saturate(1-n.z),2);
 float spec=pow(saturate(dot(n,normalize(light+float3(0,0,1)))),12);
 float3 base=j[30].rgb;
 float3 col=(base*(.68+.34*diffuse)+float3(.088,.088,.11)*diffuse*diffuse+.047*spec+.07*edge)*occlusion;
 float3 q=localHead(p);
 float side=q.x<0?-1:1;
 float3 ear=side<0?j[33].rgb:j[34].rgb;
 float2 uv=float2(abs(q.x),q.y);
 float3 localN=float3(dot(n,j[2].xyz),dot(n,j[3].xyz),dot(n,j[4].xyz));
 if(q.y < -10 && q.z> -2) {
  float2 tip=side<0?j[25].xy:j[26].xy;
  float h=saturate((uv.y-tip.y)/12);
  float width=(.6+3*h)*smoothstep(0,.34,h);
  float mask=(1-smoothstep(width-aa,width+aa,abs(uv.x-lerp(abs(tip.x),12,h))))*(1-smoothstep(.76,1,h));
  col=lerp(col,ear*(.75+.25*diffuse),mask*smoothstep(.18,.62,localN.z));
 }
 if(j[29].x>0 && q.z>6 && q.y< -3 && abs(skull(q))<1.7) {
  float2 forehead=q.xy+float2(0,10);
  float3 ink=dot(base,float3(.3,.59,.11))>.58?float3(.14,.12,.18):float3(1,.99,.91);
  [unroll] for(int k=0;k<8;k++) {
   float a=6.2831853*(j[29].y/1.0666667-k*.125);
   float2 center=4.55*float2(cos(a),sin(a));
   col=lerp(col,ink,j[29].x*(1-.114*k)*disk(forehead-center,1.55-.055*k,aa*.8));
  }
 }
 if(q.z>4 && abs(skull(q))<1.7 && q.y>-11) {
  float2 eyePos=uv-float2(8.6,1.8);
  float3 iris=side<0?j[31].rgb:j[32].rgb;
  float open=j[27].x;
  float2 e=eyePos;e.y/=max(.08,open);
  float eye=disk(e,5.55,aa);
  float2 delta=float2(side*j[27].y,j[27].z)*1.2;
  float3 eyeball=lerp(iris,j[36].rgb,disk(e-delta,4.1,aa*.8));
  eyeball=lerp(eyeball,j[37].rgb,disk(e-delta+float2(side*1.55,1.8),1.38,aa*.65));
  float lid=(1-smoothstep(.62,1.38,abs(eyePos.y-1+.078*eyePos.x*eyePos.x)))*(1-smoothstep(3.5,4.5,abs(eyePos.x)));
  col=lerp(col,iris,lid*(1-smoothstep(.08,.27,open)));
  col=lerp(col,eyeball,eye*smoothstep(.08,.27,open));
  col=lerp(col,j[35].rgb,disk((uv-float2(0,6.5))*float2(.84,1.25),1.65,aa));
  col=lerp(col,j[38].rgb,.38*disk((uv-float2(12,8))*float2(.7,1.5),2.25,aa));
 }
 return saturate(col);
}
[numthreads(8,8,1)]
void render(uint3 id:SV_DispatchThreadID) {
 uint size=(uint)j[0].x;
 if(id.x>=size || id.y>=size)return;
 float2 pos=(float2(id.xy)+.5)*100.0/size-50-j[28].xy;
 float2 rot=float2(cos(j[0].w),sin(j[0].w));
 float sy=j[0].z;
 pos=float2(dot(pos,rot),dot(pos,float2(-rot.y,rot.x)))/j[0].y;
 pos*=float2(sqrt(sy),1/sy);
 float aa=clamp(66.0/size,.42,1.2);
 float3 p=float3(pos,68);
 float nearest=100;
 [loop] for(int i=0;i<28;i++) {
  float d=field(p);
  nearest=min(nearest,d);
  // A grazing ray can still meet the body behind a paw or the tail.
  if(d<.055 || p.z< -65)break;
  p.z-=max(.48,d*.91);
 }
 float alpha=1-smoothstep(1.75-aa,1.75+aa,nearest);
 float3 rgb=float3(1,.983,.95);
 if(nearest<aa)rgb=lerp(shade(p,aa,rot),rgb,smoothstep(.12,aa,nearest));
 uint4 c=(uint4)round(255*float4(rgb*alpha,alpha));
 pixels[id.y*size+id.x]=c.b|(c.g<<8)|(c.r<<16)|(c.a<<24);
}
