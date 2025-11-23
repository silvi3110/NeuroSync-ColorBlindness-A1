# Sistema de Modo Daltónico para Unity URP v17 - NeuroSync NEUDRASIL

## Descripción

Implementación completa de un sistema de modo daltónico para Unity URP v17 (2025) que permite simular o corregir protanopía, deuteranopía y tritanopía. Basado en matrices de transformación cromática tipo Brettel-Vienot-Mollon (1997), compatible con WCAG 2.1 AA y paleta Okabe-Ito.

## Estructura de Archivos

```
Assets/
├── Scripts/
│   ├── ColorModeManager.cs          # Controlador principal
│   ├── ColorBlindnessLUT.cs         # Tabla de referencia RGB
│   └── ColorBlindnessVolume.cs      # Componente de Volume para URP
├── Shaders/
│   ├── ColorBlindnessShader.hlsl    # Código HLSL del shader
│   ├── ColorBlindnessShader.shader  # Shader completo de Unity
│   ├── ColorBlindnessPass.cs        # Render Pass para URP
│   └── ColorBlindnessRendererFeature.cs # Renderer Feature para URP
└── Scenes/
    └── NeuroSync_ColorBlindness.unity # Escena principal (crear manualmente)
```

## Instalación Rápida

1. **Configurar el Renderer Feature:**
   - Abre tu Universal Renderer Asset
   - Agrega "ColorBlindnessRendererFeature" como Renderer Feature
   - Asigna el shader `ColorBlindnessShader.shader`

2. **Configurar el Volume:**
   - Crea un Volume Profile
   - Agrega el componente "Color Blindness" (Post-processing)
   - Crea un Global Volume en la escena y asigna el perfil

3. **Configurar el Manager:**
   - Crea un GameObject vacío llamado "ColorModeManager"
   - Agrega el componente `ColorModeManager`
   - Asigna el Global Volume en el campo "Color Blindness Volume"

4. **Crear la UI:**
   - Crea un Canvas
   - Agrega 4 botones: BtnProtanopia, BtnDeuteranopia, BtnTritanopia, BtnNormal
   - Conecta cada botón al método correspondiente del ColorModeManager

## Uso

### Atajos de Teclado
- **Tecla 1**: Modo Normal
- **Tecla 2**: Protanopia
- **Tecla 3**: Deuteranopia
- **Tecla 4**: Tritanopia

### Botones de UI
Los botones en el Canvas permiten cambiar de modo haciendo clic.

## Documentación Completa

Para instrucciones detalladas de configuración, consulta: **GUIA_CONFIGURACION.md**

Para el informe técnico completo, consulta: **InformeTecnico_A1.md**

## Características

- ✅ Soporte para Protanopia, Deuteranopia y Tritanopia
- ✅ Basado en matrices Brettel-Vienot-Mollon (1997)
- ✅ Compatible con WCAG 2.1 AA (contraste ≥ 4.5:1)
- ✅ Paleta Okabe-Ito para UI
- ✅ Optimizado para URP v17
- ✅ Sin dependencias externas
- ✅ Sistema de post-proceso eficiente (una sola pasada)

## Requisitos

- Unity 2025.x
- Universal Render Pipeline v17
- No requiere paquetes externos

## Notas

- El objetivo es una aproximación funcional para accesibilidad, no una simulación médica perfecta
- Para validación visual, compara con simuladores como Coblis o ColorOracle
- El efecto solo se aplica cuando el modo no es Normal (optimización de rendimiento)

## Autor

Proyecto: NeuroSync–NEUDRASIL  
Versión: 1.0  
Fecha: 2025

