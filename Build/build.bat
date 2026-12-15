@ECHO OFF


REM Select program path based on current machine environment
set ProgramDir=%ProgramFiles%
if not "%ProgramFiles(x86)%".=="". set ProgramDir=%ProgramFiles(x86)%


REM set logfile where the infos are written to, and clear that file
set LOG=build.log
echo. > %LOG%


echo.
echo -= MusicBrainzRating =-
echo -=====================-
echo.


echo.
echo Building MusicBrainzRating...
"%WINDIR%\Microsoft.NET\Framework\v3.5\MSBUILD.exe" /target:Rebuild /property:Configuration=Release;AllowUnsafeBlocks=true "..\MusicBrainzRating.sln" >> %LOG%


echo.
echo Building MpeExtension package...
"%ProgramDir%\Team MediaPortal\MediaPortal\MpeMaker.exe" "..\MpeRelease\MusicBrainzRating.xmp2" /B /UpdateXML >> %LOG%

