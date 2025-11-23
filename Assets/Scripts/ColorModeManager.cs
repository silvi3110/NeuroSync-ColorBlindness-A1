using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Controlador principal para el sistema de modo daltónico en Unity URP v17.
/// Gestiona el cambio entre modos Normal, Protanopia, Deuteranopia y Tritanopia
/// usando matrices de corrección cromática tipo Brettel-Vienot-Mollon (1997).
/// 
/// Compatible con WCAG 2.1 AA y paleta Okabe-Ito para accesibilidad visual.
/// </summary>
public class ColorModeManager : MonoBehaviour
{
    [Header("Referencias URP")]
    [Tooltip("Referencia al Volume que contiene el perfil de post-proceso con el efecto de daltonismo")]
    public Volume colorBlindnessVolume;
    
    [Tooltip("Referencia al Renderer Feature de ColorBlindness (opcional, si se usa directamente)")]
    public ColorBlindnessRendererFeature rendererFeature;
    
    [Header("Configuración")]
    [Tooltip("Modo actual de daltonismo activo")]
    public ColorBlindMode currentMode = ColorBlindMode.Normal;
    
    [Header("Ajustes de Contraste (WCAG 2.1 AA)")]
    [Range(0.5f, 2.0f)]
    [Tooltip("Ajuste de brillo para mantener contraste ≥ 4.5:1")]
    public float brightnessMultiplier = 1.0f;
    
    [Range(0.5f, 2.0f)]
    [Tooltip("Ajuste de saturación para mantener contraste perceptual")]
    public float saturationMultiplier = 1.0f;
    
    // Referencia al componente de post-proceso
    private ColorBlindnessVolume colorBlindnessVolumeComponent;
    
    /// <summary>
    /// Enum que define los tipos de daltonismo soportados
    /// </summary>
    public enum ColorBlindMode
    {
        Normal = 0,      // Sin corrección
        Protanopia = 1,  // Ceguera al rojo
        Deuteranopia = 2, // Ceguera al verde
        Tritanopia = 3   // Ceguera al azul
    }
    
    private void Start()
    {
        // Buscar el componente de post-proceso en el Volume
        if (colorBlindnessVolume != null)
        {
            colorBlindnessVolume.profile.TryGet(out colorBlindnessVolumeComponent);
        }
        
        // Si no se encuentra, intentar buscar en la escena
        if (colorBlindnessVolumeComponent == null)
        {
            colorBlindnessVolume = FindFirstObjectByType<Volume>();
            if (colorBlindnessVolume != null)
            {
                colorBlindnessVolume.profile.TryGet(out colorBlindnessVolumeComponent);
            }
        }
        
        // Aplicar el modo inicial
        ApplyMode(currentMode);
        
        Debug.Log($"[ColorModeManager] Inicializado. Modo actual: {currentMode}");
    }
    
    private void Update()
    {
        // Atajos de teclado para cambiar de modo
        // Tecla 1 → Normal
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetNormalMode();
        }
        // Tecla 2 → Protanopia
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetProtanopiaMode();
        }
        // Tecla 3 → Deuteranopia
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetDeuteranopiaMode();
        }
        // Tecla 4 → Tritanopia
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SetTritanopiaMode();
        }
    }
    
    /// <summary>
    /// Aplica el modo de daltonismo especificado al sistema de post-proceso
    /// </summary>
    private void ApplyMode(ColorBlindMode mode)
    {
        currentMode = mode;
        
        // Aplicar configuración al Volume component
        if (colorBlindnessVolumeComponent != null)
        {
            colorBlindnessVolumeComponent.mode.value = (int)mode;
            colorBlindnessVolumeComponent.brightness.value = brightnessMultiplier;
            colorBlindnessVolumeComponent.saturation.value = saturationMultiplier;
            // El método IsActive() del VolumeComponent ya maneja la activación según el modo
        }
        
        // Aplicar configuración al Renderer Feature si está disponible
        if (rendererFeature != null)
        {
            rendererFeature.SetMode(mode);
            rendererFeature.SetBrightness(brightnessMultiplier);
            rendererFeature.SetSaturation(saturationMultiplier);
        }
        
        Debug.Log($"[ColorModeManager] Modo cambiado a: {mode}");
    }
    
    /// <summary>
    /// Establece el modo Normal (sin corrección)
    /// </summary>
    public void SetNormalMode()
    {
        ApplyMode(ColorBlindMode.Normal);
    }
    
    /// <summary>
    /// Establece el modo Protanopia (ceguera al rojo)
    /// </summary>
    public void SetProtanopiaMode()
    {
        ApplyMode(ColorBlindMode.Protanopia);
    }
    
    /// <summary>
    /// Establece el modo Deuteranopia (ceguera al verde)
    /// </summary>
    public void SetDeuteranopiaMode()
    {
        ApplyMode(ColorBlindMode.Deuteranopia);
    }
    
    /// <summary>
    /// Establece el modo Tritanopia (ceguera al azul)
    /// </summary>
    public void SetTritanopiaMode()
    {
        ApplyMode(ColorBlindMode.Tritanopia);
    }
    
    /// <summary>
    /// Método auxiliar para actualizar ajustes de brillo y saturación en tiempo real
    /// </summary>
    public void UpdateBrightnessAndSaturation()
    {
        if (colorBlindnessVolumeComponent != null)
        {
            colorBlindnessVolumeComponent.brightness.value = brightnessMultiplier;
            colorBlindnessVolumeComponent.saturation.value = saturationMultiplier;
        }
        
        if (rendererFeature != null)
        {
            rendererFeature.SetBrightness(brightnessMultiplier);
            rendererFeature.SetSaturation(saturationMultiplier);
        }
    }
    
    /// <summary>
    /// NOTA PARA VALIDACIÓN:
    /// 
    /// Para comparar visualmente el resultado con simuladores externos como Coblis o ColorOracle:
    /// 
    /// 1. Captura una imagen de la escena en modo Normal
    /// 2. Captura la misma escena en cada modo de daltonismo (Protanopia, Deuteranopia, Tritanopia)
    /// 3. Abre las imágenes capturadas en Coblis (https://www.color-blindness.com/coblis-color-blindness-simulator/)
    ///    o ColorOracle (https://colororacle.org/)
    /// 4. Compara visualmente los resultados
    /// 
    /// IMPORTANTE: El objetivo de esta implementación NO es una simulación médica perfecta,
    /// sino una aproximación funcional para accesibilidad en entornos de simulación tipo
    /// HQ Residential House v2.2.1. Las matrices utilizadas son aproximaciones basadas
    /// en modelos tipo Brettel-Vienot-Mollon (1997) y pueden variar ligeramente de
    /// simuladores más precisos.
    /// </summary>
}

