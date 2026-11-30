param([string]$A, [string]$B)
Add-Type -AssemblyName System.Drawing
$a = New-Object System.Drawing.Bitmap($A)
$b = New-Object System.Drawing.Bitmap($B)
if ($a.Width -ne $b.Width -or $a.Height -ne $b.Height) { "SIZE $($a.Width)x$($a.Height) vs $($b.Width)x$($b.Height)"; exit }
$count = 0; $minX = 99999; $maxX = -1; $minY = 99999; $maxY = -1
for ($y = 0; $y -lt $a.Height; $y++) {
  for ($x = 0; $x -lt $a.Width; $x++) {
    if ($a.GetPixel($x, $y).ToArgb() -ne $b.GetPixel($x, $y).ToArgb()) {
      $count++
      if ($x -lt $minX) { $minX = $x }; if ($x -gt $maxX) { $maxX = $x }
      if ($y -lt $minY) { $minY = $y }; if ($y -gt $maxY) { $maxY = $y }
    }
  }
}
if ($count -eq 0) { "IDENTICAL" } else { "DIFF pixels=$count box=($minX,$minY)-($maxX,$maxY)" }
