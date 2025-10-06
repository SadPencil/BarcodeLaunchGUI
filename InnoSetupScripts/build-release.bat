@echo on

rd /q /s .\publish
dotnet build -c Release -r win-x86 --no-self-contained /p:PublishSingleFile=false /p:PublishTrimmed=true /p:TrimMode=copyused /p:PublishReadyToRun=true -o .\publish ..\BarcodeLaunch.Desktop\BarcodeLaunch.Desktop.csproj

pause