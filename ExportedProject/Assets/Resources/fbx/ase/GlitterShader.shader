// Upgrade NOTE: replaced 'glstate_matrix_projection' with 'UNITY_MATRIX_P'

Shader "GlitterShader" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
		_GlitterSize1isMostBig ("GlitterSize(1isMostBig", Float) = 12
		_BaseVoiseSize1isMostBig ("BaseVoiseSize(1isMostBig", Float) = 12
		_GlitterContrast ("GlitterContrast", Range(0.01, 1)) = 0.3
		_Tex_RGBDirectionalGlitter ("Tex_RGBDirectionalGlitter", 2D) = "white" {}
		_Tex_BaseGlitter ("Tex_BaseGlitter", 2D) = "white" {}
		[Toggle( _USEBASEGLITTER_ON )] _UseBaseGlitter ("UseBaseGlitter", Float) = 0
		[Toggle( _USESCREENPOSITION_ON )] _UseScreenPosition ("UseScreenPosition", Float) = 1
		_BlendBalance ("BlendBalance", Float) = 0.8
		_PixelPatternScale ("PixelPatternScale", Float) = 1
		[HideInInspector] _texcoord ("", 2D) = "white" {}
	}
	SubShader {
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Name "Default"
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
			ColorMask 0
			ZWrite Off
			Cull Off
			Stencil {
				ReadMask 0
				WriteMask 0
				Comp Off
				Pass Keep
				Fail Keep
				ZFail Keep
			}
			// GpuProgramID 51869
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float4 color : COLOR0;
				float2 texcoord : TEXCOORD0;
				float4 texcoord1 : TEXCOORD1;
				float4 texcoord2 : TEXCOORD2;
				float4 texcoord3 : TEXCOORD3;
				float4 texcoord4 : TEXCOORD4;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _Color;
			float4 _ClipRect;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			// $Globals ConstantBuffers for Fragment Shader
			float4 _MainTex_ST;
			float _GlitterSize1isMostBig;
			float _PixelPatternScale;
			float _GlitterContrast;
			float _BlendBalance;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _Tex_RGBDirectionalGlitter;
			
			// Keywords: 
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
                o.texcoord4.xyz = tmp0.xyz;
                o.position = tmp1;
                o.color = v.color * _Color;
                o.texcoord.xy = v.texcoord.xy;
                o.texcoord1 = v.vertex;
                tmp0 = max(_ClipRect, float4(-20000000000.0, -20000000000.0, -20000000000.0, -20000000000.0));
                tmp0 = min(tmp0, float4(20000000000.0, 20000000000.0, 20000000000.0, 20000000000.0));
                tmp0.xy = v.vertex.xy * float2(2.0, 2.0) + -tmp0.xy;
                o.texcoord2.xy = tmp0.xy - tmp0.zw;
                tmp0.xy = _ScreenParams.yy * UNITY_MATRIX_P._m01_m11;
                tmp0.xy = UNITY_MATRIX_P._m00_m10 * _ScreenParams.xx + tmp0.xy;
                tmp0.xy = tmp1.ww / abs(tmp0.xy);
                tmp0.xy = float2(_UIMaskSoftnessX.x, _UIMaskSoftnessY.x) * float2(0.25, 0.25) + abs(tmp0.xy);
                o.texcoord2.zw = float2(0.25, 0.25) / tmp0.xy;
                tmp0.x = tmp1.y * _ProjectionParams.x;
                tmp0.w = tmp0.x * 0.5;
                tmp0.xz = tmp1.xw * float2(0.5, 0.5);
                o.texcoord3.zw = tmp1.zw;
                o.texcoord3.xy = tmp0.zz + tmp0.xw;
                o.texcoord4.w = 0.0;
                return o;
			}
			// Keywords: 
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                float4 tmp3;
                float4 tmp4;
                tmp0.zw = float2(-1.0, 0.6666667);
                tmp1.zw = float2(1.0, -1.0);
                tmp2.x = log(inp.texcoord.y);
                tmp2.x = tmp2.x * 2.59;
                tmp2.x = exp(tmp2.x);
                tmp2.xyz = tmp2.xxx * float3(0.0156862, 0.2588235, -0.3529412) + float3(0.9411765, 0.6666667, 1.0);
                tmp2.w = tmp2.y >= tmp2.z;
                tmp2.w = tmp2.w ? 1.0 : 0.0;
                tmp0.xy = tmp2.zy;
                tmp1.xy = tmp2.yz - tmp0.xy;
                tmp0 = tmp2.wwww * tmp1.xywz + tmp0.xywz;
                tmp1.z = tmp0.w;
                tmp2.w = tmp2.x >= tmp0.x;
                tmp2.w = tmp2.w ? 1.0 : 0.0;
                tmp0.w = tmp2.x;
                tmp1.xyw = tmp0.wyx;
                tmp1 = tmp1 - tmp0;
                tmp0 = tmp2.wwww * tmp1 + tmp0;
                tmp1.x = min(tmp0.y, tmp0.w);
                tmp1.x = tmp0.x - tmp1.x;
                tmp1.y = tmp1.x * 6.0 + 0.0;
                tmp0.y = tmp0.w - tmp0.y;
                tmp0.y = tmp0.y / tmp1.y;
                tmp0.y = tmp0.y + tmp0.z;
                tmp0.xz = tmp0.xx + float2(0.0, 0.11);
                tmp0.y = _Time.y * 0.6 + abs(tmp0.y);
                tmp0.y = frac(tmp0.y);
                tmp1.yzw = tmp0.yyy + float3(1.0, 0.6666667, 0.3333333);
                tmp1.yzw = frac(tmp1.yzw);
                tmp1.yzw = tmp1.yzw * float3(6.0, 6.0, 6.0) + float3(-3.0, -3.0, -3.0);
                tmp1.yzw = saturate(abs(tmp1.yzw) - float3(1.0, 1.0, 1.0));
                tmp1.yzw = tmp1.yzw - float3(1.0, 1.0, 1.0);
                tmp0.x = tmp1.x / tmp0.x;
                tmp0.xyw = tmp0.xxx * tmp1.yzw + float3(1.0, 1.0, 1.0);
                tmp0.xyz = tmp0.zzz * tmp0.xyw + -tmp2.xyz;
                tmp1.zw = float2(-1.0, 0.6666667);
                tmp3.zw = float2(1.0, -1.0);
                tmp4.xy = inp.texcoord1.xy * _PixelPatternScale.xx;
                tmp4.xy = frac(tmp4.xy);
                tmp4.xy = tmp4.xy * _GlitterSize1isMostBig.xx;
                tmp4.xy = frac(tmp4.xy);
                tmp4 = tex2D(_Tex_RGBDirectionalGlitter, tmp4.xy);
                tmp0.w = tmp4.y >= tmp4.z;
                tmp0.w = tmp0.w ? 1.0 : 0.0;
                tmp1.xy = tmp4.zy;
                tmp3.xy = tmp4.yz - tmp1.xy;
                tmp1 = tmp0.wwww * tmp3.xywz + tmp1.xywz;
                tmp0.w = tmp4.x >= tmp1.x;
                tmp0.w = tmp0.w ? 1.0 : 0.0;
                tmp3.z = tmp1.w;
                tmp1.w = tmp4.x;
                tmp4 = tmp4 - float4(0.2, 0.2, 0.2, 0.2);
                tmp3.xyw = tmp1.wyx;
                tmp3 = tmp3 - tmp1;
                tmp1 = tmp0.wwww * tmp3 + tmp1;
                tmp0.w = min(tmp1.y, tmp1.w);
                tmp0.w = tmp1.x - tmp0.w;
                tmp0.w = tmp0.w * 6.0 + 0.0;
                tmp1.y = tmp1.w - tmp1.y;
                tmp0.w = tmp1.y / tmp0.w;
                tmp0.w = tmp0.w + tmp1.z;
                tmp0.w = _Time.y * 0.5 + abs(tmp0.w);
                tmp0.w = frac(tmp0.w);
                tmp1.yzw = tmp0.www + float3(1.0, 0.6666667, 0.3333333);
                tmp1.yzw = frac(tmp1.yzw);
                tmp1.yzw = tmp1.yzw * float3(6.0, 6.0, 6.0) + float3(-3.0, -3.0, -3.0);
                tmp1.yzw = saturate(abs(tmp1.yzw) - float3(1.0, 1.0, 1.0));
                tmp1.xyz = tmp1.xxx * tmp1.yzw + -_GlitterContrast.xxx;
                tmp0.w = dot(tmp1.xyz, tmp1.xyz);
                tmp0.w = rsqrt(tmp0.w);
                tmp1.xyz = tmp0.www * tmp1.xyz;
                tmp0.w = dot(tmp4, tmp4);
                tmp0.w = rsqrt(tmp0.w);
                tmp3.xyz = -tmp4.xyz * tmp0.www + float3(1.0, 1.0, 1.0);
                tmp0.w = saturate(dot(tmp1.xyz, tmp3.xyz));
                tmp0.w = tmp0.w - 1.0;
                tmp1.w = tmp0.w * 2.0 + 3.0;
                tmp0.w = tmp0.w * tmp0.w;
                tmp0.w = tmp0.w * tmp1.w;
                tmp0.xyz = tmp0.www * tmp0.xyz + tmp2.xyz;
                tmp2.xyz = tmp1.xyz * float3(0.4, 0.4, 0.4) + tmp0.xyz;
                tmp0.xyz = tmp0.xyz - tmp2.xyz;
                tmp3.xyz = _WorldSpaceCameraPos - inp.texcoord4.xyz;
                tmp0.w = dot(tmp3.xyz, tmp3.xyz);
                tmp0.w = rsqrt(tmp0.w);
                tmp3.xyz = -tmp3.xyz * tmp0.www + float3(1.0, 1.0, 1.0);
                tmp0.w = saturate(dot(tmp1.xyz, tmp3.xyz));
                tmp0.w = tmp0.w - 0.6;
                tmp0.w = saturate(tmp0.w * 3.333334);
                tmp1.x = tmp0.w * -2.0 + 3.0;
                tmp0.w = tmp0.w * tmp0.w;
                tmp0.w = tmp0.w * tmp1.x;
                tmp0.xyz = tmp0.www * tmp0.xyz + tmp2.xyz;
                tmp1.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp1 = tex2D(_MainTex, tmp1.xy);
                tmp0.xyz = tmp0.xyz - tmp1.xyz;
                tmp0.xyz = _BlendBalance.xxx * tmp0.xyz + tmp1.xyz;
                o.sv_target.xyz = tmp1.www * tmp0.xyz;
                o.sv_target.w = tmp1.w;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}