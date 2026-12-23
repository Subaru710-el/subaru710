@echo off
setlocal
pushd "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%fx%\csc.exe" set "fx=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"
"%fx%\csc.exe" /nologo /target:winexe /out:CyberSpriteBlue.exe /lib:"%fx%\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Speech.dll /resource:Window.xaml,Window.xaml Sprite.cs Chat.cs
if errorlevel 1 (
 echo Build failed. Close CyberSprite and check the errors above.
 pause
 exit /b 1
)
popd
echo Built CyberSpriteBlue.exe

