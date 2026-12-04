Shader "Unlit/CRT_Curvatura"
{
    Properties
    {
        _MainTex ("Textura de Pantalla", 2D) = "white" {}
        _Curvatura ("Intensidad Curvatura", Range(0, 0.5)) = 0.12
        _Borde ("Suavizado de Borde", Range(0, 0.12)) = 0.02
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float _Curvatura;
            float _Borde;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // Función matemática para distorsionar las UVs (efecto barril de tubo CRT)
            float2 DistorsionarUV(float2 uv)
            {
                float2 coord = uv * 2.0 - 1.0; // Cambiar a rango -1 a 1
                float2 offset = abs(coord.yx) * _Curvatura;
                coord = coord + coord * offset * offset;
                return coord * 0.5 + 0.5; // Devolver a rango 0 a 1
            }

          

            fixed4 frag (v2f i) : SV_Target
            {
                
                float2 uvCurva = DistorsionarUV(i.uv);

                // Si la coordenada se sale de la pantalla, pintamos negro (borde curvo)
                if (uvCurva.x < 0.0 || uvCurva.x > 1.0 || uvCurva.y < 0.0 || uvCurva.y > 1.0)
                {
                    return fixed4(0, 0, 0, 1);
                }

                // Cargar imagen con las UVs distorsionadas
                fixed4 col = tex2D(_MainTex, uvCurva);

                // Aplicar viñeta o degradado en el borde para simular el tubo
                float2 borde = smoothstep(0.0, _Borde, uvCurva) * smoothstep(0.0, _Borde, 1.0 - uvCurva);
                float factorBorde = borde.x * borde.y;

                return col * factorBorde;
                
                //return fixed4(1, 0, 0, 1);
            }
            
            ENDCG
        }
    }
}
