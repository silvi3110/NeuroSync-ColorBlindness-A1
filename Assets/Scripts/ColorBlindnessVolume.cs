using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Componente de Volume para URP que controla el efecto de corrección cromática de daltonismo.
/// 
/// Este componente se agrega a un Volume Profile y permite controlar el efecto desde
/// el sistema de Volumes de URP, compatible con Global Volume y Local Volumes.
/// 
/// USO:
/// 1. Crear un Volume Profile (Assets > Create > Volume Profile)
/// 2. Agregar este componente al perfil
/// 3. Referenciar el perfil en un Global Volume en la escena
/// 4. El ColorModeManager controlará automáticamente los valores
/// </summary>
[System.Serializable, VolumeComponentMenuForRenderPipeline("Post-processing/Color Blindness", typeof(UniversalRenderPipeline))]
public class ColorBlindnessVolume : VolumeComponent, IPostProcessComponent
{
    [Header("Modo de Daltonismo")]
    [Tooltip("Modo de daltonismo: 0=Normal, 1=Protanopia, 2=Deuteranopia, 3=Tritanopia")]
    public IntParameter mode = new IntParameter(0);
    
    [Header("Ajustes WCAG 2.1 AA")]
    [Tooltip("Multiplicador de brillo para mantener contraste ≥ 4.5:1")]
    public FloatParameter brightness = new FloatParameter(1.0f, true);
    
    [Tooltip("Multiplicador de saturación para mantener contraste perceptual")]
    public FloatParameter saturation = new FloatParameter(1.0f, true);
    
    /// <summary>
    /// Indica si el efecto está activo (requerido por IPostProcessComponent)
    /// </summary>
    public bool IsActive() => mode.value != 0 && mode.value >= 0 && mode.value <= 3;
    
    /// <summary>
    /// Indica si el efecto es compatible con el render pipeline actual
    /// </summary>
    public bool IsTileCompatible() => false;
}

