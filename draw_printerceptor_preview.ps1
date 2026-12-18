param([string]$OutputPath = (Join-Path $PSScriptRoot 'mod\preview.png'))

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$source = [Drawing.Image]::FromFile((Join-Path $PSScriptRoot 'assets\printerceptor_wiki_building.png'))
$bitmap = New-Object Drawing.Bitmap 512, 512
$graphics = [Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$graphics.Clear([Drawing.Color]::White)
$yellow = New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 202, 0))
$outline = New-Object Drawing.Pen ([Drawing.Color]::FromArgb(91, 62, 0)), 2.5
$outline.LineJoin = [Drawing.Drawing2D.LineJoin]::Round
$family = New-Object Drawing.FontFamily 'Arial'
$format = New-Object Drawing.StringFormat
$format.Alignment = [Drawing.StringAlignment]::Center
try {
    foreach ($line in @(@('PRINTERCEPTOR', 48, 15), @('TWEAKS AND LIMITS', 29, 82))) {
        $path = New-Object Drawing.Drawing2D.GraphicsPath
        try {
            $rect = New-Object Drawing.RectangleF 0, ([single]$line[2]), 512, 70
            $path.AddString([string]$line[0], $family, [int][Drawing.FontStyle]::Bold, [single]$line[1], $rect, $format)
            $graphics.DrawPath($outline, $path)
            $graphics.FillPath($yellow, $path)
        } finally { $path.Dispose() }
    }
    $graphics.DrawImage($source, (New-Object Drawing.Rectangle 66, 158, 380, 325))
    $bitmap.Save($OutputPath, [Drawing.Imaging.ImageFormat]::Png)
} finally {
    $format.Dispose(); $family.Dispose(); $outline.Dispose(); $yellow.Dispose()
    $graphics.Dispose(); $bitmap.Dispose(); $source.Dispose()
}
