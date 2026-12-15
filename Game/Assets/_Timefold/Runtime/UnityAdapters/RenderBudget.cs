using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace Timefold {
// URP assets are shared project data. Keep runtime overrides on a disposable copy.
public sealed class RenderBudget:MonoBehaviour {
    UniversalRenderPipelineAsset source,working;
    int applied=-1;
    public void Select(int quality,Camera camera){
        if(applied==quality)return;
        Restore();
        QualitySettings.SetQualityLevel(quality==2?QualitySettings.names.Length-1:0,true);
        bool constrained=Application.isMobilePlatform || SystemInfo.graphicsMemorySize<=4096;
        source=QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
        if(source){
            working=Instantiate(source);
            working.name="Station quality "+quality;
            working.renderScale=Mathf.Clamp((quality==0?720f:quality==1?900f:1080f)/Mathf.Max(1,Screen.height),.5f,1f);
            working.shadowDistance=quality==0?16:quality==1?20:constrained?22:32;
            working.shadowCascadeCount=quality==0?1:2;
            working.msaaSampleCount=quality==0||constrained?1:2;
            working.mainLightShadowmapResolution=quality==0?1024:quality==1||constrained?2048:4096;
            working.supportsCameraOpaqueTexture=false;
            working.supportsCameraDepthTexture=false;
            QualitySettings.renderPipeline=working;
        }
        QualitySettings.lodBias=quality==0?.57f:quality==1?.82f:constrained?.88f:1;
        camera.GetUniversalAdditionalCameraData().renderPostProcessing=quality!=0;
        Shader.SetGlobalFloat("_ShowBeams",quality==0?0:1);
        applied=quality;
    }
    void Restore(){
        if(!working)return;
        if(QualitySettings.renderPipeline==working)QualitySettings.renderPipeline=source;
        Destroy(working);
    }
    void OnDestroy()=>Restore();
}
}
