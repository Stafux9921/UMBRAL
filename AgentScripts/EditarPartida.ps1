param([string]$FFmpeg='ffmpeg',[string]$Python='python',[string]$Salida='Recordings/Umbral-Gameplay.mp4')
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    if((Get-ChildItem 'Recordings/Partida' -Filter '*.jpg' -File).Count -ne 2928){ throw "Se necesitan 2928 fotogramas." }
    & $Python -B AgentScripts/RotulosPartida.py
    if($LASTEXITCODE -ne 0){throw "Faltan los títulos."}
    & $Python -B AgentScripts/MezclaPartida.py
    if($LASTEXITCODE -ne 0){throw "Fallo al mezclar el audio."}
    & $FFmpeg -hide_banner -v warning -nostats -framerate 24 -i "Recordings/Partida/%04d.jpg" -i "Recordings/Partida.wav" -f ffmetadata -i Recordings/Partida.ffmeta -map 0:v -map 1:a -map_metadata 2 -map_chapters 2 -vf "scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p,eq=gamma=1.065,ass=Recordings/Rotulos.ass,fade=in:st=0:d=0.26" -c:v libx264 -preset fast -threads 6 -crf 16 -g 48 -colorspace bt709 -color_primaries bt709 -color_trc bt709 -af "volume=-1.6dB" -c:a aac -b:a 224k -ar 48000 -movflags +faststart -t 122 -n $Salida
    if($LASTEXITCODE -ne 0){throw "Fallo de codificación. Elige una ruta de salida libre."}
} finally {Pop-Location}
