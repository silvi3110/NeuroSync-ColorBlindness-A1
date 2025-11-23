using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tabla de referencia RGB (Look-Up Table) para colores originales y corregidos/simulados
/// según el tipo de daltonismo. Basado en modelos tipo Brettel-Vienot-Mollon (1997).
/// 
/// Esta tabla sirve como documentación técnica y referencia para el informe del proyecto.
/// Los valores están normalizados en rango 0-1 (RGB float).
/// </summary>
[CreateAssetMenu(fileName = "ColorBlindnessLUT", menuName = "NeuroSync/ColorBlindnessLUT")]
public class ColorBlindnessLUT : ScriptableObject
{
    [System.Serializable]
    public struct ColorPair
    {
        [Tooltip("Color original (RGB 0-1)")]
        public Color originalColor;
        
        [Tooltip("Color corregido/simulado para el modo de daltonismo específico (RGB 0-1)")]
        public Color correctedColor;
        
        [Tooltip("Descripción del color (ej: 'Rojo primario', 'Verde pastel', etc.)")]
        public string description;
    }
    
    [Header("Tabla de Referencia - Modo Normal")]
    [Tooltip("En modo Normal, los colores no se modifican (original = corregido)")]
    public List<ColorPair> normalModeTable = new List<ColorPair>();
    
    [Header("Tabla de Referencia - Protanopia (Ceguera al Rojo)")]
    [Tooltip("Colores originales y sus equivalentes simulados para Protanopia")]
    public List<ColorPair> protanopiaTable = new List<ColorPair>();
    
    [Header("Tabla de Referencia - Deuteranopia (Ceguera al Verde)")]
    [Tooltip("Colores originales y sus equivalentes simulados para Deuteranopia")]
    public List<ColorPair> deuteranopiaTable = new List<ColorPair>();
    
    [Header("Tabla de Referencia - Tritanopia (Ceguera al Azul)")]
    [Tooltip("Colores originales y sus equivalentes simulados para Tritanopia")]
    public List<ColorPair> tritanopiaTable = new List<ColorPair>();
    
    /// <summary>
    /// Inicializa las tablas con valores de referencia basados en modelos Brettel-Vienot-Mollon.
    /// Estos valores se calculan usando matrices de transformación cromática.
    /// </summary>
    [ContextMenu("Inicializar Tablas de Referencia")]
    public void InitializeReferenceTables()
    {
        // Limpiar tablas existentes
        normalModeTable.Clear();
        protanopiaTable.Clear();
        deuteranopiaTable.Clear();
        tritanopiaTable.Clear();
        
        // ===== MODO NORMAL =====
        // En modo normal, los colores no se modifican
        normalModeTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 0f, 0f), // Rojo puro
            correctedColor = new Color(1f, 0f, 0f),
            description = "Rojo primario (RGB: 255, 0, 0)"
        });
        normalModeTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 1f, 0f), // Verde puro
            correctedColor = new Color(0f, 1f, 0f),
            description = "Verde primario (RGB: 0, 255, 0)"
        });
        normalModeTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 0f, 1f), // Azul puro
            correctedColor = new Color(0f, 0f, 1f),
            description = "Azul primario (RGB: 0, 0, 255)"
        });
        normalModeTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 1f, 0f), // Amarillo
            correctedColor = new Color(1f, 1f, 0f),
            description = "Amarillo (RGB: 255, 255, 0)"
        });
        normalModeTable.Add(new ColorPair
        {
            originalColor = new Color(0.5f, 0.5f, 0.5f), // Gris medio
            correctedColor = new Color(0.5f, 0.5f, 0.5f),
            description = "Gris medio (RGB: 128, 128, 128)"
        });
        
        // ===== PROTANOPIA (Ceguera al Rojo) =====
        // Valores aproximados basados en matriz de transformación Brettel-Vienot-Mollon
        // Protanopia: dificultad para distinguir rojos y verdes
        protanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 0f, 0f), // Rojo puro
            correctedColor = new Color(0.56667f, 0.43333f, 0f), // Simulado: marrón-amarillento
            description = "Rojo primario → Marrón-amarillento (simulado Protanopia)"
        });
        protanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 1f, 0f), // Verde puro
            correctedColor = new Color(0.55833f, 0.44167f, 0f), // Simulado: similar al rojo
            description = "Verde primario → Marrón-amarillento (simulado Protanopia)"
        });
        protanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 0f, 1f), // Azul puro
            correctedColor = new Color(0f, 0.24167f, 0.75833f), // Simulado: azul-cyan
            description = "Azul primario → Azul-cyan (simulado Protanopia)"
        });
        protanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 1f, 0f), // Amarillo
            correctedColor = new Color(0.7625f, 0.2375f, 0f), // Simulado: amarillo-marrón
            description = "Amarillo → Amarillo-marrón (simulado Protanopia)"
        });
        protanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0.5f, 0.5f, 0.5f), // Gris medio
            correctedColor = new Color(0.5f, 0.5f, 0.5f), // Grises no cambian significativamente
            description = "Gris medio → Sin cambio significativo"
        });
        
        // ===== DEUTERANOPIA (Ceguera al Verde) =====
        // Similar a Protanopia pero con diferentes coeficientes
        deuteranopiaTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 0f, 0f), // Rojo puro
            correctedColor = new Color(0.625f, 0.375f, 0f), // Simulado: naranja-marrón
            description = "Rojo primario → Naranja-marrón (simulado Deuteranopia)"
        });
        deuteranopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 1f, 0f), // Verde puro
            correctedColor = new Color(0.7f, 0.3f, 0f), // Simulado: amarillo-marrón
            description = "Verde primario → Amarillo-marrón (simulado Deuteranopia)"
        });
        deuteranopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 0f, 1f), // Azul puro
            correctedColor = new Color(0f, 0.3f, 0.7f), // Simulado: azul-cyan
            description = "Azul primario → Azul-cyan (simulado Deuteranopia)"
        });
        deuteranopiaTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 1f, 0f), // Amarillo
            correctedColor = new Color(0.8f, 0.2f, 0f), // Simulado: amarillo-marrón
            description = "Amarillo → Amarillo-marrón (simulado Deuteranopia)"
        });
        deuteranopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0.5f, 0.5f, 0f), // Gris medio
            correctedColor = new Color(0.5f, 0.5f, 0.5f), // Grises no cambian significativamente
            description = "Gris medio → Sin cambio significativo"
        });
        
        // ===== TRITANOPIA (Ceguera al Azul) =====
        // Dificultad para distinguir azules y amarillos
        tritanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 0f, 0f), // Rojo puro
            correctedColor = new Color(1f, 0f, 0f), // Rojo no cambia significativamente
            description = "Rojo primario → Sin cambio significativo"
        });
        tritanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 1f, 0f), // Verde puro
            correctedColor = new Color(0f, 1f, 0f), // Verde no cambia significativamente
            description = "Verde primario → Sin cambio significativo"
        });
        tritanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0f, 0f, 1f), // Azul puro
            correctedColor = new Color(0f, 0.475f, 0.525f), // Simulado: verde-cyan
            description = "Azul primario → Verde-cyan (simulado Tritanopia)"
        });
        tritanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(1f, 1f, 0f), // Amarillo
            correctedColor = new Color(0.95f, 0.05f, 0f), // Simulado: rojo-naranja
            description = "Amarillo → Rojo-naranja (simulado Tritanopia)"
        });
        tritanopiaTable.Add(new ColorPair
        {
            originalColor = new Color(0.5f, 0.5f, 0.5f), // Gris medio
            correctedColor = new Color(0.5f, 0.5f, 0.5f), // Grises no cambian significativamente
            description = "Gris medio → Sin cambio significativo"
        });
        
        Debug.Log("[ColorBlindnessLUT] Tablas de referencia inicializadas con valores basados en modelos Brettel-Vienot-Mollon (1997)");
    }
    
    /// <summary>
    /// Obtiene el color corregido para un color original según el modo de daltonismo.
    /// Si no se encuentra en la tabla, devuelve el color original.
    /// </summary>
    public Color GetCorrectedColor(Color originalColor, ColorModeManager.ColorBlindMode mode, float tolerance = 0.1f)
    {
        List<ColorPair> table = GetTableForMode(mode);
        
        foreach (var pair in table)
        {
            // Comparar con tolerancia
            if (ColorDistance(pair.originalColor, originalColor) < tolerance)
            {
                return pair.correctedColor;
            }
        }
        
        // Si no se encuentra, devolver el original
        return originalColor;
    }
    
    /// <summary>
    /// Obtiene la tabla correspondiente al modo de daltonismo
    /// </summary>
    private List<ColorPair> GetTableForMode(ColorModeManager.ColorBlindMode mode)
    {
        return mode switch
        {
            ColorModeManager.ColorBlindMode.Normal => normalModeTable,
            ColorModeManager.ColorBlindMode.Protanopia => protanopiaTable,
            ColorModeManager.ColorBlindMode.Deuteranopia => deuteranopiaTable,
            ColorModeManager.ColorBlindMode.Tritanopia => tritanopiaTable,
            _ => normalModeTable
        };
    }
    
    /// <summary>
    /// Calcula la distancia euclidiana entre dos colores en espacio RGB
    /// </summary>
    private float ColorDistance(Color a, Color b)
    {
        float dr = a.r - b.r;
        float dg = a.g - b.g;
        float db = a.b - b.b;
        return Mathf.Sqrt(dr * dr + dg * dg + db * db);
    }
    
    /// <summary>
    /// NOTA TÉCNICA:
    /// 
    /// Los valores en estas tablas se basan en aproximaciones de matrices de transformación
    /// cromática tipo Brettel-Vienot-Mollon (1997). Estas matrices transforman colores del
    /// espacio RGB al espacio de visión daltónica correspondiente.
    /// 
    /// Las matrices utilizadas son aproximaciones y pueden variar ligeramente de implementaciones
    /// más precisas o de simuladores médicos. El objetivo es proporcionar una corrección funcional
    /// para accesibilidad en entornos de simulación, no una simulación médica perfecta.
    /// 
    /// Para validación visual, se recomienda comparar con simuladores como:
    /// - Coblis: https://www.color-blindness.com/coblis-color-blindness-simulator/
    /// - ColorOracle: https://colororacle.org/
    /// - Vischeck: http://www.vischeck.com/
    /// </summary>
}

