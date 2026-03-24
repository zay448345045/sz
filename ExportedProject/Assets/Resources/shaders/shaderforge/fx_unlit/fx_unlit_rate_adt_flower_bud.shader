Shader "RD3FX/FX/Unlit/FX_Unlit_Rate_1Tex_test_flower" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		[MaterialToggle] _OverExposure_MulToOpacity ("OverExposure_MulToOpacity", Float) = 1
		[MaterialToggle] _OverExposure_ClampEmission ("OverExposure_ClampEmission", Float) = 1
		_Tex_2 ("Tex_2", 2D) = "white" {}
		_Tex_Lerp ("Tex_Lerp", Range(0, 1)) = 0
		_Env ("Env", Range(0, 1)) = 1
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			// GpuProgramID 49217
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float4 color : COLOR0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			// $Globals ConstantBuffers for Fragment Shader
			float4 _MainTex_ST;
			float4 _TintColor;
			float _Exposure;
			float _OverExposure_MulToOpacity;
			float _Opacity;
			float _OverExposure_ClampEmission;
			float4 _Tex_2_ST;
			float _Tex_Lerp;
			float _Env;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _Tex_2;
			
			// Keywords: DIRECTIONAL
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp0 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                tmp1 = tmp0.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp1 = unity_MatrixVP._m00_m10_m20_m30 * tmp0.xxxx + tmp1;
                tmp1 = unity_MatrixVP._m02_m12_m22_m32 * tmp0.zzzz + tmp1;
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp0.wwww + tmp1;
                o.texcoord.xy = v.texcoord.xy;
                o.color = v.color;
                return o;
			}
			// Keywords: DIRECTIONAL
			fout frag(v2f inp, float facing: VFACE)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0.xy = inp.texcoord.xy * _Tex_2_ST.xy + _Tex_2_ST.zw;
                tmp0 = tex2D(_Tex_2, tmp0.xy);
                tmp1.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp1 = tex2D(_MainTex, tmp1.xy);
                tmp0 = tmp0 - tmp1;
                tmp0 = _Tex_Lerp.xxxx * tmp0 + tmp1;
                tmp1.x = exp(_Exposure);
                tmp1.y = min(tmp1.x, 1.0);
                tmp1.y = tmp1.y - tmp1.x;
                tmp1.y = _OverExposure_ClampEmission * tmp1.y + tmp1.x;
                tmp1.x = tmp1.x - 1.0;
                tmp1.x = _OverExposure_MulToOpacity * tmp1.x + 1.0;
                tmp1.x = max(tmp1.x, 1.0);
                tmp1.x = min(tmp1.x, 1048576.0);
                tmp0.xyz = tmp0.xyz * tmp1.yyy;
                tmp0 = tmp0 * inp.color;
                tmp0.w = tmp0.w * _TintColor.w;
                tmp0.w = tmp0.w * _Opacity;
                o.sv_target.w = tmp1.x * tmp0.w;
                tmp1.xyz = tmp0.xyz * _TintColor.xyz;
                tmp2.xyz = _Env.xxx * float3(-0.8698097, -0.860831, -0.6838235) + float3(1.0, 1.0, 1.0);
                tmp1.xyz = tmp1.xyz * tmp2.xyz;
                tmp0.xyz = tmp0.xyz * _TintColor.xyz + -tmp1.xyz;
                tmp0.w = facing.x ? 1.0 : 0.0;
                o.sv_target.xyz = tmp0.www * tmp0.xyz + tmp1.xyz;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}