using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

partial class Pounce {
 static string facePath {get{return Path.Combine(Path.GetDirectoryName(coatPath),"face.txt");}}
 const int LeftEye=0,RightEye=1,LeftEar=2,RightEar=3,Nose=4,Pupils=5,Highlights=6,Cheeks=7;
 // -1 follows the selected coat's original palette.
 static readonly int[] faceColors={-1,-1,-1,-1,-1,-1,-1,-1};
 static Color Feature(int index,int coat){
  int rgb=faceColors[index];
  if(rgb<0){
   switch(index){
    case LeftEye:case RightEye:rgb=0xffcd69;break;
    case Pupils:rgb=0x0c0b11;break;
    case Highlights:rgb=0xffffff;break;
    case Cheeks:rgb=0xff9397;break;
    default:rgb=coat==0?0x9a6a7f:0xe48f87;break;
   }
  }
  return Color.FromArgb(rgb|unchecked((int)0xff000000));
 }
 static void LoadFace(string path){
  try{
   string[] lines=File.ReadAllLines(path);
   for(int i=0;i<Math.Min(lines.Length,faceColors.Length);i++){
    int value;
    if(int.TryParse(lines[i],out value)&&value>=-1&&value<=0xffffff)faceColors[i]=value;
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static void SaveFace(string path){
  Directory.CreateDirectory(Path.GetDirectoryName(path));
  File.WriteAllLines(path,Array.ConvertAll(faceColors,x=>x.ToString()));
 }
 void ApplyFace(){
  pose="";RefreshIcon();
  try{SaveFace(facePath);}
  catch(Exception err){
   if(!(err is IOException||err is UnauthorizedAccessException))throw;
   tray.ShowBalloonTip(3000,"Pounce","Face colors applied but could not be saved.",ToolTipIcon.Warning);
  }
 }
 void FaceMenu(){
  var group=new ToolStripMenuItem("Face colors");menu.Items.Add(group);
  FaceItem(group,"Both eyes",LeftEye,RightEye);
  FaceItem(group,"Left eye",LeftEye);FaceItem(group,"Right eye",RightEye);
  FaceItem(group,"Pupils",Pupils);FaceItem(group,"Eye highlights",Highlights);
  group.DropDownItems.Add(new ToolStripSeparator());
  FaceItem(group,"Both inner ears",LeftEar,RightEar);
  FaceItem(group,"Left inner ear",LeftEar);FaceItem(group,"Right inner ear",RightEar);
  FaceItem(group,"Nose",Nose);FaceItem(group,"Cheeks",Cheeks);
  group.DropDownItems.Add(new ToolStripSeparator());
  group.DropDownItems.Add("Reset face colors",null,(s,e)=>{
   for(int i=0;i<faceColors.Length;i++)faceColors[i]=-1;
   ApplyFace();
  });
 }
 void FaceItem(ToolStripMenuItem group,string label,params int[] indices){
  var item=new ToolStripMenuItem(label+"...");group.DropDownItems.Add(item);
  group.DropDownOpening+=(s,e)=>{
   Color current=Feature(indices[0],coat);
   item.ShortcutKeyDisplayString=indices.Length==2&&current!=Feature(indices[1],coat)?"Mixed":"#"+(current.ToArgb()&0xffffff).ToString("X6");
  };
  item.Click+=(s,e)=>{
   using(var picker=new ColorDialog()){
    picker.FullOpen=true;picker.AnyColor=true;picker.Color=Feature(indices[0],coat);
    int[] palette=new int[faceColors.Length+1];
    for(int i=0;i<faceColors.Length;i++)palette[i]=ColorTranslator.ToWin32(Feature(i,coat));
    palette[faceColors.Length]=ColorTranslator.ToWin32(Color.FromArgb(colors[coat]));
    picker.CustomColors=palette;
    if(picker.ShowDialog()!=DialogResult.OK)return;
    foreach(int index in indices)faceColors[index]=picker.Color.ToArgb()&0xffffff;
    ApplyFace();
   }
  };
 }
}
