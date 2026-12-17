using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(200)]
public sealed class ReflejoUmbral : MonoBehaviour
{
    Camera vista, espejo;
    RenderTexture mapa;
    void OnEnable()
    {
        vista = GetComponent<Camera>();
        espejo = new GameObject("Reflejo de las baldosas").AddComponent<Camera>();
        espejo.enabled = false;
        var datos = espejo.GetUniversalAdditionalCameraData();
        datos.renderShadows = false;
        datos.requiresColorOption = CameraOverrideOption.Off;
        datos.requiresDepthOption = CameraOverrideOption.Off;
    }

    void LateUpdate() => Reflejar();
    public void Reflejar()
    {
        int alto=384, ancho=Mathf.RoundToInt(alto*vista.aspect);
        if(!mapa || mapa.width!=ancho)
        {
            if(mapa) { espejo.targetTexture=null; mapa.Release(); Destroy(mapa); }
            mapa = new RenderTexture(ancho,alto,24,RenderTextureFormat.DefaultHDR)
            { useMipMap=true, autoGenerateMips=true, filterMode=FilterMode.Trilinear, wrapMode=TextureWrapMode.Clamp };
            espejo.targetTexture=mapa;
        }
        var p = transform.position;
        espejo.transform.SetPositionAndRotation(new Vector3(p.x,.004f-p.y,p.z),
            Quaternion.LookRotation(Vector3.Reflect(transform.forward,Vector3.up),
                                    Vector3.Reflect(transform.up,Vector3.up)));
        espejo.clearFlags=CameraClearFlags.SolidColor;
        espejo.backgroundColor=RenderSettings.fogColor;
        espejo.fieldOfView=vista.fieldOfView;
        espejo.aspect=vista.aspect;
        espejo.nearClipPlane=.04f;
        espejo.farClipPlane=42;
        espejo.cullingMask=vista.cullingMask & ~(1<<4);
        espejo.Render();
        Shader.SetGlobalTexture("_EspejoUmbral",mapa);
        Shader.SetGlobalMatrix("_ProyeccionUmbral",espejo.projectionMatrix*espejo.worldToCameraMatrix);
    }

    void OnDisable()
    {
        if(espejo){ espejo.targetTexture=null; Destroy(espejo.gameObject); }
        if(mapa){ mapa.Release(); Destroy(mapa); }
    }
}
