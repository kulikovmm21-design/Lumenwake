Shader "Lumenwake/Glow"
{
 Properties { _BaseColor("Tint", Color) = (1,1,1,1) }
 SubShader {
  Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
  Pass {
   Name "LightRing"
   Tags { "LightMode"="SRPDefaultUnlit" }
   Blend SrcAlpha One
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; };
   struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; };
   CBUFFER_START(UnityPerMaterial)
   half4 _BaseColor;
   CBUFFER_END
   Varyings vert(Attributes input) { Varyings o; o.positionCS=TransformObjectToHClip(input.positionOS.xyz); o.color=input.color*_BaseColor; return o; }
   half4 frag(Varyings input) : SV_Target { return input.color; }
   ENDHLSL
  }
 }
}
