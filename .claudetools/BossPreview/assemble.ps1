$enc = New-Object System.Text.UTF8Encoding($false)
$head = [System.IO.File]::ReadAllLines('D:\MergeIdleBoss\.claudetools\BossPreview\head.cs.txt', $enc)
$body = [System.IO.File]::ReadAllLines('D:\MergeIdleBoss\.claudetools\BossPreview\boss_all.cs.txt', $enc)
$all = New-Object System.Collections.Generic.List[string]
$all.AddRange($head); $all.AddRange($body)
$txt = ($all -join "`r`n") + "`r`n"
$txt = $txt.Replace('DrawBoss01_OrcWarlordKing(c, fr, backView)','DrawBoss01_HornedChieftain(c, fr, backView)').Replace('DrawBoss02_FrostYetiBehemoth(c, fr, backView)','DrawBoss02_CrimsonBrute(c, fr, backView)').Replace('DrawBoss03_SylvanWraithEmpress(c, fr, backView)','DrawBoss03_SnowYeti(c, fr, backView)').Replace('DrawBoss04_AbyssalSkullReaper(c, fr, backView)','DrawBoss04_ShadowArchmage(c, fr, backView)').Replace('DrawBoss05_VolcanicDemonOverlord(c, fr, backView)','DrawBoss05_BlackArmorDemon(c, fr, backView)')
[System.IO.File]::WriteAllText('D:\MergeIdleBoss\Assets\Script\Editor\BossIsoArt.cs', $txt, $enc)
'assembled'
