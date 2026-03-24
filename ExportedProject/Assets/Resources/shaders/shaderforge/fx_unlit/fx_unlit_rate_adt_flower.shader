Shader "RD3FX/FX/Unlit/FX_Unlit_Rate_1Tex_test_flower1" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		[MaterialToggle] _OverExposure_MulToOpacity ("OverExposure_MulToOpacity", Float) = 1
		[MaterialToggle] _OverExposure_ClampEmission ("OverExposure_ClampEmission", Float) = 1
		_Tex_2 ("Tex_2", 2D) = "white" {}
		_Tex_Lerp ("Tex_Lerp", Range(0, 1)) = 0
		_Slide_Light ("Slide_Light", Range(0, 1)) = 0.3076923
		_Slide_Light_Amount ("Slide_Light_Amount", Range(0, 1)) = 1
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
			// GpuProgramID 18818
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
			float _Slide_Light;
			float _Slide_Light_Amount;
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
                tmp0.x = inp.texcoord.x >= 0.604;
                tmp0.x = tmp0.x ? 1.0 : 0.0;
                tmp0.y = tmp0.x * inp.texcoord.x;
                tmp0.z = inp.texcoord.x <= 0.604;
                tmp0.z = tmp0.z ? 1.0 : 0.0;
                tmp0.w = inp.texcoord.x * 0.6688742 + 0.2;
                tmp0.y = tmp0.z * tmp0.w + tmp0.y;
                tmp0.x = tmp0.x * tmp0.z;
                tmp0.z = tmp0.w - tmp0.y;
                tmp0.x = tmp0.x * tmp0.z + tmp0.y;
                tmp0.y = inp.texcoord.y;
                tmp0.xy = tmp0.xy - float2(0.604, 0.56);
                tmp0.x = dot(tmp0.xy, tmp0.xy);
                tmp0.x = sqrt(tmp0.x);
                tmp0.x = tmp0.x + 1.0;
                tmp0.x = -_Slide_Light * 2.5 + tmp0.x;
                tmp0.x = _Slide_Light_Amount * -abs(tmp0.x) + 1.0;
                tmp0.yz = inp.texcoord.xy * _Tex_2_ST.xy + _Tex_2_ST.zw;
                tmp1 = tex2D(_Tex_2, tmp0.yz);
                tmp0.yz = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp2 = tex2D(_MainTex, tmp0.yz);
                tmp1 = tmp1 - tmp2;
                tmp1 = _Tex_Lerp.xxxx * tmp1 + tmp2;
                tmp0.y = exp(_Exposure);
                tmp0.z = min(tmp0.y, 1.0);
                tmp0.z = tmp0.z - tmp0.y;
                tmp0.z = _OverExposure_ClampEmission * tmp0.z + tmp0.y;
                tmp0.y = tmp0.y - 1.0;
                tmp0.y = _OverExposure_MulToOpacity * tmp0.y + 1.0;
                tmp0.y = max(tmp0.y, 1.0);
                tmp0.y = min(tmp0.y, 1048576.0);
                tmp1.xyz = tmp0.zzz * tmp1.xyz;
                tmp0.z = tmp1.w * inp.color.w;
                tmp0.z = tmp0.z * _TintColor.w;
                tmp0.z = tmp0.z * _Opacity;
                o.sv_target.w = tmp0.y * tmp0.z;
                tmp0.yzw = tmp1.xyz * inp.color.xyz;
                tmp0.yzw = tmp0.yzw * _TintColor.xyz;
                o.sv_target.xyz = tmp0.xxx * tmp0.yzw;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}