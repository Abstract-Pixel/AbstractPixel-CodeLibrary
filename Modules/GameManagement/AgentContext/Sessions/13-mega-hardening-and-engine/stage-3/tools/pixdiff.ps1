# Compares two PNG files pixel by pixel. Prints IDENTICAL, SIZE (different sizes) or DIFF with the count and the box.
# usage: powershell -NoProfile -File pixdiff.ps1 <first.png> <second.png>   (absolute paths)
# Fixed in 13-3c: the first version used the variable names $a and $b for the bitmaps. PowerShell names are not case
# sensitive, so they were the typed string parameters $A and $B: the bitmaps turned into text, nothing was compared, and
# the script said IDENTICAL for any two files. Self-test: pixdiff.ps1 -SelfTest must print OK.
param([string]$FirstPath, [string]$SecondPath, [switch]$SelfTest)
Add-Type -AssemblyName System.Drawing

function Compare-Pngs([string]$PathOne, [string]$PathTwo) {
  $imageOne = New-Object System.Drawing.Bitmap($PathOne)
  $imageTwo = New-Object System.Drawing.Bitmap($PathTwo)
  if ($imageOne.Width -ne $imageTwo.Width -or $imageOne.Height -ne $imageTwo.Height) {
    return "SIZE $($imageOne.Width)x$($imageOne.Height) vs $($imageTwo.Width)x$($imageTwo.Height)"
  }
  $count = 0; $minX = 99999; $maxX = -1; $minY = 99999; $maxY = -1
  for ($y = 0; $y -lt $imageOne.Height; $y++) {
    for ($x = 0; $x -lt $imageOne.Width; $x++) {
      if ($imageOne.GetPixel($x, $y).ToArgb() -ne $imageTwo.GetPixel($x, $y).ToArgb()) {
        $count++
        if ($x -lt $minX) { $minX = $x }
        if ($x -gt $maxX) { $maxX = $x }
        if ($y -lt $minY) { $minY = $y }
        if ($y -gt $maxY) { $maxY = $y }
      }
    }
  }
  $imageOne.Dispose(); $imageTwo.Dispose()
  if ($count -eq 0) { return "IDENTICAL" }
  return "DIFF pixels=$count box=($minX,$minY)-($maxX,$maxY)"
}

if ($SelfTest) {
  $folder = Join-Path ([System.IO.Path]::GetTempPath()) "pixdiff-selftest"
  New-Item -ItemType Directory -Force $folder | Out-Null
  $one = New-Object System.Drawing.Bitmap(4, 4)
  $two = New-Object System.Drawing.Bitmap(4, 4)
  $two.SetPixel(2, 3, [System.Drawing.Color]::Red)
  $one.Save("$folder\one.png"); $two.Save("$folder\two.png")
  $same = Compare-Pngs "$folder\one.png" "$folder\one.png"
  $different = Compare-Pngs "$folder\one.png" "$folder\two.png"
  if ($same -eq "IDENTICAL" -and $different -eq "DIFF pixels=1 box=(2,3)-(2,3)") { "OK" } else { "BROKEN: same='$same' different='$different'" }
  exit
}
Compare-Pngs $FirstPath $SecondPath
