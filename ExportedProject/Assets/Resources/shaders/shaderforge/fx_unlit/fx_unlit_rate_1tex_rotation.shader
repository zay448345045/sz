Shader "RD3FX/FX/Unlit/FX_Unlit_Rate_1Tex_Rotation" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_UVRotation ("UVRotation", Float) = 0
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		[MaterialToggle] _OverExposure_MulToOpacity ("OverExposure_MulToOpacity", Float) = 1
		[MaterialToggle] _OverExposure_ClampEmission ("OverExposure_ClampEmission", Float) = 1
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
			// GpuProgramID 61972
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
			float _UVRotation;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			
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
                tmp0.x = _UVRotation * 6.283184;
                tmp0.x = sin(tmp0.x);
                tmp1.x = cos(tmp0.x);
                tmp2.z = tmp0.x;
                tmp0.yz = inp.texcoord.xy - float2(0.5, 0.5);
                tmp2.y = tmp1.x;
                tmp2.x = -tmp0.x;
                tmp1.y = dot(tmp0.xy, tmp2.xy);
                tmp1.x = dot(tmp0.xy, tmp2.xy);
                tmp0.xy = tmp1.xy + float2(0.5, 0.5);
                tmp0.xy = tmp0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp0 = tex2D(_MainTex, tmp0.xy);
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
                o.sv_target.xyz = tmp0.xyz * _TintColor.xyz;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}