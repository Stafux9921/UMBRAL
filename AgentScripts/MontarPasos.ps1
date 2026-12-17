param([string]$FFmpeg='ffmpeg',[string]$Python='python',[string]$Salida='Recordings/Umbral-Movimiento.mp4')
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    foreach($carpeta in @('Anterior','Actual')){
        if((Get-ChildItem "Recordings/$carpeta" -Filter '*.jpg' -File).Count -ne 1200){throw "Faltan fotogramas en $carpeta."}
    }
    & $Python -B AgentScripts/CompararPasos.py
    if($LASTEXITCODE -ne 0){throw "No se pudo generar la mezcla."}
    # El pilar tapa los pies al final de la segunda toma. Cortar ese tramo de ambos lados.
    $filtro="[0:v][1:v]hstack=inputs=2,scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p,eq=gamma=1.129:saturation=1.045,drawbox=x=958:y=0:w=4:h=ih:color=0xC3B5A1@0.65:t=fill,ass=Recordings/Apoyos.ass,select='lt(n,768)+gte(n,840)',setpts=N/(60*TB),fade=in:d=0.23,fade=out:st=18.4:d=0.4[v];[2:a]asplit=2[inicio][fin];[inicio]atrim=end=12.8,afade=out:st=12.76:d=0.04[a];[fin]atrim=start=14,asetpts=PTS-STARTPTS,afade=in:st=0:d=0.04[b];[a][b]concat=n=2:v=0:a=1[audio]"
    & $FFmpeg -hide_banner -v warning -nostats -framerate 60 -i 'Recordings/Anterior/%04d.jpg' -framerate 60 -i 'Recordings/Actual/%04d.jpg' -i Recordings/Pasos.wav -filter_complex $filtro -map '[v]' -map '[audio]' -c:v libx264 -pix_fmt yuv420p -crf 16 -preset fast -threads 6 -g 120 -colorspace bt709 -color_primaries bt709 -color_trc bt709 -c:a aac -ar 48000 -b:a 224k -movflags +faststart -metadata title="UMBRAL | Movimiento de las sombras" -n $Salida
    if($LASTEXITCODE -ne 0){throw "Comprueba la ruta del MP4."}
} finally { Pop-Location }
