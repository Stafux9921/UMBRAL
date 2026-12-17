"""Sonorización del montaje. Ejecutar desde la raíz de Eva-02-main."""
from Sonido import (np, Path, R, read, time, wavef, filt, save, add, tecla, impact,
                    breath, rng, heart)
import re
duracion=122
carpeta=Path("Recordings/Partida")
b=np.zeros((R*duracion,2))
def golpe(s,f,v,pan=0):
    add(b,s,impact(f),v,pan,.55)
def cola(s,d,v,pan=0):
    t=time(d)
    x=filt(t,180,3100)*np.minimum(1,t*60)*np.sin(np.pi*t/d)**2
    add(b,s,x,v,pan,.35)
def recorte(s,n=0):
    t=time(.19)
    add(b,s,(filt(t,780,5900)*.42+wavef((185+n*17)*t-220*t*t)*.5)*np.exp(-t*28),.28,n*.1,.3)
    add(b,s+.029,read("Paso",2.1+n/7),.25,.2,.12)
def nota(s,f,g=.09,pan=0):
    add(b,s,tecla(f),g,pan,.55)
def paso(s,fin,periodo,v,pan=0):
    for j,t in enumerate(np.arange(s,fin,periodo)):
        side=(-1)**j
        add(b,t,read("Paso",.85+side*.075+rng.uniform(-.04,.04)),v,pan+side*.14,.4)
        golpe(t,83+rng.uniform(-4,4),v*.2)
def pulso(s,fin,periodo,v):
    h=heart().mean(1)
    for t in np.arange(s,fin,periodo):add(b,t,h,v)
def barrido(s):
    cola(s-.29,.43,.36,.31)
    golpe(s,52,.36)
    recorte(s,.5)
# La misma secuencia aleatoria de recuerdos que se ve en la partida.
lineas=(carpeta/"partida.txt").read_text(encoding="utf-8-sig").splitlines()
orden=[]
for linea in lineas:
    marcas=re.search(r' ([1-]{9}) ',linea)
    if marcas:
        for k,x in enumerate(marcas[1][:6]):
            if x=="1" and k not in orden:orden.append(k)
muerte=next(float(z.split()[1].replace(',','.')) for z in lineas if z.startswith("QUIEBRE"))
assert len(orden)==6 and "111111111" in lineas[-1]
# Aire de la escuela, osciladores ligeramente desafinados y un ruido de luminaria a 100 Hz.
for s,d,v in [(0,muerte,.78),(70,12.5,.64),(103.4,18.6,.86)]:
    t=time(d)
    env=np.minimum(1,t*1.25)*np.minimum(1,(d-t)*2.5)*v
    for f,pan in [(42.05,-.3),(62.6,.6),(84.4,-.65),(100,.5)]:
        capa=wavef(f*t+.11*wavef(.32*t))+.31*wavef(1.006*f*t)
        add(b,s,capa*env*(.87+.13*wavef(.18*t)),.042,pan)
    for z in range(0,int(d),4):
        u=time(5)
        add(b,s+z,filt(u,89,910)*np.sin(np.pi*u/5)**2,.035,(-1)**(z//4)*.7)
for s,v in [(0,.25),(9,.22),(13.42,.26),(36.7,.32),(47.3,.31),(58,.24),(62.3,.34),(70,.42),(104,.32),(111.23,.34),(117,.3)]:
    add(b,s,breath(1.84,4),v,-.17,.2)
for s,h in [(0,246.94),(1.55,261.63),(5.9,164.81),(8.14,123.47),(10.61,329.63),(14,87.31),
            (17.34,246.94),(38.21,116.54),(43.82,110),(49.66,164.81),(57,329.63),(58.1,246.94),
            (60.65,174.61),(71.12,220),(74.12,110),(76.8,220),(79.65,329.63),(80.79,440),
            (106,116.54),(111.01,82.4),(114.06,246.94),(115.17,329.63),(117.8,523.25),(119.14,493.88)]:
    nota(s,h,.093,rng.uniform(-.65,.65))
for s,k in zip([3,19.75,24.25,27.75,31.25,34.75,74.75],orden+[6]):
    recorte(s);cola(s,.52,.21)
    add(b,s+.04,read("Memoria"+str(k)),.6,0,.38)
    nota(s+.19,123.47*2**(k/12),.07)
for s in [7.75,16.55,43,79.5,104.17,114,118.8]:
    add(b,s,read("Campana",.94 if s!=118.8 else .63),.32,.55 if s==43 else .15,.71)
for s,e,p,v in [(10.65,12.1,.45,.46),(12.17,14.5,.64,.19),(14.6,15.5,.39,.51),
                (17.89,18.3,.45,.31),(38.2,40.58,.64,.16),(44.45,47.2,.71,.23),
                (47.5,48.21,.39,.47),(49.19,50.33,.4,.52),(53.47,55.4,.56,.23),
                (63.31,64.07,.71,.26),(70.88,73.43,.29,.69),(105.2,106.49,.72,.16),
                (115,118.4,.45,.47)]:paso(s,e,p,v)
for s in [37.15,43,48.55,52.75,56.85,104.17,110.25,114]:
    barrido(s)
for s,k in [(37.15,1),(48.55,4),(52.75,5),(56.85,2),(104.17,0),(110.25,1),(114,2)]:
    add(b,s,read("Memoria"+str(k)),.33)
for s in [48.55,110.25]:
    cola(s-.16,.65,.49,-.54);golpe(s+.13,88,.57,.39)
for s,e,periodo,g in [(0,3,1.1,.25),(12.6,16,1,.29),(37,47,.91,.45),(51,56,.68,.62),
                       (62,muerte-.5,.51,.89),(104,109,.68,.43),(109,113.5,.54,.64),(114,119,.96,.3)]:
    pulso(s,e,periodo,g)
for s,e in [(38,41.6),(43.35,47.2),(51.75,52.68),(62.78,65.13),(104.82,107.88),(109.69,110.27)]:
    for ix,t in enumerate(np.arange(s,e,.45)):
        add(b,t,read("Paso",.61),.53+.11*(ix%2),.44*np.sin(t*1.5),.6)
        golpe(t,64,.12)
for s,name,vol in [(42.4,"Garganta",.31),(51.65,"Garganta",.53),(62.36,"Aullido",.6),(109.38,"Aullido",.39)]:
    add(b,s,read(name),vol,-.1,.36)
add(b,muerte-1.18,read("Garganta",.88),.5,.14,.18)
cola(muerte-1.38,1.48,.47)
golpe(muerte,41,.89)
# Corte de pulso, tinnitus breve y regreso al punto seguro.
b[int((muerte+.18)*R):int(70*R)]*=.017
t=time(3.31)
add(b,muerte+.19,wavef(1830*t+wavef(1.7*t))*.068*np.exp(-t*1.25),1,-.16)
pulso(muerte+.91,69.8,1.16,.34)
barrido(70);recorte(70)
# Compás propio para el escritorio. Bajo sincopado y golpes de papel.
for m in range(10):
    base=82.5+2*m
    f=[55,58.27,55,49,41.2,46.25,55,65.41,58.27,55][m]
    for q,ratio in [(0,1),(.375,2),(.75,1),(1.49,1.498),(1.75,2)]:
        t=time(.39)
        bajo=np.tanh(1.23*wavef(f*ratio*t)+.3*wavef(2.01*f*ratio*t))
        add(b,base+q,bajo*np.minimum(1,t*140)*np.exp(-t*8),.142)
    for q in [0,.75,1.26]:golpe(base+q,55,.23)
    for q in [.5,1.5]:
        t=time(.25)
        add(b,base+q,(filt(t,510,7800)+.45*wavef(195*t))*np.exp(-t*19),.17,-.16,.18)
    for k in range(8):
        t=time(.087)
        add(b,base+.25*k+.017*(k%2),filt(t,6200,14600)*np.exp(-t*56),.086,.41)
    for r in [2,3,4.74]:nota(base+.26,r*f,.049,.32)
for s in [82.5,92.5,98]:barrido(s)
for s,k in [(85,0),(87.5,1),(93.25,4),(94.25,5),(98.75,2),(99.75,3)]:
    recorte(s,k);add(b,s,read("Memoria"+str(k)),.51)
for s in [90.25,96,101.5]:
    barrido(s);golpe(s,78,.66)
    add(b,s,read("Campana"),.48,0,.66)
    add(b,s,read("Memoria6"),.5)
    for i,f in enumerate([220,329.63,415.31,493.88]):nota(s+i*.053,f,.125)
golpe(119.2,44,.54)
b*=np.interp(time(duracion),[0,.41,119.8,121.95,122],[0,1,1,0,0])[:,None]
save("Recordings/Partida.wav",.96*np.tanh(b*1.57))

