@echo on

rd /q /s .\publish
dotnet build -c Release -r win-x86 --self-contained /p:PublishSingleFile=false /p:PublishTrimmed=false /p:PublishReadyToRun=true -o .\publish ..\BarcodeLaunch.Desktop\BarcodeLaunch.Desktop.csproj

pause