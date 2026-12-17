from pathlib import Path
import numpy as np
import wave
rng=np.random.default_rng(7139)
R=44100
D=40
assets=Path("Assets/Prologo/Sonidos")
def time(d): return np.arange(round(d*R))/R
def wavef(x): return np.sin(x*2*np.pi)
def filt(t,lo,hi):
    f=np.fft.rfftfreq(len(t),1/R)
    y=np.fft.irfft(np.fft.rfft(rng.normal(size=len(t)))*np.exp(-np.power(f/hi,2))*(1-np.exp(-np.power(f/lo,2))),n=len(t))
    return y/(3*y.std())
def add(buf,start,data,volume=1,side=0,rev=0):
    def put(at,signal,pan):
        begin=int(at*R)
        size=min(len(signal),len(buf)-begin)
        if size<=0:return
        sig=signal[:size]
        buf[begin:begin+size,0]+=sig*(1-pan*.77)
        buf[begin:begin+size,1]+=sig*(1+pan*.77)
    put(start,data*volume,side)
    if rev:
        for i in range(23):
            lag=.047+i*.092+rng.uniform(0,.037)
            put(start+lag,data*volume*rev*np.exp(-lag*1.84)*rng.choice([1,-1])*.51,rng.uniform(-1,1))
def save(path,data):
    with wave.open(str(path),'wb') as w:
        w.setparams((2,2,R,len(data),'NONE','none'))
        w.writeframes((np.clip(data,-1,1)*32767).astype('<i2').tobytes())
def read(name,pitch=1):
    with wave.open(str(assets/(name+'.wav')),'rb') as w:
        a=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').astype(float)/32768
        if w.getnchannels()>1:a=a.reshape(-1,w.getnchannels()).mean(1)
        return np.interp(np.arange(0,len(a),w.getframerate()*pitch/R),np.arange(len(a)),a)
def heart():
    b=np.zeros((R,2));t=time(.34)
    for start,h,v in [(0,69,.66),(.245,78,.38)]:
        a=(wavef(h*t-40*t*t)+.44*wavef(h*1.7*t-32*t*t)+filt(t,75,194)*1.25)*np.exp(-t*17)*np.minimum(1,t*50)
        add(b,start,a,v,0,.18)
    return b
def breath(d,f):
    t=time(d)
    return (.55*filt(t,300,920)+.27*filt(t,1200,3300)+.44*filt(t,115,510))*np.sin(t*np.pi/d)**1.8*(.9+.1*wavef(t*f))
def impact(f=65):
    t=time(3.4)
    return ((wavef(f*t+4.3*(1-np.exp(-21*t)))+.3*wavef(f*2.04*t)+.61*filt(t,110,330))*np.exp(-t*2.67)+filt(t,200,5200)*np.exp(-t*26)) * np.minimum(1,t*220)
def mech():
    t=time(1.24)
    x=210*t+20*t*t+.072*wavef(t*8)+.016*wavef(t*43)
    return (.43*wavef(x)+.18*wavef(3.07*x)+.12*wavef(x*5.8)+filt(t,110,1510))*(.67+.26*wavef(t*12)+.12*wavef(t*23))*np.sin(np.pi*t/1.24)**1.5
def inicio():
    b=np.zeros((round(11.5*R),2))
    for start,d,g in [(.08,1.66,.42),(2.13,1.8,.41),(4.67,1.14,.49),(6.24,1.77,.37),(8.28,1.02,.42),(9.65,1.79,.37)]:
        add(b,start,breath(d,5),g,-.12,.15)
    for start in [.13,1.3,2.48,3.64,4.71,5.71,6.67,7.53,8.41,9.54,10.6]:
        add(b,start,heart().mean(1),.43)
    add(b,3.61,read('Campana',.73),.27,.38,.95)
    add(b,6.82,read('Paso',.6),.47,.87,.9)
    add(b,7.91,impact(80),.26,0,.55)
    add(b,8.38,mech(),.42,-.22,.73)
    add(b,9.41,impact(98),.26,.19,.7)
    return b
def tecla(h):
    t=time(5)
    return (wavef(h*t)+.5*wavef(h*1.004*t)+.42*wavef(h*2.013*t)*np.exp(-t*1.95)+.28*wavef(h*3.97*t)*np.exp(-t*2.37)+.08*wavef(h*6.755*t)*np.exp(-t*5))*np.exp(-1.07*t)*np.minimum(1,t*148)
def banda():
    b=np.zeros((R*D,2))
    b[:len(despertar)]=despertar
    t=time(35)
    des=np.interp(t,[0,1,7,10,12,15,18,24,30,32,32.24,33,34.5,35],[0,.19,.33,.39,.18,.46,.39,.67,1,1,0,0,.42,0])
    for h,g,lado in [(36.71,.115,-.25),(55.3,.08,.65),(73.9,.051,.12),(110.53,.06,-.7),(146.83,.045,.5)]:
        add(b,0,(wavef(h*t+.088*wavef(t*.47))+.44*wavef(h*1.011*t))*des,g,lado)
    for pan in [-.9,.9]:
        add(b,0,filt(t,61,290)*des,.22,pan)
        add(b,0,filt(t,321,2000)*des,.048,pan)
    for pos,h,g in [(5.16,587.33,.045),(7.11,554.36,.051),(10.41,440,.11),(11.76,349.22,.11),(13.5,329.63,.086),(15.16,293.66,.087),(18.34,587,.067),(20.35,583,.074),(21.89,440,.059),(24.19,220,.08),(25.9,207.6,.073),(28.32,146.8,.112),(31.36,138.6,.16),(34.86,293.66,.065),(36.05,440,.043)]:
        add(b,pos,tecla(h),g,.35*wavef(pos),.85)
    for start,h,g in [(9.98,51,.3),(14.01,46,.48),(18.02,39,.5),(22.49,53,.43),(25.99,45,.39),(28.49,56,.49),(30.97,40,.6),(33.02,43,.64),(34.5,37,.5)]:
        add(b,start,impact(h),g,0,.55)
    for start in [16.72,17.41,19.24,19.88,20.53,21.17,21.81,23.86,24.23,24.6,25,27.12,27.45,27.78,28.11,28.42,28.74,29,29.24,29.46,29.66,29.85,30.01]:
        add(b,start,read("Paso",.56 if start<22.5 else .98),.62,.6*wavef(.18*start),.8)
    for start,d,g in [(12.4,1.6,.33),(16,2,.32),(20.1,2.4,.42),(23,3,.38),(26,2.5,.37),(28.49,3.45,.53),(32.94,1.49,.42)]:
        t=time(d)
        add(b,start,(filt(t,70,1444)*.71+.21*wavef(133*t+12*t*t)+.21*wavef(202*t+19*t*t)+.16*wavef(301*t+29*t*t))*(t/d)**2.9,g,.36*wavef(start),.2)
    add(b,11.75,read("Campana",.9),.42,.2,1.1)
    add(b,22.5,mech(),.28,-.49,.73)
    add(b,24.94,breath(1.91,7),.48,.5)
    add(b,30.94,read("Campana",.5),.49,0,.7)
    add(b,20.93,read("Garganta"),.66,-.06,.55)
    add(b,24.16,read("Aullido"),.54,.24,.47)
    add(b,31,read("Garganta",.78),.84,-.14,.73)
    add(b,33,read("Aullido",.84),.67,.04,.68)
    add(b,35.63,read('VozFinal'),1.42,.04,.3)
    add(b,38.53,read('Paso',.67),.5,-.11,.6)
    b *= np.interp(time(D),[0,.08,31.98,32.13,32.99,33,38.67,39.96,40],[0,1,1,0,0,1,1,0,0])[:,None]
    return .96*np.tanh(b*1.38)
def garganta(f):
    b=np.zeros((R*3,2))
    t=time(2.2)
    x=f*(.77*t+.155*np.sin(t*3.12))+.066*wavef(t*11)+.019*wavef(35*t)
    voz=sum(wavef(x*k)*np.exp(-k*.137) for k in range(1,19))
    aire=filt(t,330,2250)*(.74+.26*wavef(x*2.05))
    onda=np.tanh(voz*.78+aire*1.42)*(.71+.29*wavef(t*9+.19*wavef(3.7*t)))
    env=np.interp(t,[0,.075,.25,.34,.59,1,1.7,2.2],[0,.38,.68,.21,.82,.65,.2,0])
    add(b,.08,onda*env,.71,0,.68)
    add(b,.01,impact(f*.78),.48,0,.4)
    for j in [0,.072,.132,.441]:
        add(b,j,read("Paso",2.5+j*4),.77)
    return np.tanh(b*.92)

if __name__=="__main__":
    import sys
    if "--sombras" in sys.argv:
        save(assets/"Garganta.wav",garganta(59))
        save(assets/"Aullido.wav",garganta(131))
    else:
        despertar=inicio()
        save("Recordings/Banda.wav",banda())
