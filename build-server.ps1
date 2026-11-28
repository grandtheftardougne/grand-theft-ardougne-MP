$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:exe /out:"$PSScriptRoot\server\GTAServer.exe" /r:System.dll "$PSScriptRoot\server\Server.cs"
