@echo off
pushd "%~dp0" || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /resource:Regie.zip,Regie /resource:Inhalt.zip,Inhalt /resource:Lektorat.tsv,Lektorat /out:Erathia.exe Paket.cs MenueArchiv.cs Mehrspieler.cs Stufenaufstieg.cs Wachen.cs Alt.cs Texte.cs Stimmen.cs Szenarien.cs Klinge.cs Klassik.cs Hota.cs Ton.cs Lektorat.cs Regie.cs Spezialitaeten.cs
set "status=%errorlevel%"
popd
exit /b %status%
