# Bouwt GrandTheftArdougne.exe uit index.html. Draai na elke wijziging:  .\build.ps1
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /out:"$PSScriptRoot\GrandTheftArdougne.exe" `
  /resource:"$PSScriptRoot\index.html,index.html" `
  /reference:System.Windows.Forms.dll "$PSScriptRoot\launcher\Launcher.cs"
if ($LASTEXITCODE -eq 0) { "Klaar: GrandTheftArdougne.exe" }
