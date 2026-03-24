Shader "RD3FX/FX/mm/FX_HalftoneTransition_Center" {
	Properties {
		[HideInInspector] _MainTex ("MainTex", 2D) = "white" {}
		_HalftoneBGColor ("Halftone BG Color", Color) = (0.9843137,0.8941177,0.1490196,1)
		_HalftoneColor ("Halftone Color", Color) = (0.4823529,0.8784314,0.7137255,1)
		[Toggle] _ColorReverse ("Color Reverse", Float) = 1
		[Toggle] _CircleTransition ("Circle Transition", Float) = 1
		[Toggle] _PatternMask ("Pattern Mask", Float) = 1
		[Toggle] _PatternMaskReverse ("Pattern Mask Reverse", Float) = 0
		[Toggle] _HalftoneScaleReverse ("Halftone Scale Reverse", Float) = 0
		_HalftoneFillAmount ("Halftone Fill Amount", Range(-1, 1)) = 0
		_HalftoneDirection ("Halftone Direction", Range(0, 360)) = 0
		_HalftoneCount ("Halftone Count", Range(1, 100)) = 1
		_HalftoneRange ("Halftone Range", Range(0, 1)) = 0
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
			// GpuProgramID 55215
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
			float _ColorReverse;
			float4 _MainTex_ST;
			float4 _HalftoneColor;
			float4 _HalftoneBGColor;
			float _HalftoneScaleReverse;
			float _HalftoneRange;
			float _CircleTransition;
			float _HalftoneDirection;
			float _HalftoneFillAmount;
			float _HalftoneCount;
			float _PatternMask;
			float _PatternMaskReverse;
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
                tmp0.xy = _HalftoneRange.xx * float2(0.5, 0.5) + float2(0.001, -0.001);
                tmp0.x = 1.0 - tmp0.x;
                tmp0.x = tmp0.x - tmp0.y;
                tmp0.x = 1.0 / tmp0.x;
                tmp0.z = _HalftoneDirection * 0.0174533;
                tmp1.x = sin(tmp0.z);
                tmp2.x = cos(tmp0.z);
                tmp3.x = -tmp1.x;
                tmp0.zw = inp.texcoord.xy - float2(0.5, 0.5);
                tmp3.y = tmp2.x;
                tmp3.z = tmp1.x;
                tmp1.x = dot(tmp0.xy, tmp3.xy);
                tmp1.y = dot(tmp0.xy, tmp3.xy);
                tmp0.z = dot(tmp1.xy, tmp1.xy);
                tmp0.z = sqrt(tmp0.z);
                tmp0.z = min(tmp0.z, 1.0);
                tmp0.z = tmp0.z + _HalftoneFillAmount;
                tmp0.w = saturate(tmp1.x + 0.5);
                tmp0.w = tmp0.w + _HalftoneFillAmount;
                tmp1.zw = float2(_HalftoneScaleReverse.x, _CircleTransition.x) != float2(0.0, 0.0);
                tmp0.z = tmp1.z ? tmp0.z : tmp0.w;
                tmp0.y = tmp0.z - tmp0.y;
                tmp0.x = saturate(tmp0.x * tmp0.y);
                tmp0.y = tmp0.x * -2.0 + 3.0;
                tmp0.x = tmp0.x * tmp0.x;
                tmp0.x = tmp0.x * tmp0.y;
                tmp0.x = min(tmp0.x, 1.0);
                tmp0.y = 1.0 - tmp0.x;
                tmp0.xy = tmp0.xy * float2(0.5, 0.5);
                tmp0.zw = tmp1.xy * _HalftoneCount.xx + float2(0.5, 0.5);
                tmp1.xy = tmp1.xy * _HalftoneCount.xx;
                tmp1.xy = frac(tmp1.xy);
                tmp1.xy = tmp1.xy - float2(0.5, 0.5);
                tmp1.x = dot(tmp1.xy, tmp1.xy);
                tmp1.x = sqrt(tmp1.x);
                tmp0.zw = frac(tmp0.zw);
                tmp0.zw = tmp0.zw - float2(0.5, 0.5);
                tmp0.z = dot(tmp0.xy, tmp0.xy);
                tmp0.z = sqrt(tmp0.z);
                tmp0.w = tmp0.z >= tmp0.y;
                tmp0.y = tmp1.x >= tmp0.y;
                tmp1.x = tmp1.x >= tmp0.x;
                tmp0.x = tmp0.z >= tmp0.x;
                tmp0.xy = tmp0.xy ? 1.0 : 0.0;
                tmp0.z = tmp1.x ? 1.0 : 0.0;
                tmp0.x = tmp0.z * tmp0.x;
                tmp0.z = tmp0.w ? 1.0 : 0.0;
                tmp0.y = -tmp0.z * tmp0.y + 1.0;
                tmp0.zw = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp2 = tex2D(_MainTex, tmp0.zw);
                tmp0.z = tmp0.x * tmp2.w;
                tmp0.x = tmp1.w ? tmp0.y : tmp0.x;
                tmp0.z = tmp0.z * inp.color.w;
                tmp0.z = tmp0.z * _HalftoneBGColor.w;
                tmp0.z = tmp0.z * _HalftoneColor.w;
                tmp0.y = tmp1.w ? tmp0.y : tmp0.z;
                tmp0.z = 1.0 - tmp0.y;
                tmp1.xy = float2(_PatternMask.x, _PatternMaskReverse.x) != float2(0.0, 0.0);
                tmp0.y = tmp1.y ? tmp0.z : tmp0.y;
                tmp0.z = tmp2.w * inp.color.w;
                tmp0.z = tmp0.z * _HalftoneColor.w;
                tmp0.z = tmp0.z * _HalftoneBGColor.w;
                o.sv_target.w = tmp1.x ? tmp0.y : tmp0.z;
                tmp0.yzw = _HalftoneColor.xyz - _HalftoneBGColor.xyz;
                tmp0.yzw = tmp0.xxx * tmp0.yzw + _HalftoneBGColor.xyz;
                tmp0.yzw = tmp0.yzw * tmp2.xyz;
                tmp0.yzw = tmp0.yzw * inp.color.xyz;
                tmp1.xyz = _HalftoneBGColor.xyz - _HalftoneColor.xyz;
                tmp1.xyz = tmp0.xxx * tmp1.xyz + _HalftoneColor.xyz;
                tmp1.xyz = tmp1.xyz * tmp2.xyz;
                tmp1.xyz = tmp1.xyz * inp.color.xyz;
                tmp0.x = _ColorReverse != 0.0;
                o.sv_target.xyz = tmp0.xxx ? tmp0.yzw : tmp1.xyz;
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
			// GpuProgramID 122463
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
			float4 _HalftoneColor;
			float4 _HalftoneBGColor;
			float _HalftoneScaleReverse;
			float _HalftoneRange;
			float _CircleTransition;
			float _HalftoneDirection;
			float _HalftoneFillAmount;
			float _HalftoneCount;
			float _PatternMask;
			float _PatternMaskReverse;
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
                float4 tmp1;
                float4 tmp2;
                float4 tmp3;
                tmp0.xy = _HalftoneRange.xx * float2(0.5, 0.5) + float2(0.001, -0.001);
                tmp0.x = 1.0 - tmp0.x;
                tmp0.x = tmp0.x - tmp0.y;
                tmp0.x = 1.0 / tmp0.x;
                tmp0.z = _HalftoneDirection * 0.0174533;
                tmp1.x = sin(tmp0.z);
                tmp2.x = cos(tmp0.z);
                tmp3.x = -tmp1.x;
                tmp0.zw = inp.texcoord.xy - float2(0.5, 0.5);
                tmp3.y = tmp2.x;
                tmp3.z = tmp1.x;
                tmp1.x = dot(tmp0.xy, tmp3.xy);
                tmp1.y = dot(tmp0.xy, tmp3.xy);
                tmp0.z = dot(tmp1.xy, tmp1.xy);
                tmp0.z = sqrt(tmp0.z);
                tmp0.z = min(tmp0.z, 1.0);
                tmp0.z = tmp0.z + _HalftoneFillAmount;
                tmp0.w = saturate(tmp1.x + 0.5);
                tmp0.w = tmp0.w + _HalftoneFillAmount;
                tmp1.zw = float2(_HalftoneScaleReverse.x, _CircleTransition.x) != float2(0.0, 0.0);
                tmp0.z = tmp1.z ? tmp0.z : tmp0.w;
                tmp0.y = tmp0.z - tmp0.y;
                tmp0.x = saturate(tmp0.x * tmp0.y);
                tmp0.y = tmp0.x * -2.0 + 3.0;
                tmp0.x = tmp0.x * tmp0.x;
                tmp0.x = tmp0.x * tmp0.y;
                tmp0.x = min(tmp0.x, 1.0);
                tmp0.y = 1.0 - tmp0.x;
                tmp0.xy = tmp0.xy * float2(0.5, 0.5);
                tmp0.zw = tmp1.xy * _HalftoneCount.xx + float2(0.5, 0.5);
                tmp1.xy = tmp1.xy * _HalftoneCount.xx;
                tmp1.xy = frac(tmp1.xy);
                tmp1.xy = tmp1.xy - float2(0.5, 0.5);
                tmp1.x = dot(tmp1.xy, tmp1.xy);
                tmp1.x = sqrt(tmp1.x);
                tmp0.zw = frac(tmp0.zw);
                tmp0.zw = tmp0.zw - float2(0.5, 0.5);
                tmp0.z = dot(tmp0.xy, tmp0.xy);
                tmp0.z = sqrt(tmp0.z);
                tmp0.w = tmp0.z >= tmp0.y;
                tmp0.y = tmp1.x >= tmp0.y;
                tmp1.x = tmp1.x >= tmp0.x;
                tmp0.x = tmp0.z >= tmp0.x;
                tmp0.xy = tmp0.xy ? 1.0 : 0.0;
                tmp0.z = tmp1.x ? 1.0 : 0.0;
                tmp0.x = tmp0.z * tmp0.x;
                tmp0.z = tmp0.w ? 1.0 : 0.0;
                tmp0.y = -tmp0.z * tmp0.y + 1.0;
                tmp0.zw = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp2 = tex2D(_MainTex, tmp0.zw);
                tmp0.x = tmp0.x * tmp2.w;
                tmp0.z = tmp2.w * inp.color.w;
                tmp0.z = tmp0.z * _HalftoneColor.w;
                tmp0.x = tmp0.x * inp.color.w;
                tmp0.xz = tmp0.xz * _HalftoneBGColor.ww;
                tmp0.x = tmp0.x * _HalftoneColor.w;
                tmp0.x = tmp1.w ? tmp0.y : tmp0.x;
                tmp0.y = 1.0 - tmp0.x;
                tmp1.xy = float2(_PatternMask.x, _PatternMaskReverse.x) != float2(0.0, 0.0);
                tmp0.x = tmp1.y ? tmp0.y : tmp0.x;
                o.sv_target.w = tmp1.x ? tmp0.x : tmp0.z;
                o.sv_target.xyz = float3(0.0, 0.0, 0.0);
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ASEMaterialInspector"
}