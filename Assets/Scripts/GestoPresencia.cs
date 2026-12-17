using UnityEngine;

// Los volúmenes de cada miembro están modelados en coordenadas de la silueta.
// Los pivotes conservan esa pose base y se articulan en espacio local.
public sealed class GestoPresencia
{
    readonly Transform torso, cara, raiz, mandibula;
    readonly Transform[] brazos = new Transform[2], manos = new Transform[2],
        piernas = new Transform[2], zapatos = new Transform[2], faldones = new Transform[2];
    readonly Quaternion baseCara;
    readonly bool grande;
    readonly float zancada;
    readonly AudioSource pasos;
    Vector3 anterior;
    float fase, marcha, alerta;

    public GestoPresencia(Transform cuerpo, AudioSource audio)
    {
        raiz = cuerpo;
        anterior = cuerpo.position;
        pasos = audio;
        grande = cuerpo.Find("Capucha encorvada");
        zancada = grande ? 1.72f : 1.26f;
        torso = Eje(cuerpo,"Columna",new(0,1.13f,0));
        for (int i=0; i<2; i++)
        {
            int s = i*2-1;
            string lado = i==0 ? " izq" : " der";
            piernas[i] = Eje(cuerpo,"Cadera"+lado,new(s*(grande?.22f:.12f),grande?1.19f:1.04f,0));
            zapatos[i] = Eje(cuerpo,"Tobillo"+lado,new(s*(grande?.28f:.117f),.15f,.06f));
            brazos[i] = Eje(cuerpo,"Húmero"+lado,new(s*(grande?.71f:.23f),grande?2.11f:1.91f,-.075f));
            manos[i] = Eje(cuerpo,"Muñeca"+lado,new(s*(grande?.86f:.31f), (grande?.81f:.72f)+(i==0?0:.06f),grande?.24f:.13f));
            faldones[i] = Eje(cuerpo,"Dobladillo"+lado,new(0,1.22f,.16f));
        }
        cara = cuerpo.Find(grande?"Capucha encorvada":"Rostro inclinado");
        baseCara = cara.localRotation;
        mandibula = cara.Find("Mandíbula");
        for (int j=cuerpo.childCount-1;j>=0;j--)
        {
            var h=cuerpo.GetChild(j);
            if (h!=cara && !h.TryGetComponent<MeshFilter>(out _)) continue;
            string n=h.name;
            int i = n.Contains("izquierd") ? 0:1;
            Transform padre = n.StartsWith("Muslo")||n.StartsWith("Pantalón") ? piernas[i] :
                n.StartsWith("Zapato")||n.StartsWith("Bota") ? zapatos[i] :
                n.StartsWith("Manga")||n.StartsWith("Brazo")||n.StartsWith("Puño") ? brazos[i] :
                n.StartsWith("Dedos") ? manos[i] : n.StartsWith("Faldón") ? faldones[i] : torso;
            h.SetParent(padre,true);
        }
        for (int i=0;i<2;i++)
        {
            zapatos[i].SetParent(piernas[i],true);
            manos[i].SetParent(brazos[i],true);
            brazos[i].SetParent(torso,true);
            faldones[i].SetParent(torso,true);
        }
    }

    static Transform Eje(Transform padre,string nombre,Vector3 p)
    {
        var pivote=new GameObject(nombre).transform;
        pivote.SetParent(padre,false);
        pivote.localPosition=p;
        return pivote;
    }

    public void Avanzar(bool atacando,bool aturdida)
    {
        float dt=Time.deltaTime;
        Vector3 actual=raiz.parent.position;
        float metros=Vector3.Distance(actual,anterior);
        anterior=actual;
        if(metros>.5f) metros=0;
        marcha=Mathf.MoveTowards(marcha,metros>.0001f?1:0,dt*5);
        alerta=Mathf.MoveTowards(alerta,atacando?1:0,dt*3);
        float nueva=fase+metros/zancada;
        if(pasos && Mathf.FloorToInt(nueva*2)!=Mathf.FloorToInt(fase*2)) pasos.Play();
        fase=nueva%1;
        Posar(Time.time,fase,marcha,alerta,aturdida?1:0);
    }

    public void Posar(float t,float ciclo,float andar,float acecho,float dolor=0)
    {
        float onda = Mathf.Cos(ciclo*Mathf.PI*2)*andar;
        float respirar = Mathf.Sin(t*(grande?1.8f:2.52f));
        float tic = Mathf.Pow(Mathf.Max(0,Mathf.Cos(t*1.82f)),18);
        float vaiven = Mathf.Sin(ciclo*Mathf.PI*2)*andar;
        torso.localRotation = Quaternion.Euler(acecho*5+respirar*1.4f+dolor*12,onda*6,vaiven*(grande?3:1.2f));
        torso.localPosition = new Vector3(vaiven*.026f,1.13f+respirar*.016f-.035f*onda*onda,0);
        // Breve inmovilidad entre espasmos. La mirada se fija cuando detecta al jugador.
        float sacudida = Mathf.Sin(59*t)*tic;
        cara.localRotation = baseCara * Quaternion.Euler(-respirar*3+acecho*7+dolor*22+tic*7,
            (1-acecho)*Mathf.Sin(t*.92f)*14+sacudida*6,(grande?4:12)*respirar-(grande?13:32)*tic-acecho*11);
        if (mandibula)
            mandibula.localRotation=Quaternion.Euler(3+acecho*(grande?24:34)+respirar*3+tic*13+sacudida*4,0,sacudida*6);
        for(int i=0;i<2;i++)
        {
            float lado=i*2-1;
            float paso=Mathf.Repeat(ciclo+.5f*i,1);
            float apoyo=paso<.5f ? 1-paso*4 : -Mathf.Cos((paso-.5f)*2*Mathf.PI);
            float alza=paso<.5f ? 0 : Mathf.Sin((paso-.5f)*2*Mathf.PI)*andar;
            float radio=grande?1.04f:.89f;
            float angulo=Mathf.Asin(apoyo*andar*zancada*.25f/radio);
            float y=radio*(1-Mathf.Cos(angulo));
            piernas[i].localPosition=new(lado*(grande?.22f:.12f),(grande?1.19f:1.04f)-y+.115f*alza,0);
            piernas[i].localRotation=Quaternion.Euler(-angulo*Mathf.Rad2Deg,0,0);
            zapatos[i].localRotation=Quaternion.Euler(angulo*Mathf.Rad2Deg+alza*12,0,0);
            brazos[i].localRotation=Quaternion.Euler(apoyo*andar*(grande?13:9)-acecho*(i==0?31:13)+respirar*2,0,lado*(1+acecho*5));
            manos[i].localRotation=Quaternion.Euler(7*respirar+acecho*12,6*vaiven,lado*7*tic);
            faldones[i].localRotation=Quaternion.Euler(-Mathf.Max(0,apoyo)*andar*14,0,lado*andar*2);
        }
    }
}
