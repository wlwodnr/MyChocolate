// 클릭할 수 있는 도트 그림의 바깥쪽에 도트 한 칸 두께의 깜빡이는 테두리를 그린다.
// Image에 이 셰이더의 머티리얼을 넣으면 표시되고, 빼면 원래 그림으로 돌아간다.
Shader "MyChocolate/UI/PixelOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _OutlineColor ("Outline Color", Color) = (0.996, 0.906, 0.380, 1)
        _BlinkColor ("Blink Color", Color) = (0.969, 0.463, 0.133, 1)
        _BlinkTime ("Blink Time", Float) = 1
        // 화면에서 도트 한 칸이 차지하는 캔버스 크기.
        _PixelSize ("Pixel Size", Float) = 4

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "False"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 position : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            fixed4 _BlinkColor;
            float _BlinkTime;
            float _PixelSize;
            float4 _ClipRect;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                // 그림이 이미지 끝까지 닿아 있어도 테두리가 잘리지 않도록 사각형을 한 칸씩 넓힌다.
                float2 side = step(0.5, v.uv) * 2 - 1;
                v.vertex.xy += side * _PixelSize;
                o.uv = v.uv + side * _MainTex_TexelSize.xy;
                o.position = v.vertex.xy;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                return o;
            }

            // 넓힌 부분에서 가장자리 색이 늘어나지 않도록 이미지 밖은 투명하게 읽는다.
            fixed4 readPixel(float2 uv)
            {
                float2 inside = step(0, uv) * step(uv, 1);
                return tex2D(_MainTex, uv) * inside.x * inside.y;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 texel = _MainTex_TexelSize.xy;
                fixed4 color = readPixel(i.uv);
                fixed near = readPixel(i.uv + float2(texel.x, 0)).a;
                near = max(near, readPixel(i.uv - float2(texel.x, 0)).a);
                near = max(near, readPixel(i.uv + float2(0, texel.y)).a);
                near = max(near, readPixel(i.uv - float2(0, texel.y)).a);

                // 도트 그림에 맞춰 부드럽게 섞지 않고 두 색을 번갈아 보여 준다.
                fixed blink = step(0.5, frac(_Time.y / _BlinkTime));
                fixed4 outline = lerp(_OutlineColor, _BlinkColor, blink);
                color = lerp(color, outline, step(color.a, 0.5) * step(0.5, near));
                color *= i.color;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(i.position, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                color.rgb *= color.a;
                return color;
            }
            ENDCG
        }
    }
}
