$ErrorActionPreference='Stop'
$a=[Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot 'AIDichThuat-Discord.exe'))
$m=$a.GetType('TramMa.DiscordChat').GetMethod('StripEditMetadata',[Reflection.BindingFlags]'Static,NonPublic')
$cases=@(
 @('Tất cả đang nghỉ trận Băng Kết ở cơ sở (đã chỉnh sửa) Thứ Năm, 10 Tháng Mười Hai, 2026 11:18 CH','Tất cả đang nghỉ trận Băng Kết ở cơ sở'),
 @('Hold base 😁 (edited) Thursday, December 10, 2026 11:18 PM Image','Hold base 😁 Image'),
 @('Meet at 11:18 CH 😁','Meet at 11:18 CH 😁'),
 @('Please type (edited) in your message.','Please type (edited) in your message.')
)
foreach($c in $cases){if($m.Invoke($null,@($c[0])) -cne $c[1]){throw ('Failed: '+$c[0])}}
'Passed 4 edit metadata tests'

