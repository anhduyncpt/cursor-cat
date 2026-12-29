@echo off
setlocal
pushd "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /optimize+ /target:winexe /out:PounceJelly.exe /resource:Jelly.hlsl,Jelly.hlsl /r:System.Numerics.dll Pounce.cs Motion.cs Chase.cs Face.cs Rig.cs Surface.cs
set result=%errorlevel%
popd
exit /b %result%
