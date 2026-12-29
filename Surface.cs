using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;

// D3D11 immediate context, owned by the UI thread. The small BGRA buffer is
// staged back to the CPU for the existing click-through layered window.
sealed class Surface : IDisposable {
 [DllImport("d3d11.dll")] static extern int D3D11CreateDevice(IntPtr adapter,int driver,IntPtr software,uint flags,int[] levels,int count,int sdk,out IntPtr dev,out int level,out IntPtr ctx);
 [DllImport("d3dcompiler_47.dll")] static extern int D3DCompile(byte[] data,UIntPtr length,string file,IntPtr defines,IntPtr include,string entry,string profile,uint flags,uint extra,out IntPtr code,out IntPtr errors);
 [DllImport("kernel32.dll",EntryPoint="RtlMoveMemory")] static extern void Copy(IntPtr dst,IntPtr src,UIntPtr bytes);
 delegate IntPtr Pointer(IntPtr self);
 delegate UIntPtr Length(IntPtr self);
 delegate int BufferFn(IntPtr dev,int[] desc,IntPtr init,out IntPtr buffer);
 delegate int ShaderFn(IntPtr dev,IntPtr ptr,UIntPtr length,IntPtr linkage,out IntPtr shader);
 delegate int ViewFn(IntPtr dev,IntPtr buffer,int[] desc,out IntPtr view);
 delegate void SetFn(IntPtr ctx,int slot,int count,ref IntPtr obj);
 delegate void SetViewFn(IntPtr ctx,int slot,int count,ref IntPtr view,IntPtr initial);
 delegate void SetShaderFn(IntPtr ctx,IntPtr shader,IntPtr classes,int count);
 delegate void UpdateFn(IntPtr ctx,IntPtr buffer,int sub,IntPtr box,float[] data,int row,int depth);
 delegate void DispatchFn(IntPtr ctx,int x,int y,int z);
 delegate void CopyFn(IntPtr ctx,IntPtr dest,IntPtr src);
 delegate int MapFn(IntPtr ctx,IntPtr buffer,int sub,int type,int flags,out Mapped mapped);
 delegate void UnmapFn(IntPtr ctx,IntPtr buffer,int sub);
 [StructLayout(LayoutKind.Sequential)] struct Mapped {public IntPtr ptr;public uint row,depth;}
 static T Method<T>(IntPtr obj,int index) where T:class {
  var fn=Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj),index*IntPtr.Size);
  return (T)(object)Marshal.GetDelegateForFunctionPointer(fn,typeof(T));
 }
 static void Check(int hr){if(hr<0)Marshal.ThrowExceptionForHR(hr);}
 static void Release(ref IntPtr obj){if(obj!=IntPtr.Zero){Marshal.Release(obj);obj=IntPtr.Zero;}}
 IntPtr dev,ctx,shader,constants,output,view,staging;
 UpdateFn update;DispatchFn dispatch;CopyFn copy;MapFn map;UnmapFn unmap;
 int extent;
 public Surface(){
  try{
   int level;Check(D3D11CreateDevice(IntPtr.Zero,1,IntPtr.Zero,0,new[]{0xb000},1,7,out dev,out level,out ctx));
   byte[] bytes;
   using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Jelly.hlsl"))
   using(var reader=new BinaryReader(stream))bytes=reader.ReadBytes((int)stream.Length);
   IntPtr code=IntPtr.Zero,errors=IntPtr.Zero;
   try{
    int hr=D3DCompile(bytes,(UIntPtr)bytes.Length,"Jelly.hlsl",IntPtr.Zero,IntPtr.Zero,"render","cs_5_0",0x8000,0,out code,out errors);
    if(hr<0&&errors!=IntPtr.Zero)throw new InvalidOperationException(Marshal.PtrToStringAnsi(Method<Pointer>(errors,3)(errors)));
    Check(hr);Check(Method<ShaderFn>(dev,18)(dev,Method<Pointer>(code,3)(code),Method<Length>(code,4)(code),IntPtr.Zero,out shader));
   }finally{Release(ref code);Release(ref errors);}
   Check(Method<BufferFn>(dev,3)(dev,new[]{64*16,0,4,0,0,0},IntPtr.Zero,out constants));
   Method<SetShaderFn>(ctx,69)(ctx,shader,IntPtr.Zero,0);
   Method<SetFn>(ctx,71)(ctx,0,1,ref constants);
   update=Method<UpdateFn>(ctx,48);dispatch=Method<DispatchFn>(ctx,41);copy=Method<CopyFn>(ctx,47);
   map=Method<MapFn>(ctx,14);unmap=Method<UnmapFn>(ctx,15);
  }catch{Dispose();throw;}
 }
 void Resize(int size){
  if(size<=extent)return;
  Release(ref view);Release(ref output);Release(ref staging);
  var buffer=Method<BufferFn>(dev,3);int count=size*size;
  Check(buffer(dev,new[]{count*4,0,128,0,0,0},IntPtr.Zero,out output));
  Check(buffer(dev,new[]{count*4,3,0,0x20000,0,0},IntPtr.Zero,out staging));
  Check(Method<ViewFn>(dev,8)(dev,output,new[]{42,1,0,count,0},out view));
  Method<SetViewFn>(ctx,68)(ctx,0,1,ref view,IntPtr.Zero);extent=size;
 }
 public Bitmap Draw(int size,float[] data){
  Resize(size);update(ctx,constants,0,IntPtr.Zero,data,0,0);
  dispatch(ctx,(size+7)/8,(size+7)/8,1);copy(ctx,staging,output);
  Mapped result;Check(map(ctx,staging,0,1,0,out result));
  try{
   var b=new Bitmap(size,size,PixelFormat.Format32bppPArgb);
   var dest=b.LockBits(new Rectangle(0,0,size,size),ImageLockMode.WriteOnly,b.PixelFormat);
   try{Copy(dest.Scan0,result.ptr,(UIntPtr)(size*size*4));}finally{b.UnlockBits(dest);}
   return b;
  }finally{unmap(ctx,staging,0);}
 }
 public void Dispose(){Release(ref view);Release(ref output);Release(ref staging);Release(ref shader);Release(ref constants);Release(ref ctx);Release(ref dev);}
}
