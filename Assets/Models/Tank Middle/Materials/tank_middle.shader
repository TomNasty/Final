Shader "Custom/tank_middle"
{
    Properties
    {
        [Toggle] _HideSideFaces ("Hide Glass Side Faces", Float) = 1
        _GlassAxis ("Panel Normal (Object Space)", Vector) = (0,0,1,0)
        _MainTex ("Glass Color Texture", 2D) = "white" {}
        _Color ("Glass Tint (RGB)", Color) = (1,1,1,1)
        _GlassOpacity ("Glass Opacity", Range(0,1)) = 0.85
        _GlassColor ("Uniform Glass Color", Color) = (0.254902,0.478431,0.592157,1)
        _EdgePadding ("Edge Padding (Local Units)", Range(0,0.25)) = 0.025
        [Toggle] _UseTextureColor ("Use Original Texture Color", Float) = 0
        [Toggle] _ZWrite ("Write Depth (opaque blocks only)", Float) = 0
        [Toggle] _SampleCenter ("Sample Uniform Color From Texture Center", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Cull Back
        ZTest LEqual
        ZWrite [_ZWrite]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _GlassOpacity;
        fixed4 _GlassColor;
        float _EdgePadding;
        float _UseTextureColor;
        float _HideSideFaces;
        float4 _GlassAxis;
            float _SampleCenter;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float3 normal : NORMAL; float4 tangent : TANGENT; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) float3 localPos : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o;
                float3 tangent = v.tangent.xyz;
                float3 bitangent = cross(v.normal, tangent) * v.tangent.w;
                tangent *= rsqrt(max(dot(tangent,tangent), 1e-12));
                bitangent *= rsqrt(max(dot(bitangent,bitangent), 1e-12));
                float2 side = v.uv * 2.0 - 1.0;
                float4 expanded = v.vertex;
                expanded.xyz += _EdgePadding * (side.x * tangent + side.y * bitangent);
                o.pos = UnityObjectToClipPos(expanded);
                o.localPos = v.vertex.xyz;
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float3 plane = cross(ddx(i.localPos), ddy(i.localPos));
                float3 faceNormal = plane * rsqrt(max(dot(plane, plane), 1e-20));
                float3 axis = normalize(_GlassAxis.xyz);
                if (_HideSideFaces > 0.5)
                    clip(abs(dot(faceNormal, axis)) - 0.9);
                float2 uv = lerp(TRANSFORM_TEX(i.uv,_MainTex), float2(0.5,0.5), saturate(_SampleCenter));
                fixed3 rgb = lerp(_GlassColor.rgb, tex2D(_MainTex,uv).rgb * _Color.rgb, saturate(_UseTextureColor));
                fixed4 col = fixed4(rgb, _GlassOpacity);
                UNITY_APPLY_FOG(i.fogCoord,col);
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
