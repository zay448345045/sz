Shader "RD3FX/FX/Unlit/FX_Unlit_Add_2Tex_SSM" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		_MASK_32x32 ("MASK_32x32", 2D) = "white" {}
		_Mask_Intensity ("Mask_Intensity", Range(0, 20)) = 10
		_Mask_MinusPower ("Mask_MinusPower", Range(0, 20)) = 1
		_Color_Texture ("Color_Texture", 2D) = "white" {}
		_Color_Intensity ("Color_Intensity", Range(0, 10)) = 0
		_NortsFieldMask ("NortsFieldMask", 2D) = "white" {}
		_NFMaskIntensity ("NFMaskIntensity", Range(0, 1)) = 0
		_Tex2 ("Tex2", 2D) = "white" {}
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
			Blend One One, One One
			ZWrite Off
			Cull Off
			// GpuProgramID 49436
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
			float _Exposure;
			float _Opacity;
			float4 _MASK_32x32_ST;
			float _Mask_Intensity;
			float _Mask_MinusPower;
			float4 _Color_Texture_ST;
			float _Color_Intensity;
			float4 _NortsFieldMask_ST;
			float _NFMaskIntensity;
			float4 _Tex2_ST;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _Color_Texture;
			sampler2D _MASK_32x32;
			sampler2D _NortsFieldMask;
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
                float4 tmp3;
                float4 tmp4;
                tmp0.zw = float2(-1.0, 0.6666667);
                tmp1.zw = float2(1.0, -1.0);
                tmp2.xy = _ScreenParams.zw * float2(16.0, 16.0) + float2(1.0, 14.0);
                tmp2.zw = inp.texcoord1.xy / inp.texcoord1.ww;
                tmp2.zw = tmp2.zw * float2(2.0, 2.0) + float2(-1.0, -1.0);
                tmp2.xy = tmp2.zw * tmp2.xy;
                tmp2.zw = tmp2.zw * float2(0.5, 0.5) + float2(0.5, 0.5);
                tmp2.zw = tmp2.zw * _NortsFieldMask_ST.xy + _NortsFieldMask_ST.zw;
                tmp3 = tex2D(_NortsFieldMask, tmp2.zw);
                tmp2.z = -_NFMaskIntensity * tmp3.x + 1.0;
                tmp2.z = tmp2.z * _Mask_MinusPower;
                tmp3.xy = tmp2.xy * _Color_Texture_ST.xy + _Color_Texture_ST.zw;
                tmp2.xy = tmp2.xy * _MASK_32x32_ST.xy + _MASK_32x32_ST.zw;
                tmp4 = tex2D(_MASK_32x32, tmp2.xy);
                tmp3 = tex2D(_Color_Texture, tmp3.xy);
                tmp2.x = tmp3.x >= tmp3.y;
                tmp2.x = tmp2.x ? 1.0 : 0.0;
                tmp0.xy = tmp3.yx;
                tmp1.xy = tmp3.xy - tmp0.xy;
                tmp0 = tmp2.xxxx * tmp1 + tmp0;
                tmp3.xyz = tmp0.xyw;
                tmp1.x = tmp3.w >= tmp3.x;
                tmp1.x = tmp1.x ? 1.0 : 0.0;
                tmp0.xyw = tmp3.wyx;
                tmp0 = tmp0 - tmp3;
                tmp0 = tmp1.xxxx * tmp0 + tmp3;
                tmp1.x = min(tmp0.y, tmp0.w);
                tmp1.x = tmp0.x - tmp1.x;
                tmp1.y = tmp1.x * 6.0 + 0.0;
                tmp0.y = tmp0.w - tmp0.y;
                tmp0.y = tmp0.y / tmp1.y;
                tmp0.y = tmp0.y + tmp0.z;
                tmp0.x = tmp0.x + 0.0;
                tmp0.x = tmp1.x / tmp0.x;
                tmp0.x = tmp0.x * _Color_Intensity;
                tmp0.yzw = abs(tmp0.yyy) + float3(0.0, -0.3333333, 0.3333333);
                tmp0.yzw = frac(tmp0.yzw);
                tmp0.yzw = -tmp0.yzw * float3(2.0, 2.0, 2.0) + float3(1.0, 1.0, 1.0);
                tmp0.yzw = saturate(abs(tmp0.yzw) * float3(3.0, 3.0, 3.0) + float3(-1.0, -1.0, -1.0));
                tmp0.yzw = tmp0.yzw - float3(1.0, 1.0, 1.0);
                tmp0.xyz = tmp0.xxx * tmp0.yzw + float3(1.0, 1.0, 1.0);
                tmp0.xyz = tmp4.xxx * tmp0.xyz;
                tmp0.xyz = log(tmp0.xyz);
                tmp0.xyz = tmp0.xyz * tmp2.zzz;
                tmp0.xyz = exp(tmp0.xyz);
                tmp0.xyz = tmp0.xyz - float3(1.0, 1.0, 1.0);
                tmp1.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp1 = tex2D(_MainTex, tmp1.xy);
                tmp1.xyz = tmp1.xyz * inp.color.xyz;
                tmp1.xyz = tmp1.xyz * _TintColor.xyz;
                tmp1.xyz = tmp1.xyz * inp.color.www;
                tmp1.xyz = tmp1.www * tmp1.xyz;
                tmp0.w = exp(_Exposure);
                tmp0.w = tmp0.w * _Opacity;
                tmp0.w = tmp0.w * _TintColor.w;
                tmp1.xyz = tmp0.www * tmp1.xyz;
                tmp2.xy = inp.texcoord.xy * _Tex2_ST.xy + _Tex2_ST.zw;
                tmp2 = tex2D(_Tex2, tmp2.xy);
                tmp1.xyz = tmp1.xyz * tmp2.xyz;
                tmp1.xyz = tmp2.www * tmp1.xyz;
                tmp0.xyz = _Mask_Intensity.xxx * tmp0.xyz + tmp1.xyz;
                tmp0.xyz = max(tmp0.xyz, float3(0.0, 0.0, 0.0));
                o.sv_target.xyz = min(tmp0.xyz, float3(100.0, 100.0, 100.0));
                o.sv_target.w = 1.0;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}