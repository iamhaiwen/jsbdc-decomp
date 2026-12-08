Add-Type -AssemblyName System.Drawing

$appRoot = Split-Path -Parent $PSScriptRoot
$logoPath = Join-Path $appRoot 'public\assets\Background.png'
$outDir = Join-Path $appRoot 'public\icons'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$logo = [System.Drawing.Image]::FromFile($logoPath)
$accent = [System.Drawing.Color]::FromArgb(255, 27, 159, 224)

function New-Icon {
  param(
    [int]$Size,
    [string]$Name,
    [double]$LogoRatio = 0.72
  )

  $bitmap = New-Object System.Drawing.Bitmap $Size, $Size
  $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
  $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
  $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $graphics.Clear($accent)

  $drawSize = [int]($Size * $LogoRatio)
  $offset = [int](($Size - $drawSize) / 2)
  $graphics.DrawImage($logo, $offset, $offset, $drawSize, $drawSize)

  $path = Join-Path $outDir $Name
  $bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)

  $graphics.Dispose()
  $bitmap.Dispose()
  Write-Host "generated $Name ($Size x $Size)"
}

New-Icon -Size 192 -Name 'icon-192.png'
New-Icon -Size 512 -Name 'icon-512.png'
New-Icon -Size 512 -Name 'maskable-512.png' -LogoRatio 0.52
New-Icon -Size 180 -Name 'apple-touch-icon.png'
New-Icon -Size 32 -Name 'favicon-32.png' -LogoRatio 0.8
New-Icon -Size 48 -Name 'favicon-48.png' -LogoRatio 0.8

$logo.Dispose()
