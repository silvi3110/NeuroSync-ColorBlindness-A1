using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Render Pass para aplicar el efecto de corrección cromática de daltonismo.
/// Compatible con Unity URP v17 (2025).
/// 
/// Este Pass se ejecuta después del renderizado principal y aplica la transformación
/// cromática usando el shader ColorBlindnessShader.hlsl.
/// </summary>
public class ColorBlindnessPass : ScriptableRenderPass
{
    private Material colorBlindnessMaterial;
    private ColorBlindnessRendererFeature.Settings settings;
    
    private static readonly int ColorBlindnessModeProperty = Shader.PropertyToID("_ColorBlindnessMode");
    private static readonly int BrightnessMultiplierProperty = Shader.PropertyToID("_BrightnessMultiplier");
    private static readonly int SaturationMultiplierProperty = Shader.PropertyToID("_SaturationMultiplier");
    private static readonly int BlitTextureProperty = Shader.PropertyToID("_BlitTexture");
    
    /// <summary>
    /// Constructor del Pass
    /// </summary>
    public ColorBlindnessPass(ColorBlindnessRendererFeature.Settings settings)
    {
        this.settings = settings;
        renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
    }
    
    /// <summary>
    /// Configura el material del shader si aún no está creado
    /// </summary>
    public void Setup(Shader shader)
    {
        if (shader == null)
        {
            Debug.LogError("[ColorBlindnessPass] Shader no asignado!");
            return;
        }
        
        if (colorBlindnessMaterial == null || colorBlindnessMaterial.shader != shader)
        {
            colorBlindnessMaterial = CoreUtils.CreateEngineMaterial(shader);
        }
    }
    
    /// <summary>
    /// Ejecuta el render pass
    /// </summary>
    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        // Verificar que el material esté disponible
        if (colorBlindnessMaterial == null)
        {
            Debug.LogError("[ColorBlindnessPass] Material no inicializado!");
            return;
        }
        
        // Si el modo es Normal, no aplicar el efecto
        if (settings.mode == ColorModeManager.ColorBlindMode.Normal)
        {
            return;
        }
        
        // Obtener la cámara y el descriptor
        CameraData cameraData = renderingData.cameraData;
        if (cameraData.camera == null)
        {
            return;
        }
        
        // Obtener el command buffer
        CommandBuffer cmd = CommandBufferPool.Get("ColorBlindnessPass");
        
        // Configurar propiedades del shader
        cmd.SetGlobalFloat(ColorBlindnessModeProperty, (int)settings.mode);
        cmd.SetGlobalFloat(BrightnessMultiplierProperty, settings.brightness);
        cmd.SetGlobalFloat(SaturationMultiplierProperty, settings.saturation);
        
        // Obtener la textura de destino (pantalla completa)
        RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
        descriptor.depthBufferBits = 0; // No necesitamos depth buffer para post-proceso
        
        // Crear textura temporal para el blit
        int tempTextureId = Shader.PropertyToID("_ColorBlindnessTempTexture");
        cmd.GetTemporaryRT(tempTextureId, descriptor);
        
        // Hacer blit con el shader de daltonismo
        // Blit desde la textura de origen (pantalla) a la temporal usando nuestro shader
        Blit(cmd, renderingData.cameraData.renderer.cameraColorTargetHandle, tempTextureId, colorBlindnessMaterial);
        
        // Blit de vuelta a la textura de destino
        Blit(cmd, tempTextureId, renderingData.cameraData.renderer.cameraColorTargetHandle);
        
        // Liberar textura temporal
        cmd.ReleaseTemporaryRT(tempTextureId);
        
        // Ejecutar comandos
        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);
    }
    
    /// <summary>
    /// Limpia recursos cuando el pass se destruye
    /// </summary>
    public override void OnCameraCleanup(CommandBuffer cmd)
    {
        base.OnCameraCleanup(cmd);
    }
    
    /// <summary>
    /// Limpia el material cuando se destruye el pass
    /// </summary>
    public void Dispose()
    {
        if (colorBlindnessMaterial != null)
        {
            CoreUtils.Destroy(colorBlindnessMaterial);
            colorBlindnessMaterial = null;
        }
    }
}

