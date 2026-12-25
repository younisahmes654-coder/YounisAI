@echo off
dotnet publish YounisAI\YounisAI.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o publish
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" Installer\YounisAI.iss
echo Done: Installer\Output\YounisAI-Setup.exe
pause