Shader "Universal Render Pipeline/ColorBlindness"
{
    Properties
    {
        // Las propiedades se controlan desde el script, no desde el Inspector del material
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline"
        }
        
        Pass
        {
            Name "ColorBlindnessPass"
            
            ZTest Always
            ZWrite Off
            Cull Off
            Blend Off
            
            HLSLPROGRAM
            #pragma vertex ColorBlindnessVertex
            #pragma fragment ColorBlindnessFragment
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "ColorBlindnessShader.hlsl"
            
            ENDHLSL
        }
    }
    
    Fallback Off
}

