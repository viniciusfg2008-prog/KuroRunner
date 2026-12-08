Shader "KuroRunner/SpriteVermelhoDano"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            // Troca o matiz de qualquer sprite para VERMELHO mantendo o brilho/detalhe do desenho.
            fixed4 frag(SpriteVertexOutput IN) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(IN.texcoord);
                float v = max(c.r, max(c.g, c.b));
                float mn = min(c.r, min(c.g, c.b));
                float s = (v - mn) / max(v, 0.0001);
                float s2 = saturate(0.65 + 0.35 * s);
                c.rgb = float3(v, v * (1.0 - s2), v * (1.0 - s2));
                c *= IN.color;
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}