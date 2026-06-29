Shader "Custom/WebGL_WaveShader"
{
    Properties
    {
        _Color ("Ocean Color", Color) = (0.0, 0.3, 0.5, 1.0)
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _BumpMap ("Wave Normal Map (Рябь)", 2D) = "bump" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.8
        _Metallic ("Metallic", Range(0,1)) = 0.0

        [Header(Wave Geometry Settings)]
        _WaveHeight ("Wave Height (Высота)", Float) = 0.5
        _WaveScale ("Wave Scale (Длина волны)", Float) = 0.1
        _WaveSpeed ("Wave Speed (Скорость)", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        // Подключаем вершинную функцию (vert), которая будет двигать геометрию на видеокарте
        #pragma surface surf Standard fullforwardshadows vertex:vert

        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _BumpMap;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_BumpMap;
        };

        half _Glossiness;
        half _Metallic;
        fixed4 _Color;

        float _WaveHeight;
        float _WaveScale;
        float _WaveSpeed;

        // ЭТА ФУНКЦИЯ ДВИГАЕТ ВЕРШИНЫ НА КАРТЕ ПРЯМО НА GPU
        void vert(inout appdata_full v)
        {
            // Переводим локальную позицию вершины в мировые координаты для плавности течения
            float4 worldPos = mul(unity_ObjectToWorld, v.vertex);

            float timeOffset = _Time.y * _WaveSpeed;

            // Считаем две перекрестные синусоиды (как мы хотели в физике, но силами видеокарты!)
            float wave1 = sin(worldPos.x * _WaveScale + timeOffset);
            float wave2 = cos(worldPos.z * (_WaveScale * 0.8) - timeOffset * 0.7);

            // Физически поднимаем или опускаем вершину 3D-модели океана по оси Y
            v.vertex.y += (wave1 + wave2) * _WaveHeight;
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D (_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            
            // Получаем мелкую текстурную рябь из карты нормалей
            o.Normal = UnpackNormal (tex2D (_BumpMap, IN.uv_BumpMap));
            
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}