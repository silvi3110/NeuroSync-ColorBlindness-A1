# Guía de Configuración - Sistema de Modo Daltónico para Unity URP v17

## Estructura de Archivos Creados

```
Assets/
├── Scripts/
│   ├── ColorModeManager.cs          (Controlador principal)
│   ├── ColorBlindnessLUT.cs         (Tabla de referencia RGB)
│   └── ColorBlindnessVolume.cs      (Componente de Volume para URP)
├── Shaders/
│   ├── ColorBlindnessShader.hlsl    (Código HLSL del shader)
│   ├── ColorBlindnessShader.shader  (Shader completo de Unity)
│   ├── ColorBlindnessPass.cs        (Render Pass para URP)
│   └── ColorBlindnessRendererFeature.cs (Renderer Feature para URP)
└── Scenes/
    └── NeuroSync_ColorBlindness.unity (Escena principal - crear manualmente)
```

---

## PASO 1: Configurar el Shader y Renderer Feature

### 1.1 Verificar que el Shader esté compilado
1. Abre Unity Editor
2. Ve a `Assets/Shaders/ColorBlindnessShader.shader`
3. Verifica que no haya errores de compilación (debería aparecer en el Inspector)

### 1.2 Configurar el URP Renderer
1. En el **Project Window**, busca tu **Universal Renderer Asset** (generalmente en `Assets/Settings/`)
2. Selecciónalo y en el **Inspector**, busca la sección **"Renderer Features"**
3. Haz clic en **"Add Renderer Feature"** → **"ColorBlindnessRendererFeature"**
4. En la configuración del Renderer Feature:
   - **Shader**: Asigna `Assets/Shaders/ColorBlindnessShader.shader`
   - **Mode**: Deja en Normal por defecto
   - **Brightness**: 1.0
   - **Saturation**: 1.0

---

## PASO 2: Configurar el Volume y Post-Proceso

### 2.1 Crear el Volume Profile
1. En el **Project Window**, haz clic derecho → **Create** → **Volume Profile**
2. Nómbralo: `ColorBlindnessProfile`
3. Selecciónalo y en el **Inspector**, haz clic en **"Add Override"**
4. Busca y agrega: **"Post-processing"** → **"Color Blindness"**
5. Configura los valores:
   - **Mode**: 0 (Normal)
   - **Brightness**: 1.0
   - **Saturation**: 1.0

### 2.2 Crear el Global Volume en la Escena
1. En la **Hierarchy**, haz clic derecho → **Volume** → **Global Volume**
2. Nómbralo: `ColorBlindnessGlobalVolume`
3. En el **Inspector**:
   - **Profile**: Asigna el `ColorBlindnessProfile` creado anteriormente
   - **Mode**: Global

---

## PASO 3: Configurar el ColorModeManager

### 3.1 Crear el GameObject del Manager
1. En la **Hierarchy**, haz clic derecho → **Create Empty**
2. Nómbralo: `ColorModeManager`
3. Agrega el componente: **Add Component** → **Color Mode Manager**

### 3.2 Configurar las Referencias
En el **Inspector** del `ColorModeManager`:
- **Color Blindness Volume**: Arrastra el `ColorBlindnessGlobalVolume` desde la Hierarchy
- **Renderer Feature**: (Opcional) Si usas el Renderer Feature directamente, arrástralo aquí
- **Current Mode**: Normal (por defecto)
- **Brightness Multiplier**: 1.0
- **Saturation Multiplier**: 1.0

---

## PASO 4: Crear el Canvas de UI

### 4.1 Crear el Canvas
1. En la **Hierarchy**, haz clic derecho → **UI** → **Canvas**
2. Nómbralo: `ColorBlindnessCanvas`
3. Configura el Canvas:
   - **Render Mode**: Screen Space - Overlay
   - **Canvas Scaler**: UI Scale Mode = Scale With Screen Size
   - **Reference Resolution**: 1920 x 1080

### 4.2 Crear los Botones

#### Botón Protanopia
1. Clic derecho en `ColorBlindnessCanvas` → **UI** → **Button - TextMeshPro** (o **Button** si no tienes TMP)
2. Nómbralo: `BtnProtanopia`
3. Configuración:
   - **Text**: "Protanopia (Tecla 2)"
   - **Color de fondo**: Usar color de paleta Okabe-Ito (ej: RGB 230, 159, 0 - naranja)
   - **Text Color**: Blanco o negro según contraste

#### Botón Deuteranopia
1. Repite el proceso, nómbralo: `BtnDeuteranopia`
2. **Text**: "Deuteranopia (Tecla 3)"
3. **Color de fondo**: Color Okabe-Ito diferente (ej: RGB 86, 180, 233 - azul)

#### Botón Tritanopia
1. Repite el proceso, nómbralo: `BtnTritanopia`
2. **Text**: "Tritanopia (Tecla 4)"
3. **Color de fondo**: Color Okabe-Ito diferente (ej: RGB 0, 158, 115 - verde)

#### Botón Normal (Reset)
1. Repite el proceso, nómbralo: `BtnNormal`
2. **Text**: "Normal (Tecla 1)"
3. **Color de fondo**: Gris neutro (ej: RGB 128, 128, 128)

### 4.3 Conectar los Botones al ColorModeManager

Para cada botón:
1. Selecciona el botón en la Hierarchy
2. En el **Inspector**, busca el componente **Button**
3. En la sección **"On Click ()"**, haz clic en **"+"** para agregar un evento
4. Arrastra el `ColorModeManager` desde la Hierarchy al campo del evento
5. Selecciona el método correspondiente:
   - `BtnProtanopia` → `ColorModeManager.SetProtanopiaMode()`
   - `BtnDeuteranopia` → `ColorModeManager.SetDeuteranopiaMode()`
   - `BtnTritanopia` → `ColorModeManager.SetTritanopiaMode()`
   - `BtnNormal` → `ColorModeManager.SetNormalMode()`

### 4.4 (Opcional) Agregar Text para Mostrar Modo Actual
1. Clic derecho en `ColorBlindnessCanvas` → **UI** → **Text - TextMeshPro** (o **Text**)
2. Nómbralo: `TextCurrentMode`
3. **Text**: "Modo Actual: Normal"
4. Posiciónalo en la parte superior del Canvas

---

## PASO 5: Crear la Escena de Prueba

### 5.1 Configuración Básica de la Escena
1. Crea una nueva escena: **File** → **New Scene** → **Basic (Built-in)** o **URP Template**
2. Guarda la escena como: `Assets/Scenes/NeuroSync_ColorBlindness.unity`

### 5.2 Crear el Entorno Básico (Living Room)

#### Piso
1. **GameObject** → **3D Object** → **Plane**
2. Nómbralo: `Floor`
3. **Scale**: (5, 1, 5) para hacerlo más grande
4. **Material**: Crea un material gris claro

#### Paredes
1. Crea 4 **Planes** rotados verticalmente para las paredes
2. Nómbralos: `Wall_North`, `Wall_South`, `Wall_East`, `Wall_West`
3. **Material**: Crea materiales de color claro (blanco o beige)

#### Sofá
1. **GameObject** → **3D Object** → **Cube**
2. Nómbralo: `Sofa`
3. **Scale**: (2, 0.5, 1)
4. **Position**: (0, 0.25, -2)
5. **Material**: Crea un material de color intermedio (ej: marrón o gris oscuro)

#### Mesa
1. **GameObject** → **3D Object** → **Cube**
2. Nómbralo: `Table`
3. **Scale**: (1.5, 0.1, 1.5)
4. **Position**: (0, 0.5, 0)
5. **Material**: Crea un material de color oscuro (ej: marrón oscuro)

#### Lámpara
1. **GameObject** → **3D Object** → **Cylinder** (para la base)
2. Nómbralo: `Lamp`
3. **Position**: (2, 1, -1)
4. Agrega un **Light** → **Point Light** como hijo
5. **Material**: Color claro

#### Pantalla (TV/Monitor)
1. **GameObject** → **3D Object** → **Cube**
2. Nómbralo: `Screen`
3. **Scale**: (2, 1.2, 0.1)
4. **Position**: (0, 1.5, -4)
5. **Material**: Crea un material oscuro (negro o gris muy oscuro)

### 5.3 Configurar Iluminación
1. Selecciona la **Directional Light** en la escena
2. **Rotation**: Ajusta para que genere sombras visibles (ej: X=30, Y=-30, Z=0)
3. **Intensity**: 1.0
4. **Shadows**: Soft Shadows

### 5.4 Agregar Materiales con Colores Variados
Crea al menos 3 materiales diferentes:
- **Material_Light**: Color claro (RGB: 240, 240, 240)
- **Material_Dark**: Color oscuro (RGB: 40, 40, 40)
- **Material_Medium**: Color intermedio (RGB: 128, 128, 128)

Asigna estos materiales a diferentes objetos para poder percibir cambios en los modos de daltonismo.

---

## PASO 6: Verificar que Todo Funcione

### 6.1 Checklist de Configuración
- [ ] Shader compilado sin errores
- [ ] Renderer Feature agregado al URP Renderer
- [ ] Volume Profile creado y configurado
- [ ] Global Volume en la escena con el perfil asignado
- [ ] ColorModeManager en la escena con referencias configuradas
- [ ] Canvas con 4 botones creados y conectados
- [ ] Escena con objetos y materiales variados
- [ ] Iluminación configurada con sombras

### 6.2 Probar el Sistema
1. Presiona **Play** en Unity
2. Prueba los atajos de teclado:
   - **Tecla 1**: Modo Normal
   - **Tecla 2**: Protanopia
   - **Tecla 3**: Deuteranopia
   - **Tecla 4**: Tritanopia
3. Prueba los botones de la UI haciendo clic en ellos
4. Observa los cambios en los colores de la escena

### 6.3 Verificar Logs
Revisa la **Console** de Unity. Deberías ver mensajes como:
```
[ColorModeManager] Inicializado. Modo actual: Normal
[ColorModeManager] Modo cambiado a: Protanopia
```

---

## NOTAS IMPORTANTES

### Paleta Okabe-Ito para UI
Los colores recomendados para los botones (basados en paleta Okabe-Ito, perceptualmente distintos para daltónicos):
- **Naranja**: RGB(230, 159, 0)
- **Azul claro**: RGB(86, 180, 233)
- **Verde azulado**: RGB(0, 158, 115)
- **Amarillo**: RGB(240, 228, 66)
- **Azul**: RGB(0, 114, 178)
- **Rojo**: RGB(213, 94, 0)
- **Gris**: RGB(128, 128, 128)

### Optimización
- El shader está optimizado para una sola pasada
- No hay allocations en Update()
- El efecto solo se aplica cuando el modo no es Normal

### Compatibilidad
- Unity URP v17 (2025)
- No requiere paquetes externos
- Compatible con sistemas de Volume de URP

---

## SOLUCIÓN DE PROBLEMAS

### El efecto no se aplica
1. Verifica que el Renderer Feature esté agregado al URP Renderer
2. Verifica que el Volume Profile tenga el componente ColorBlindness
3. Verifica que el Global Volume esté en la escena y tenga el perfil asignado
4. Verifica que el modo no sea Normal (en Normal no se aplica el efecto)

### Los botones no funcionan
1. Verifica que los botones estén conectados al ColorModeManager
2. Verifica que los métodos estén correctamente asignados en los eventos OnClick
3. Revisa la Console por errores

### El shader no compila
1. Verifica que tengas URP v17 instalado
2. Verifica que el archivo `ColorBlindnessShader.hlsl` esté en la misma carpeta que el `.shader`
3. Revisa la Console por errores de compilación específicos

---

## SIGUIENTE PASO: Capturar Evidencias

Una vez que todo funcione:
1. Captura al menos 3 imágenes de la escena en cada modo:
   - Modo Normal
   - Protanopia
   - Deuteranopia
   - Tritanopia
2. Guarda las imágenes para el informe técnico

