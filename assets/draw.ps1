# Regenerate the original orbit-and-pointer artwork with System.Drawing.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$ico=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\orbit.ico"))
$sizes=16,32,48,256
$ico.Write([uint16]0);$ico.Write([uint16]1);$ico.Write([uint16]$sizes.Length)
$pos=6+16*$sizes.Length
foreach($size in ($sizes + @(44,50,150,300))) {
 $b=[Drawing.Bitmap]::new($size,$size); $g=[Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias';$g.ScaleTransform(($size/256),($size/256))
 $g.FillEllipse([Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(19,36,68)),6,6,244,244)
 $g.FillEllipse([Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(135,120,247)),55,50,127,127)
 $g.TranslateTransform(117,117);$g.RotateTransform(-27)
 $g.DrawEllipse([Drawing.Pen]::new([Drawing.Color]::Aquamarine,12),-105,-27,210,54);$g.ResetTransform()
 $g.ScaleTransform(($size/256),($size/256))
 $poly=[Drawing.Point[]]@('126,106','229,157','188,168','215,215','190,230','161,180','135,212')
 $g.FillPolygon([Drawing.Brushes]::White,$poly);$g.DrawPolygon([Drawing.Pen]::new([Drawing.Color]::MidnightBlue,5),$poly)
 $ms=[IO.MemoryStream]::new();$b.Save($ms,[Drawing.Imaging.ImageFormat]::Png);$data=$ms.ToArray()
 if($size -in $sizes){
  $ico.Write([byte]($size%256));$ico.Write([byte]($size%256));$ico.Write([uint16]0);$ico.Write([uint16]1);$ico.Write([uint16]32)
  $ico.Write([int]$data.Length);$ico.Write([int]$pos);$back=$ico.BaseStream.Position;$ico.BaseStream.Position=$pos;$ico.Write($data);$pos+=$data.Length;$ico.BaseStream.Position=$back
 }else{[IO.File]::WriteAllBytes("$PSScriptRoot\orbit$size.png",$data)}
 $ms.Dispose();$b.Dispose();$g.Dispose()
}
$ico.Dispose()
