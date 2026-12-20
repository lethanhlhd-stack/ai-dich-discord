$ErrorActionPreference='Stop'
$asm=[Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot 'AIDichThuat-Discord.exe'))
$g=$asm.GetType('TramMa.DiscordGlossary',$true)
$f=[Reflection.BindingFlags]'Static,NonPublic'
$d=$g.GetMethod('DisplayTerm',$f)
foreach($a in @('CT','TC','AFK','AoE','F2P','KB','LFG')) { $v=$d.Invoke($null,@($a)); if(!$v.Contains(' (')) {throw "No expansion for $a"}; $v }
$e=$g.GetMethod('ApplyEventNames',$f)
if($e.Invoke($null,@('CT TC','ct, Tribe Clash @CT https://example.org/TC','Tiếng Việt')) -cne 'Băng Kết, Bộ Lạc Tranh Bá @CT https://example.org/TC'){throw 'Event names test failed'}
$type=$asm.GetType('TramMa.Ollama',$true)
$method=$type.GetMethod('TranslateDiscord',[Reflection.BindingFlags]'Instance,NonPublic')
$backend=[Activator]::CreateInstance($type)
$items=@'
[["Since px has become less active, I've talked with ggrininder from purple.","Dạo này px ít hoạt động hơn nên tôi đã nói chuyện với ggrininder bên phe Tím."],["Oooh and this is just because they are the strongest on their side. It doesn't hurt to not poke the bear when kitchen is also keeping it on the low","À, cũng vì họ là nhóm mạnh nhất bên đó. kitchen đang giữ kín tiếng, nên mình tránh chọc vào họ thì hơn."],["Oh and btw, yes they will go after us this ct","À mà đúng rồi, họ sẽ nhắm đánh mình ở Băng Kết lần này."],["Let’s use this CT as a way to test our CT strategy. We need to be better at war lead and planing.","Dùng trận Băng Kết này để thử chiến thuật của mình nhé. Mình cần cải thiện cách chỉ huy và lên kế hoạch."],["Save your lineup for TC.","Để dành đội hình cho Bộ Lạc Tranh Bá nhé."]]
'@ | ConvertFrom-Json
try{
foreach($item in $items){
$t=[Threading.CancellationTokenSource]::new([TimeSpan]::FromSeconds(60))
try{
 $answer=$method.Invoke($backend,@('qwen3:4b-instruct','Tiếng Việt',[string]$item[0],$t.Token)).GetAwaiter().GetResult()
 [pscustomobject]@{Original=$item[0]; Reference=$item[1]; App=$answer} | ConvertTo-Json -Compress
}finally{$t.Dispose()}
}
}finally{$backend.Dispose()}

