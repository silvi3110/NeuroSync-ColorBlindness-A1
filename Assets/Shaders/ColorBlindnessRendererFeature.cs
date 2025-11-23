using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Renderer Feature para Unity URP v17 que agrega el efecto de corrección cromática de daltonismo.
/// 
/// INSTRUCCIONES DE CONFIGURACIÓN:
/// 1. En el URP Asset (Universal Renderer), agrega este Renderer Feature
/// 2. Asigna el shader "ColorBlindnessShader" en el campo "Shader"
/// 3. El ColorModeManager controlará automáticamente los parámetros
/// 
/// Este Renderer Feature aplica el efecto como post-proceso después del renderizado principal.
/// </summary>
[System.Serializable]
public class ColorBlindnessRendererFeature : ScriptableRendererFeature
{
    [System.Serializable]
    public class Settings
    {
        [Header("Shader")]
        [Tooltip("Shader HLSL que contiene el código de corrección cromática")]
        public Shader shader;
        
        [Header("Configuración de Modo")]
        [Tooltip("Modo de daltonismo activo")]
        public ColorModeManager.ColorBlindMode mode = ColorModeManager.ColorBlindMode.Normal;
        
        [Header("Ajustes WCAG 2.1 AA")]
        [Range(0.5f, 2.0f)]
        [Tooltip("Multiplicador de brillo para mantener contraste ≥ 4.5:1")]
        public float brightness = 1.0f;
        
        [Range(0.5f, 2.0f)]
        [Tooltip("Multiplicador de saturación para mantener contraste perceptual")]
        public float saturation = 1.0f;
    }
    
    [SerializeField]
    private Settings settings = new Settings();
    
    private ColorBlindnessPass colorBlindnessPass;
    
    /// <summary>
    /// Inicializa el Renderer Feature
    /// </summary>
    public override void Create()
    {
        colorBlindnessPass = new ColorBlindnessPass(settings);
        
        // Si el shader no está asignado, intentar cargarlo automáticamente
        if (settings.shader == null)
        {
            settings.shader = Shader.Find("Universal Render Pipeline/ColorBlindness");
            if (settings.shader == null)
            {
                Debug.LogWarning("[ColorBlindnessRendererFeature] Shader no encontrado. " +
                    "Asegúrate de crear el shader completo con el nombre correcto.");
            }
        }
    }
    
    /// <summary>
    /// Agrega el render pass al renderer
    /// </summary>
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (settings.shader == null)
        {
            return;
        }
        
        colorBlindnessPass.Setup(settings.shader);
        renderer.EnqueuePass(colorBlindnessPass);
    }
    
    /// <summary>
    /// Actualiza el modo de daltonismo (llamado desde ColorModeManager)
    /// </summary>
    public void SetMode(ColorModeManager.ColorBlindMode mode)
    {
        if (settings != null)
        {
            settings.mode = mode;
        }
    }
    
    /// <summary>
    /// Actualiza el multiplicador de brillo (llamado desde ColorModeManager)
    /// </summary>
    public void SetBrightness(float brightness)
    {
        if (settings != null)
        {
            settings.brightness = brightness;
        }
    }
    
    /// <summary>
    /// Actualiza el multiplicador de saturación (llamado desde ColorModeManager)
    /// </summary>
    public void SetSaturation(float saturation)
    {
        if (settings != null)
        {
            settings.saturation = saturation;
        }
    }
    
    /// <summary>
    /// Limpia recursos cuando se destruye el feature
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (colorBlindnessPass != null)
        {
            colorBlindnessPass.Dispose();
        }
    }
}

