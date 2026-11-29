Shader "CustomRenderTexture/UINormalMap"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
        _LightDir ("Light Direction (X, Y, Z)", Vector) = (-0.5, 0.5, 0.7, 0)
        _LightColor ("Light Color", Color) = (1, 1, 1, 1)
        _Strength ("Strength", Range(0, 3)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };

            sampler2D _MainTex, _BumpMap;
            float4 _LightDir;
            fixed4 _LightColor;
            float _Strength;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * i.color;
                float3 n = UnpackNormal(tex2D(_BumpMap, i.uv));
                float3 l = normalize(_LightDir.xyz);

                float light = (dot(n, l) - l.z) * _Strength;
                c.rgb *= max(0, 1 + light * _LightColor.rgb);
                return c;
            }
            ENDCG
        }
    }
}
