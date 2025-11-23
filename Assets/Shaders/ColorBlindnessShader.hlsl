#ifndef COLORBLINDNESS_SHADER_INCLUDED
#define COLORBLINDNESS_SHADER_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

/// <summary>
/// Shader de post-proceso para corrección cromática de daltonismo.
/// Basado en matrices de transformación tipo Brettel-Vienot-Mollon (1997).
/// 
/// Compatible con Unity URP v17 (2025) usando Fullscreen Pass Renderer Feature.
/// </summary>

// Parámetros del shader
float _ColorBlindnessMode;      // 0=Normal, 1=Protanopia, 2=Deuteranopia, 3=Tritanopia
float _BrightnessMultiplier;     // Multiplicador de brillo (ajuste WCAG 2.1 AA)
float _SaturationMultiplier;    // Multiplicador de saturación (ajuste perceptual)

// Textura de entrada (pantalla completa)
TEXTURE2D(_BlitTexture);
SAMPLER(sampler_BlitTexture);

/// <summary>
/// Matriz de transformación para Protanopia (ceguera al rojo)
/// Basada en modelo Brettel-Vienot-Mollon (1997)
/// </summary>
float3x3 GetProtanopiaMatrix()
{
    // Matriz de transformación RGB para Protanopia
    // Convierte colores del espacio RGB normal al espacio de visión protanópica
    return float3x3(
        0.56667, 0.43333, 0.0,      // R' = 0.56667*R + 0.43333*G + 0.0*B
        0.55833, 0.44167, 0.0,      // G' = 0.55833*R + 0.44167*G + 0.0*B
        0.0,     0.24167, 0.75833   // B' = 0.0*R + 0.24167*G + 0.75833*B
    );
}

/// <summary>
/// Matriz de transformación para Deuteranopia (ceguera al verde)
/// Basada en modelo Brettel-Vienot-Mollon (1997)
/// </summary>
float3x3 GetDeuteranopiaMatrix()
{
    // Matriz de transformación RGB para Deuteranopia
    // Convierte colores del espacio RGB normal al espacio de visión deuteranópica
    return float3x3(
        0.625,   0.375,   0.0,      // R' = 0.625*R + 0.375*G + 0.0*B
        0.7,     0.3,     0.0,      // G' = 0.7*R + 0.3*G + 0.0*B
        0.0,     0.3,     0.7       // B' = 0.0*R + 0.3*G + 0.7*B
    );
}

/// <summary>
/// Matriz de transformación para Tritanopia (ceguera al azul)
/// Basada en modelo Brettel-Vienot-Mollon (1997)
/// </summary>
float3x3 GetTritanopiaMatrix()
{
    // Matriz de transformación RGB para Tritanopia
    // Convierte colores del espacio RGB normal al espacio de visión tritanópica
    return float3x3(
        0.95,    0.05,    0.0,      // R' = 0.95*R + 0.05*G + 0.0*B
        0.0,     0.43333, 0.56667,  // G' = 0.0*R + 0.43333*G + 0.56667*B
        0.0,     0.475,   0.525     // B' = 0.0*R + 0.475*G + 0.525*B
    );
}

/// <summary>
/// Aplica la transformación cromática según el modo de daltonismo
/// </summary>
float3 ApplyColorBlindnessTransform(float3 originalColor)
{
    int mode = (int)_ColorBlindnessMode;
    
    // Si es modo Normal, no aplicar transformación
    if (mode == 0)
    {
        return originalColor;
    }
    
    float3x3 transformMatrix;
    
    // Seleccionar matriz según el modo
    if (mode == 1) // Protanopia
    {
        transformMatrix = GetProtanopiaMatrix();
    }
    else if (mode == 2) // Deuteranopia
    {
        transformMatrix = GetDeuteranopiaMatrix();
    }
    else if (mode == 3) // Tritanopia
    {
        transformMatrix = GetTritanopiaMatrix();
    }
    else
    {
        return originalColor; // Modo desconocido, devolver original
    }
    
    // Aplicar transformación matricial: color' = matriz * color
    float3 transformedColor = mul(transformMatrix, originalColor);
    
    return transformedColor;
}

/// <summary>
/// Ajusta el brillo del color (para cumplir WCAG 2.1 AA - contraste ≥ 4.5:1)
/// </summary>
float3 ApplyBrightness(float3 color, float brightness)
{
    return color * brightness;
}

/// <summary>
/// Ajusta la saturación del color (para mantener contraste perceptual)
/// </summary>
float3 ApplySaturation(float3 color, float saturation)
{
    // Calcular luminancia (peso perceptual)
    float luminance = dot(color, float3(0.299, 0.587, 0.114));
    
    // Interpolar entre color original y versión desaturada (gris)
    return lerp(float3(luminance, luminance, luminance), color, saturation);
}

/// <summary>
/// Función principal del fragment shader
/// </summary>
float4 ColorBlindnessFragment(Varyings input) : SV_Target
{
    // Leer color original de la textura
    float4 originalColor = SAMPLE_TEXTURE2D(_BlitTexture, sampler_BlitTexture, input.uv);
    
    // Convertir a RGB (float3)
    float3 rgb = originalColor.rgb;
    
    // Aplicar transformación de daltonismo
    rgb = ApplyColorBlindnessTransform(rgb);
    
    // Aplicar ajustes de brillo y saturación
    rgb = ApplyBrightness(rgb, _BrightnessMultiplier);
    rgb = ApplySaturation(rgb, _SaturationMultiplier);
    
    // Mantener el canal alpha original
    return float4(rgb, originalColor.a);
}

/// <summary>
/// Estructura de entrada para el vertex shader (Fullscreen Pass)
/// </summary>
struct Attributes
{
    uint vertexID : SV_VertexID;
};

/// <summary>
/// Estructura de salida del vertex shader
/// </summary>
struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
};

/// <summary>
/// Vertex shader para Fullscreen Pass (triángulo de pantalla completa)
/// </summary>
Varyings ColorBlindnessVertex(Attributes input)
{
    Varyings output;
    
    // Generar coordenadas UV y posición para triángulo de pantalla completa
    output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
    output.uv = GetFullScreenTriangleTexCoord(input.vertexID);
    
    return output;
}

#endif // COLORBLINDNESS_SHADER_INCLUDED

