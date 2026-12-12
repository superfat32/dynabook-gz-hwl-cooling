@echo off
setlocal
pushd "%~dp0" || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Management.dll /out:DynabookCooling.exe CoolingMode.cs
set "buildResult=%errorlevel%"
popd
exit /b %buildResult%
