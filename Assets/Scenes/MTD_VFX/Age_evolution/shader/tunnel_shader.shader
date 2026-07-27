Shader "Custom/InstancedTeleportTunnel_v3"
{
    Properties
    {
        [Header(Rendering Settings)]
        // Tạo dropdown chọn chế độ hiển thị mặt Mesh (0: Off/Cả 2 mặt, 1: Front/Mặt trong, 2: Back/Mặt ngoài)
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Cull Mode (Render Face)", Float) = 1 
        
        [Space(10)]
        [Header(Tunnel Settings)]
        [HDR] _Color ("Color", Color) = (1, 1, 1, 1)
        _MainTex ("Tunnel Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "grey" {}
        
        _Speed ("Scroll Speed (X, Y)", Vector) = (0, 1, 0, 0)
        _Distortion ("Distortion Strength", Range(0, 1)) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        
        // Sử dụng biến _CullMode thay vì fix cứng 'Cull Front' hay 'Cull Back'
        Cull [_CullMode] 

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing 

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID 
            };

            struct v2f
            {
                float2 uvMain : TEXCOORD0;
                float2 uvNoise : TEXCOORD1;
                float4 vertex : SV_POSITION;
                // Đã xóa biến rawUV ở đây
                UNITY_VERTEX_INPUT_INSTANCE_ID 
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            
            sampler2D _NoiseTex;
            float4 _NoiseTex_ST;
            
            float _Distortion;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Speed)
            UNITY_INSTANCING_BUFFER_END(Props)

            v2f vert (appdata v)
            {
                v2f o;
                
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uvMain = TRANSFORM_TEX(v.uv, _MainTex);
                o.uvNoise = TRANSFORM_TEX(v.uv, _NoiseTex);
                // Đã xóa dòng gán o.rawUV = v.uv;
                
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                float4 instancedColor = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                float4 instancedSpeed = UNITY_ACCESS_INSTANCED_PROP(Props, _Speed);

                float2 scrollOffset = instancedSpeed.xy * _Time.y;
                
                float2 finalNoiseUV = i.uvNoise + (scrollOffset * 0.5);
                float noise = tex2D(_NoiseTex, finalNoiseUV).r;

                float2 finalMainUV = i.uvMain + scrollOffset + (noise - 0.5) * _Distortion;

                fixed4 texColor = tex2D(_MainTex, finalMainUV);

                // Đã xóa dòng tính toán edgeFade và trả về thẳng màu gốc kết hợp với color
                return texColor * instancedColor;
            }
            ENDCG
        }
    }
}
