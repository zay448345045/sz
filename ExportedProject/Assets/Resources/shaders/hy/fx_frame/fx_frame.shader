Shader "RD3FX/FX/hy/FX_Frame" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_Rotation ("Rotation", Range(0, 360)) = 30
		_MainTex ("MainTex", 2D) = "white" {}
		_SubTex ("SubTex", 2D) = "black" {}
		[Toggle(_MAINTEX_OFFSET_ASGRAYSCALE_ON)] _Maintex_Offset_asGrayscale ("Maintex_Offset_asGrayscale", Float) = 0
		_OverlayBlend_MainTex ("OverlayBlend_MainTex", Range(0, 5)) = 1.8
		_Offset_byMainTex ("Offset_byMainTex", Range(0, 1)) = 0.3
		_RampTex ("RampTex", 2D) = "white" {}
		_AlphaBlend_Black ("AlphaBlend_Black", Range(0, 1)) = 0.2
		_PatternTex ("PatternTex", 2D) = "white" {}
		_OverlayBlend_Pattern ("OverlayBlend_Pattern", Range(0, 5)) = 1.8
		_Offset_byPatternTex ("Offset_byPatternTex", Range(0, 5)) = 1.5
		_Offset_byPatternTex_Timing ("Offset_byPatternTex_Timing", Range(0, 1)) = 0.85
		_LoopCicle ("LoopCicle", Range(1, 10)) = 5
		_LoopThickness ("LoopThickness", Range(0.001, 1)) = 1
		_LoopThickness_Pattern ("LoopThickness_Pattern", Range(0, 1)) = 0.5
		[Toggle(_USE_TIMEPARAM_ON)] _Use_TimeParam ("Use_TimeParam", Float) = 0
		_TimeParam ("TimeParam", Float) = 0
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZWrite Off
			Cull Off
			// GpuProgramID 204
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float3 texcoord1 : TEXCOORD1;
				float3 texcoord2 : TEXCOORD2;
				float4 color : COLOR0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _texcoord_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float4 _MainTex_ST;
			float _Offset_byMainTex;
			float4 _PatternTex_ST;
			float _Offset_byPatternTex;
			float _Offset_byPatternTex_Timing;
			float _Rotation;
			float _LoopCicle;
			float _LoopThickness_Pattern;
			float4 _Color;
			float _OverlayBlend_Pattern;
			float _LoopThickness;
			float _OverlayBlend_MainTex;
			float _AlphaBlend_Black;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _PatternTex;
			sampler2D _RampTex;
			sampler2D _SubTex;
			
			// Keywords: DIRECTIONAL
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp1 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                o.texcoord2.xyz = unity_ObjectToWorld._m03_m13_m23 * v.vertex.www + tmp0.xyz;
                tmp0 = tmp1.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp0 = unity_MatrixVP._m00_m10_m20_m30 * tmp1.xxxx + tmp0;
                tmp0 = unity_MatrixVP._m02_m12_m22_m32 * tmp1.zzzz + tmp0;
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp1.wwww + tmp0;
                o.texcoord.xy = v.texcoord.xy * _texcoord_ST.xy + _texcoord_ST.zw;
                tmp0.x = dot(v.normal.xyz, unity_WorldToObject._m00_m10_m20);
                tmp0.y = dot(v.normal.xyz, unity_WorldToObject._m01_m11_m21);
                tmp0.z = dot(v.normal.xyz, unity_WorldToObject._m02_m12_m22);
                tmp0.w = dot(tmp0.xyz, tmp0.xyz);
                tmp0.w = rsqrt(tmp0.w);
                o.texcoord1.xyz = tmp0.www * tmp0.xyz;
                o.color = v.color;
                return o;
			}
			// Keywords: DIRECTIONAL
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                float4 tmp3;
                float4 tmp4;
                float4 tmp5;
                float4 tmp6;
                tmp0.xy = inp.texcoord.xy - float2(0.5, 0.5);
                tmp0.z = _Rotation * 0.0174533;
                tmp1.x = sin(tmp0.z);
                tmp2.x = cos(tmp0.z);
                tmp2.y = tmp1.x;
                tmp0.x = dot(tmp0.xy, tmp2.xy);
                tmp0.x = tmp0.x + _Time.y;
                tmp0.x = tmp0.x + 0.5;
                tmp0.x = tmp0.x / _LoopCicle;
                tmp0.yz = inp.texcoord.xy * _PatternTex_ST.xy + _PatternTex_ST.zw;
                tmp1 = tex2D(_PatternTex, tmp0.yz);
                tmp0.yzw = tmp1.xyz - float3(1.0, 1.0, 1.0);
                tmp0.yzw = _Offset_byPatternTex.xxx * tmp0.yzw + float3(1.0, 1.0, 1.0);
                tmp1.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp2 = tex2D(_MainTex, tmp1.xy);
                tmp1 = tex2D(_SubTex, tmp1.xy);
                tmp1.xyz = saturate(tmp1.xyz);
                tmp3.xyz = tmp2.xyz * _Offset_byMainTex.xxx;
                tmp0.yzw = tmp3.xyz * tmp0.yzw + _Offset_byPatternTex_Timing.xxx;
                tmp0.yzw = tmp0.xxx + tmp0.yzw;
                tmp3.xyz = tmp2.xyz * _Offset_byMainTex.xxx + tmp0.xxx;
                tmp3.xyz = frac(tmp3.xyz);
                tmp3.xyz = float3(1.0, 1.0, 1.0) - tmp3.xyz;
                tmp3.xyz = tmp3.xyz * _LoopCicle.xxx;
                tmp3.xyz = saturate(tmp3.xyz / _LoopThickness.xxx);
                tmp0.xyz = frac(tmp0.yzw);
                tmp0.xyz = float3(1.0, 1.0, 1.0) - tmp0.xyz;
                tmp0.xyz = tmp0.xyz * _LoopCicle.xxx;
                tmp0.xyz = saturate(tmp0.xyz / _LoopThickness_Pattern.xxx);
                tmp0.w = 0.5;
                tmp4 = tex2D(_RampTex, tmp0.xw);
                tmp5 = tex2D(_RampTex, tmp0.yw);
                tmp0 = tex2D(_RampTex, tmp0.zw);
                tmp1.w = tmp4.w + tmp5.w;
                tmp0.x = tmp4.x;
                tmp0.y = tmp5.y;
                tmp0.w = tmp0.w + tmp1.w;
                tmp0.xyz = tmp0.xyz * _Color.xyz + float3(-0.5019608, -0.5019608, -0.5019608);
                tmp0.w = tmp0.w * 0.3333333;
                tmp3.w = 0.5;
                tmp4 = tex2D(_RampTex, tmp3.xw);
                tmp5 = tex2D(_RampTex, tmp3.yw);
                tmp3 = tex2D(_RampTex, tmp3.zw);
                tmp1.w = tmp4.w + tmp5.w;
                tmp3.x = tmp4.x;
                tmp3.y = tmp5.y;
                tmp1.w = tmp3.w + tmp1.w;
                tmp3.xyz = tmp3.xyz * _Color.xyz + float3(-0.5019608, -0.5019608, -0.5019608);
                tmp1.w = tmp1.w * 0.3333333;
                tmp3.w = max(tmp0.w, tmp1.w);
                tmp0.w = tmp0.w * _OverlayBlend_Pattern;
                tmp0.xyz = tmp0.www * tmp0.xyz + float3(0.5019608, 0.5019608, 0.5019608);
                tmp0.w = tmp1.w * _OverlayBlend_MainTex;
                tmp3.xyz = tmp0.www * tmp3.xyz + float3(0.5019608, 0.5019608, 0.5019608);
                tmp4 = tmp2 * inp.color;
                tmp4.xyz = tmp3.www * -tmp4.xyz + tmp4.xyz;
                o.sv_target.w = tmp4.w;
                tmp4.xyz = tmp4.xyz - tmp2.xyz;
                tmp4.xyz = _AlphaBlend_Black.xxx * tmp4.xyz + tmp2.xyz;
                tmp5.xyz = float3(1.0, 1.0, 1.0) - tmp4.xyz;
                tmp5.xyz = tmp5.xyz + tmp5.xyz;
                tmp6.xyz = float3(1.0, 1.0, 1.0) - tmp3.xyz;
                tmp3.xyz = tmp3.xyz * tmp4.xyz;
                tmp4.xyz = tmp4.xyz > float3(0.5, 0.5, 0.5);
                tmp3.xyz = tmp3.xyz + tmp3.xyz;
                tmp5.xyz = -tmp5.xyz * tmp6.xyz + float3(1.0, 1.0, 1.0);
                tmp3.xyz = saturate(tmp4.xyz ? tmp5.xyz : tmp3.xyz);
                tmp4.xyz = float3(1.0, 1.0, 1.0) - tmp3.xyz;
                tmp4.xyz = tmp4.xyz + tmp4.xyz;
                tmp5.xyz = float3(1.0, 1.0, 1.0) - tmp0.xyz;
                tmp0.xyz = tmp0.xyz * tmp3.xyz;
                tmp3.xyz = tmp3.xyz > float3(0.5, 0.5, 0.5);
                tmp0.xyz = tmp0.xyz + tmp0.xyz;
                tmp4.xyz = -tmp4.xyz * tmp5.xyz + float3(1.0, 1.0, 1.0);
                tmp0.xyz = saturate(tmp3.xyz ? tmp4.xyz : tmp0.xyz);
                tmp2.xyz = tmp2.xyz - tmp0.xyz;
                o.sv_target.xyz = tmp1.xyz * tmp2.xyz + tmp0.xyz;
                return o;
			}
			ENDCG
		}
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "LIGHTMODE" = "FORWARDADD" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
			Blend SrcAlpha One, SrcAlpha One
			ColorMask RGB
			ZWrite Off
			Cull Off
			// GpuProgramID 90657
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float3 texcoord1 : TEXCOORD1;
				float3 texcoord2 : TEXCOORD2;
				float4 color : COLOR0;
				float3 texcoord3 : TEXCOORD3;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4x4 unity_WorldToLight;
			float4 _texcoord_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float4 _MainTex_ST;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			
			// Keywords: POINT
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp1 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                tmp2 = tmp1.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp2 = unity_MatrixVP._m00_m10_m20_m30 * tmp1.xxxx + tmp2;
                tmp2 = unity_MatrixVP._m02_m12_m22_m32 * tmp1.zzzz + tmp2;
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp1.wwww + tmp2;
                o.texcoord.xy = v.texcoord.xy * _texcoord_ST.xy + _texcoord_ST.zw;
                tmp1.x = dot(v.normal.xyz, unity_WorldToObject._m00_m10_m20);
                tmp1.y = dot(v.normal.xyz, unity_WorldToObject._m01_m11_m21);
                tmp1.z = dot(v.normal.xyz, unity_WorldToObject._m02_m12_m22);
                tmp1.w = dot(tmp1.xyz, tmp1.xyz);
                tmp1.w = rsqrt(tmp1.w);
                o.texcoord1.xyz = tmp1.www * tmp1.xyz;
                o.texcoord2.xyz = unity_ObjectToWorld._m03_m13_m23 * v.vertex.www + tmp0.xyz;
                tmp0 = unity_ObjectToWorld._m03_m13_m23_m33 * v.vertex.wwww + tmp0;
                o.color = v.color;
                tmp1.xyz = tmp0.yyy * unity_WorldToLight._m01_m11_m21;
                tmp1.xyz = unity_WorldToLight._m00_m10_m20 * tmp0.xxx + tmp1.xyz;
                tmp0.xyz = unity_WorldToLight._m02_m12_m22 * tmp0.zzz + tmp1.xyz;
                o.texcoord3.xyz = unity_WorldToLight._m03_m13_m23 * tmp0.www + tmp0.xyz;
                return o;
			}
			// Keywords: POINT
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                tmp0.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp0 = tex2D(_MainTex, tmp0.xy);
                o.sv_target.w = tmp0.w * inp.color.w;
                o.sv_target.xyz = float3(0.0, 0.0, 0.0);
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ASEMaterialInspector"
}