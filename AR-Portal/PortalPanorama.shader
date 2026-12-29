Shader "aLT/PortalPanorama"
{
    Properties
    {
        _MainTex ("Panorama (Equirectangular)", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Exposure ("Exposure", Range(0,4)) = 1
        _Rotation ("Rotation", Range(0,360)) = 0
        [HideInInspector] _StencilComp ("Stencil Comp", Float) = 3 // 3 = Equal, 8 = Always
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+2" }
        Pass
        {
            Cull Front       // we're inside the sphere
            ZWrite Off
            ZTest Always
            Stencil { Ref 1 Comp [_StencilComp] }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _Tint;
            half _Exposure;
            float _Rotation;

            struct v2f { float4 pos : SV_POSITION; float3 wpos : TEXCOORD0; };

            v2f vert(float4 v : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v);
                o.wpos = mul(unity_ObjectToWorld, v).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.wpos - _WorldSpaceCameraPos);

                float s, c;
                sincos(radians(_Rotation), s, c);
                d = float3(c * d.x - s * d.z, d.y, s * d.x + c * d.z);

                float2 uv = float2(atan2(d.x, d.z) / (2.0 * UNITY_PI) + 0.5,
                                   asin(clamp(d.y, -1.0, 1.0)) / UNITY_PI + 0.5);

                // Fix mip seam at the atan2 wrap-around
                float2 uv2 = float2(frac(uv.x + 0.5) - 0.5, uv.y);
                float2 dx = ddx(uv),  dy = ddy(uv);
                float2 dx2 = ddx(uv2), dy2 = ddy(uv2);
                dx.x = abs(dx.x) < abs(dx2.x) ? dx.x : dx2.x;
                dy.x = abs(dy.x) < abs(dy2.x) ? dy.x : dy2.x;

                fixed4 col = tex2Dgrad(_MainTex, uv, dx, dy);
                return fixed4(col.rgb * _Tint.rgb * _Exposure, 1);
            }
            ENDCG
        }
    }
}