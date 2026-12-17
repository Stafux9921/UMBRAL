"""Rótulos para ver las teclas junto a la acción sin tapar el centro de la cámara."""
from pathlib import Path

cabecera="""[Script Info]
Title: Umbral | Cómo jugar
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1080
WrapStyle: 2
ScaledBorderAndShadow: yes
YCbCr Matrix: TV.709
[V4+ Styles]
Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding
Style: UI,Arial,34,&H00DEF2FF,&H00FFFFFF,&H00000000,&H00000000,-1,0,0,0,100,100,0,0,1,0,0,7,0,0,0,1
Style: Letra,Impact,53,&H00DEF2FF,&H00FFFFFF,&H00000000,&H00000000,0,0,0,0,100,100,1,0,1,0,0,7,0,0,0,1
Style: Final,Baskerville Old Face,135,&H00DEF2FF,&H00FFFFFF,&H00000000,&H00000000,0,0,0,0,100,100,27,0,1,0,0,5,0,0,0,1

[Events]
Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text
"""
eventos=[]
papel="D7EEFF"
negro="110D0C"
rojo="3420EB"
def tiempo(f):
    t=round(f*100)
    return f"0:{t//6000:02}:{t//100%60:02}.{t%100:02}"
def texto(s,e,z,style,tags,cuerpo):
    eventos.append(f"Dialogue: {z},{tiempo(s)},{tiempo(e)},{style},,0,0,0,,{{{tags}}}{cuerpo}\n")
def tarjeta(s,e,b,t,copy,ancho=540):
    x=1850-ancho
    w=94 if len(b)<=2 else 151
    def pos(ix,iy,extra=0):
        return rf"\move({ix+130+extra},{iy-4},{ix},{iy},0,170)\fad(85,160)"
    def placa(layer,ix,iy,ww,h,color,alpha='00',delta=0):
        texto(s,e,layer,"UI",pos(ix,iy,delta)+rf"\p1\1c&H{color}&\alpha&H{alpha}&",
              f"m 14 0 l {ww} 0 {ww-14} {h} 0 {h}")
    placa(1,x-12,52,ancho+15,142,negro,'16')
    placa(2,x-18,44,ancho+28,67,rojo,'00',75)
    placa(3,x-30,39,w+13,79,papel,'00',110)
    texto(s,e,4,"Letra",pos(x-23+w//2,75,112)+rf"\an5\fs{58 if len(b)<=2 else 43}\1c&H{negro}&\fax-0.1",b)
    texto(s,e,4,"Letra",pos(x+w+4,78,90)+r"\an4\fs49\fax-0.12",t)
    texto(s,e,3,"UI",pos(x+16,153)+r"\an4\fs34",copy)
    for k in range(3):
        placa(4,1854-k*16,46,23,62,negro,"00",115)
tarjeta(.18,2.99,"E","EL CUADERNO","Ábrelo para recuperar tu primer recuerdo.",631)
tarjeta(7.91,10.48,"01","EL DESPERTAR","Cada hoja te da una habilidad.",536)
tarjeta(10.61,15.93,"CTRL","SIGILO","Agáchate para hacer menos ruido.",555)
tarjeta(16.04,19.74,"1","CURIOSIDAD","Un pulso de luz revela el rastro más cercano.",707)
def consejo(s,e,cab,uno,dos):
    texto(s,e,1,"UI",r"\an7\pos(1465,52)\p1\1c&H130E0C&\alpha&H0D&\fad(110,180)",
          "m 10 0 l 393 0 393 166 0 166")
    texto(s,e,2,"UI",r"\an7\pos(1463,52)\p1\1c&H3420EB&\fad(110,180)","m 14 0 l 389 0 375 55 0 55")
    texto(s,e,3,"Letra",r"\move(1559,80,1499,80,0,180)\an4\fs42\fax-0.11\fad(110,180)",cab)
    texto(s,e,3,"UI",r"\an4\pos(1494,160)\fs32\fad(110,180)",uno+r"\N"+dos)
consejo(20,25.44,"EL COSTE","Cada habilidad que","usas resta cordura.")
consejo(25.64,31.12,"LA RECARGA","Junto a cada tecla ves","cuánto debes esperar.")
consejo(31.34,36.93,"LA SALIDA","Reúne las seis hojas","y crea una fusión.")
tarjeta(37,41.94,"2","RESGUARDO","Durante 5 s es más difícil que te detecten.",666)
tarjeta(42,47.16,"4","ECO","Apunta lejos para desviar a la sombra.",599)
tarjeta(47.25,51.21,"5","INQUIETUD","Avanza 3,4 m de golpe para escapar.",600)
tarjeta(51.25,56.23,"6","RENCOR","Aturde por 4 s a las sombras cercanas.",626)
tarjeta(56.25,61.95,"3","CALMA","A salvo, recuperas cordura durante 5 s.",632)
tarjeta(62,65.59,"!!","TE HA VISTO","Si te alcanza, empiezas a perder cordura.",655)
tarjeta(66.95,69.94,"R","QUIEBRE","Pulsa R para volver al punto seguro.",614)
tarjeta(70.09,73.49,"75%","REINTENTO","Conservas las habilidades que despertaste.",693)
consejo(73.52,78.9,"DIRECCIÓN","La foto activa la","mesa de fusión.")
tarjeta(79.64,82.49,"E","FUSIÓN","Une dos habilidades. Conservas las dos.",644)
tarjeta(104,108.97,"7","ACECHO LÚCIDO","Rastrea sin llamar tanto la atención.",607)
tarjeta(109,113.45,"8","EMBESTIDA SOMBRÍA","Aturde y avanza 4,3 m en un solo gesto.",667)
tarjeta(113.5,118.56,"9","RESONANCIA CLARA","Revela el camino mientras recobras la calma.",718)
texto(118.72,122,1,"UI",r"\an7\pos(0,0)\p1\1c&H090706&\fad(650,0)","m 0 0 l 1920 0 1920 1080 0 1080")
texto(119.15,121.98,2,"Final",r"\an5\pos(973,490)\fad(460,600)","UMBRAL")
texto(119.38,121.98,2,"UI",r"\an5\pos(965,604)\fs28\fsp9\1c&H8378F3&\fad(400,600)","FIN DE LA DEMOSTRACIÓN")
Path("Recordings/Rotulos.ass").write_text(cabecera+"".join(eventos),encoding='utf-8-sig')
partes=[(0,"El cuaderno rojo"),(10500,"Movimiento y sigilo"),(16000,"Curiosidad y las seis hojas"),
        (37000,"Resguardo"),(42000,"Eco"),(47250,"Inquietud"),(51250,"Rencor"),(56250,"Calma"),
        (62000,"Ataque, quiebre y reintento"),(73500,"La fotografía de Dirección"),
        (82500,"Cómo fusionar en la mesa"),(104000,"Acecho Lúcido"),(109000,"Embestida Sombría"),
        (113500,"Resonancia Clara"),(122000,"")]
metas=";FFMETADATA1\ntitle=UMBRAL | Gameplay del prólogo\n"
for (s,title),(e,_) in zip(partes,partes[1:]):
    metas+=f"[CHAPTER]\nTIMEBASE=1/1000\nSTART={s}\nEND={e}\ntitle={title}\n"
Path("Recordings/Partida.ffmeta").write_text(metas,encoding="utf-8")

