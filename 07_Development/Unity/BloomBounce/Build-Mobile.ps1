param(
    [ValidateSet('Prepare','Verify','Android','iOS','DesktopVerification')][string]$Target = 'Android',
    [string]$UnityEditor = 'C:\Program Files\Unity\Hub\Editor\6000.3.25f1\Editor\Unity.exe'
)
$ErrorActionPreference = 'Stop'
$bloomProject = $PSScriptRoot
if (-not (Test-Path -LiteralPath $UnityEditor)) { throw "Unity Editor not found: $UnityEditor" }
$bloomLogs = Join-Path $bloomProject 'Logs'
New-Item -ItemType Directory -Force -Path $bloomLogs | Out-Null
$bloomMethod = switch ($Target) {
    'Verify' { 'BloomBounce.Editor.NativeVerification.RunAll' }
    'iOS' { 'BloomBounce.Editor.MobileBuild.IOS' }
    default { 'BloomBounce.Editor.MobileBuild.' + $Target }
}
$bloomPlatform = switch ($Target) { 'Android' { 'Android' }; 'iOS' { 'iOS' }; default { 'StandaloneWindows64' } }
$bloomLog = Join-Path $bloomLogs ($Target + '.log')
$bloomArgs = @('-batchmode','-nographics','-quit','-projectPath',('"' + $bloomProject + '"'),'-buildTarget',$bloomPlatform,'-executeMethod',$bloomMethod,'-logFile',('"' + $bloomLog + '"'))
$bloomProcess = Start-Process -FilePath $UnityEditor -ArgumentList $bloomArgs -WindowStyle Hidden -PassThru
Write-Host "Unity is running. Log: $bloomLog"
$bloomProcess.WaitForExit()
if ($bloomProcess.ExitCode -ne 0) { Get-Content -Tail 70 -LiteralPath $bloomLog; throw "Unity failed with exit code $($bloomProcess.ExitCode)." }
Write-Host "Completed $Target. See $bloomLog and the Builds folder."
