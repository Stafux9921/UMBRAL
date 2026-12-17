"""Mezcla las pisadas de la toma derecha a partir de los apoyos del esqueleto."""
from Sonido import (np,Path,read,time,wavef,add,save,impact,heart,R,filt)
dir=Path("Recordings")
x=np.loadtxt(dir/"Actual/movimiento.csv",delimiter=",",skiprows=1)
assert len(x)==1200
b=np.zeros((20*R,2))
t=time(20)
add(b,0,.44*wavef(61.73*t+.02*wavef(.17*t))+wavef(41.21*t)+.38*wavef(82.64*t),.056)
for pan in [-.6,.6]:add(b,0,filt(t,96,875),.043,pan)
for k in range(2):
    y=x[:,5+3*k]
    for j in np.nonzero((y[1:]<=.1261)&(y[:-1]>.1261))[0]+1:
        if j in (480,840) or np.max(y[max(0,j-22):j])<.168: continue
        s=j/60
        grave=s<8 or s>=14
        z=(.72 if grave else 1.15)*(.958+k*.06+(s>14)*.13)
        add(b,s,read('Paso',z),.51 if grave else .36,.16*(2*k-1),.37)
        add(b,s,impact(68 if grave else 91),.085 if grave else .038,.1*(2*k-1),.31)
add(b,11,read('Campana'),.26,.36,.68)
add(b,np.nonzero(x[:,10]>0)[0][0]/60,read("Garganta"),.56,0,.43)
add(b,17.5,impact(48),.44,0,.29)
add(b,17.5,read("Memoria5"),.31,-.35,.46)
for k in [14.6,15.45,16.27,16.9,17.55,18.16,18.86,19.51]:add(b,k,heart().mean(1),.55)
env=np.interp(t,[0,.27,19.55,20],[0,1,1,0])[:,None]
save(dir/"Pasos.wav",np.tanh(b*1.56)*env*.86)

c="""[Script Info]
Title: Umbral
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1080
ScaledBorderAndShadow: yes
YCbCr Matrix: TV.709
[V4+ Styles]
Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding
Style: Letra,Impact,40,&H00DEF2FF,&H00FFFFFF,&H00000000,&H00000000,0,0,0,0,100,100,2,0,1,0,0,5,0,0,0,1
Style: Texto,Arial,28,&H00DEF2FF,&H00FFFFFF,&H00000000,&H00000000,-1,0,0,0,100,100,2,0,1,0,0,5,0,0,0,1
[Events]
Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text
"""
def texto(s,e,tags,tipo,txt):
    global c
    c+=f"Dialogue: 1,0:00:{s:05.2f},0:00:{e:05.2f},{tipo},,0,0,0,,{{{tags}}}{txt}\n"
for n,p in enumerate([58,1018]):
    color='2F2827' if n==0 else '3020E1'
    texto(0,20,rf"\an7\pos({p},45)\p1\c&H{color}&","Texto","m 18 0 l 206 0 188 60 0 60")
    texto(0,20,rf"\pos({p+101},75)\fax-0.11","Letra","AHORA" if n else "ANTES")
for s,e,titulo in [(0,8,'VIGILANTE    /    PATRULLA Y GIRO'),(8,14,'INSPECTORÍA    /    DISTRACCIÓN'),(14,17.5,'VIGILANTE    /    EMBESTIDA'),(17.5,20,'VIGILANTE    /    ATURDIMIENTO')]:
    texto(s,e,r"\an7\pos(620,982)\p1\c&H100B0D&\alpha&H19&\fad(115,120)","Texto","m 15 0 l 679 0 664 60 0 60")
    texto(s,e,r"\pos(960,1012)\fad(125,135)","Texto",titulo)
(dir/"Apoyos.ass").write_text(c,encoding='utf-8-sig')

