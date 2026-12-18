param([string]$OutputPath = (Join-Path $PSScriptRoot 'mod\preview.png'))

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$bitmap = New-Object System.Drawing.Bitmap 512, 512
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([System.Drawing.Color]::FromArgb(20, 32, 45))
$teal = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(71, 211, 192))
$light = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(231, 240, 239))
$dark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(42, 62, 76))
$font = New-Object System.Drawing.Font 'Arial', 31, ([System.Drawing.FontStyle]::Bold)
$small = New-Object System.Drawing.Font 'Arial', 19, ([System.Drawing.FontStyle]::Bold)
try {
    $graphics.FillRectangle($dark, 52, 141, 408, 244)
    $graphics.FillRectangle($teal, 64, 154, 384, 8)
    $graphics.FillEllipse($teal, 198, 180, 116, 145)
    $graphics.FillEllipse($light, 209, 191, 94, 122)
    $graphics.FillEllipse($teal, 235, 231, 20, 20)
    $graphics.FillEllipse($teal, 266, 259, 14, 14)
    for ($i = 0; $i -lt 9; $i++) {
        $graphics.FillEllipse($teal, (91 + 38 * $i), 345, 24, 24)
    }
    $graphics.DrawString('PRINTERCEPTOR', $font, $light, 70, 42)
    $graphics.DrawString('TWEAKS AND LIMITS', $small, $teal, 123, 94)
    $graphics.DrawString('9 CHARGE RESERVE', $small, $light, 134, 420)
    $bitmap.Save($OutputPath, [System.Drawing.Imaging.ImageFormat]::Png)
} finally {
    $small.Dispose(); $font.Dispose(); $dark.Dispose(); $light.Dispose(); $teal.Dispose()
    $graphics.Dispose(); $bitmap.Dispose()
}
