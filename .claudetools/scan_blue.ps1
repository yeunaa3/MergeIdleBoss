$files = @(
 'D:\MergeIdleBoss\Assets\Script\Editor\MergeBossBuilder.cs',
 'D:\MergeIdleBoss\Assets\Script\Editor\UIBuildKit.cs',
 'D:\MergeIdleBoss\Assets\Script\Editor\UIStyleArt.cs',
 'D:\MergeIdleBoss\Assets\Script\Editor\ArenaArt.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\HudScreen.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\HeroModal.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\ShopModal.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\ArenaModal.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\QuestModal.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\QuestRowView.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\ArenaRankRow.cs',
 'D:\MergeIdleBoss\Assets\Script\MergeBoss\UI\ArenaBattleModal.cs'
)
$out = @()
foreach ($f in $files) {
  if (-not (Test-Path $f)) { continue }
  $n = 0
  foreach ($line in Get-Content $f) {
    $n++
    foreach ($m in [regex]::Matches($line, 'Color\(\s*([0-9.]+)f?,\s*([0-9.]+)f?,\s*([0-9.]+)f?')) {
      $r = [double]$m.Groups[1].Value; $g = [double]$m.Groups[2].Value; $b = [double]$m.Groups[3].Value
      if ($g -gt $r + 0.2 -and $b -gt $r + 0.2 -and [Math]::Abs($g - $b) -lt 0.2) { $out += (Split-Path $f -Leaf) + ':' + $n + ' ' + $m.Value }
    }
    foreach ($m in [regex]::Matches($line, 'Hex\(0x([0-9A-Fa-f]{6})')) {
      $v = [Convert]::ToInt32($m.Groups[1].Value, 16)
      $r = (($v -shr 16) -band 255) / 255.0; $g = (($v -shr 8) -band 255) / 255.0; $b = ($v -band 255) / 255.0
      if ($g -gt $r + 0.2 -and $b -gt $r + 0.2 -and [Math]::Abs($g - $b) -lt 0.2) { $out += (Split-Path $f -Leaf) + ':' + $n + ' ' + $m.Value }
    }
  }
}
$out | Out-File -FilePath 'D:\MergeIdleBoss\.claudetools\blue_scan.txt' -Encoding utf8
$out.Count
