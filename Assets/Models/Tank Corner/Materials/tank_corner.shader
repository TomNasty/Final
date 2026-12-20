Shader "Custom/tank_corner"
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
        _FrameColor ("Solid Frame Color", Color) = (0.15,0.15,0.15,1)
        _FrameStart ("Top Frame Start (UV Y)", Range(0,1)) = 0.8999
        _LeftFrameEnd ("Left Frame End (UV X)", Range(0,1)) = 0.1001
        [Toggle] _UseUVSideMask ("Use UV Side Mask For Bent Corners", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Cull Back
        ZTest LEqual

        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        float4 _MainTex_ST;
        fixed4 _Color;
        fixed4 _FrameColor;
        float _GlassOpacity;
        fixed4 _GlassColor;
        float _EdgePadding;
        float _UseTextureColor;
        float _HideSideFaces;
        float4 _GlassAxis;
        float _FrameStart;
        float _LeftFrameEnd;
        float _UseUVSideMask;
        float FrameMask(float2 uv)
        {
            return max(uv.y - _FrameStart, _LeftFrameEnd - uv.x);
        }

        struct appdata
        {
            float4 vertex : POSITION;
            float2 uv : TEXCOORD0;
            float3 normal : NORMAL;
            float4 tangent : TANGENT;
        };
        struct v2f
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            UNITY_FOG_COORDS(1)
            float3 localPos : TEXCOORD2;
        };
        v2f vert(appdata v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
                o.localPos = v.vertex.xyz;
            o.uv = v.uv;
            UNITY_TRANSFER_FOG(o,o.pos);
            return o;
        }
        v2f vertGlass(appdata v)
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
        ENDCG

        // Frame: do not blend, and write depth so later transparent
        // geometry cannot render behind an already-rendered frame.
        Pass
        {
            Name "SOLID_FRAME"
            Blend Off
            ZWrite On
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment fragFrame
            #pragma multi_compile_fog
            fixed4 fragFrame(v2f i) : SV_Target
            {
                clip(FrameMask(i.uv));
                fixed4 col = fixed4(_FrameColor.rgb, 1);
                UNITY_APPLY_FOG(i.fogCoord,col);
                return col;
            }
            ENDCG
        }

        // Glass: blend only pixels below the frame's UV cutoff.
        Pass
        {
            Name "GLASS"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertGlass
            #pragma fragment fragGlass
            #pragma multi_compile_fog
            fixed4 fragGlass(v2f i) : SV_Target
            {
                float3 plane = cross(ddx(i.localPos), ddy(i.localPos));
                float3 faceNormal = plane * rsqrt(max(dot(plane, plane), 1e-20));
                float3 axis = normalize(_GlassAxis.xyz);
                float2 du = ddx(i.uv);
                float2 dv = ddy(i.uv);
                float uvArea = abs(du.x * dv.y - du.y * dv.x);
                float uvRatio = uvArea * rsqrt(max(dot(du,du) * dot(dv,dv),1e-24));
                if (_HideSideFaces > 0.5)
                {
                    if (_UseUVSideMask > 0.5)
                        clip(uvRatio - 0.0001);
                    else
                        clip(abs(dot(faceNormal, axis)) - 0.9);
                }
                clip(-FrameMask(i.uv) - 0.000001);
                fixed3 rgb = lerp(_GlassColor.rgb, tex2D(_MainTex, TRANSFORM_TEX(i.uv,_MainTex)).rgb * _Color.rgb, saturate(_UseTextureColor));
                fixed4 col = fixed4(rgb, _GlassOpacity);
                UNITY_APPLY_FOG(i.fogCoord,col);
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
