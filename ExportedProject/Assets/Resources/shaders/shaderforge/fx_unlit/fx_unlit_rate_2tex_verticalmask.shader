Shader "RD3FX/FX/Unlit/FX_Unlit_Rate_2Tex_VerticalMask" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Tex2 ("Tex2", 2D) = "white" {}
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		[MaterialToggle] _OverExposure_MulToOpacity ("OverExposure_MulToOpacity", Float) = 1
		[MaterialToggle] _OverExposure_ClampEmission ("OverExposure_ClampEmission", Float) = 1
		_VerticalMask_Start ("VerticalMask_Start", Range(0, 1)) = 0.3
		_VerticalMask_Goal ("VerticalMask_Goal", Range(0, 1)) = 0.4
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
			// GpuProgramID 25789
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float4 color : COLOR0;
				float4 texcoord1 : TEXCOORD1;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			// $Globals ConstantBuffers for Fragment Shader
			float4 _MainTex_ST;
			float4 _TintColor;
			float4 _Tex2_ST;
			float _Exposure;
			float _OverExposure_MulToOpacity;
			float _Opacity;
			float _OverExposure_ClampEmission;
			float _VerticalMask_Start;
			float _VerticalMask_Goal;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _Tex2;
			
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
                tmp1 = unity_MatrixVP._m03_m13_m23_m33 * tmp0.wwww + tmp1;
                o.position = tmp1;
                o.texcoord.xy = v.texcoord.xy;
                o.color = v.color;
                tmp0.y = tmp0.y * unity_MatrixV._m21;
                tmp0.x = unity_MatrixV._m20 * tmp0.x + tmp0.y;
                tmp0.x = unity_MatrixV._m22 * tmp0.z + tmp0.x;
                tmp0.x = unity_MatrixV._m23 * tmp0.w + tmp0.x;
                o.texcoord1.z = -tmp0.x;
                tmp0.x = tmp1.y * _ProjectionParams.x;
                tmp0.w = tmp0.x * 0.5;
                tmp0.xz = tmp1.xw * float2(0.5, 0.5);
                o.texcoord1.w = tmp1.w;
                o.texcoord1.xy = tmp0.zz + tmp0.xw;
                return o;
			}
			// Keywords: DIRECTIONAL
			fout frag(v2f inp, float facing: VFACE)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0.x = inp.texcoord1.y / inp.texcoord1.w;
                tmp0.x = tmp0.x * 2.0 + -1.0;
                tmp0.x = tmp0.x * 0.5 + 0.5;
                tmp0.x = tmp0.x - _VerticalMask_Goal;
                tmp0.y = _VerticalMask_Start - _VerticalMask_Goal;
                tmp0.x = saturate(tmp0.x / tmp0.y);
                tmp0.yz = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp1 = tex2D(_MainTex, tmp0.yz);
                tmp0.yz = inp.texcoord.xy * _Tex2_ST.xy + _Tex2_ST.zw;
                tmp2 = tex2D(_Tex2, tmp0.yz);
                tmp0.y = tmp1.w * tmp2.w;
                tmp0.y = tmp0.y * inp.color.w;
                tmp0.y = tmp0.y * _TintColor.w;
                tmp0.y = tmp0.y * _Opacity;
                tmp0.z = exp(_Exposure);
                tmp0.w = tmp0.z - 1.0;
                tmp0.w = _OverExposure_MulToOpacity * tmp0.w + 1.0;
                tmp0.w = max(tmp0.w, 1.0);
                tmp0.w = min(tmp0.w, 1048576.0);
                tmp0.y = tmp0.w * tmp0.y;
                o.sv_target.w = tmp0.x * tmp0.y;
                tmp0.x = min(tmp0.z, 1.0);
                tmp0.x = tmp0.x - tmp0.z;
                tmp0.x = _OverExposure_ClampEmission * tmp0.x + tmp0.z;
                tmp0.xyz = tmp0.xxx * tmp1.xyz;
                tmp0.xyz = tmp0.xyz * inp.color.xyz;
                tmp0.xyz = tmp0.xyz * _TintColor.xyz;
                o.sv_target.xyz = tmp2.xyz * tmp0.xyz;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}