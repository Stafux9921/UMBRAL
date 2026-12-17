param([string]$FFmpeg = "ffmpeg", [string]$Python = "python")
$ErrorActionPreference = "Stop"
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $frames = Get-ChildItem -LiteralPath "Recordings/Umbral" -Filter "*.jpg" -File
    if ($frames.Count -ne 960) { throw "Faltan fotogramas del rodaje." }
    & $Python AgentScripts/Sonido.py
    if ($LASTEXITCODE -ne 0) { throw "No se pudo generar el audio." }
    & $FFmpeg -hide_banner -loglevel warning -nostats -framerate 24 -i "Recordings/Umbral/%04d.jpg" -i "Recordings/Banda.wav" -vf "scale=out_color_matrix=bt709:in_range=full:out_range=tv,format=yuv420p,eq=gamma=1.08:saturation=0.93,drawbox=0:0:iw:62:black:t=fill,drawbox=0:ih-62:iw:62:black:t=fill,drawbox=0:0:iw:ih:black@0.54:t=fill:enable='gte(t,34.5)',ass=AgentScripts/Titulos.ass,fade=t=out:st=38.8:d=1.15" -af "volume=-1.7dB" -c:v libx264 -threads 6 -preset fast -crf 16 -pix_fmt yuv420p -colorspace bt709 -color_primaries bt709 -color_trc bt709 -c:a aac -b:a 224k -ar 48000 -metadata title="UMBRAL | Tráiler del prólogo" -movflags +faststart -t 40 -n "Recordings/Umbral-Trailer.mp4"
    if ($LASTEXITCODE -ne 0) { throw "No se pudo escribir el vídeo. Comprueba la ruta y si ya existe el archivo." }
} finally {
    Pop-Location
}
