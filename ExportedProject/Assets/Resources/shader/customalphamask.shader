Shader "Custom/CustomAlphaMask" {
	Properties {
		[PerRendererData] _MainTex ("Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		[Toggle] [PerRendererData] _PixelSnap ("Pixel Snap", Float) = 0
		[PerRendererData] _MaskTex ("Mask Texture", 2D) = "white" {}
		[PerRendererData] _ParentMaskTex ("Parent Mask Texutre", 2D) = "white" {}
		[PerRendererData] _Parent2MaskTex ("Parent2 Mask Texture", 2D) = "white" {}
		[PerRendererData] _StencilComp ("Stencil Comparison", Float) = 8
		[PerRendererData] _Stencil ("Stencil ID", Float) = 0
		[PerRendererData] _StencilOp ("Stencil Operation", Float) = 0
		[PerRendererData] _StencilWriteMask ("Stencil Write Mask", Float) = 255
		[PerRendererData] _StencilReadMask ("Stencil Read Mask", Float) = 255
		[PerRendererData] _ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	SubShader {
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
			ColorMask 0
			ZWrite Off
			Cull Off
			Stencil {
				ReadMask 0
				WriteMask 0
				Comp [Disabled]
				Pass Keep
				Fail Keep
				ZFail Keep
			}
			Fog {
				Mode 0
			}
			GpuProgramID 25037
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 color : COLOR0;
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
				float4 texcoord10 : TEXCOORD10;
				float2 texcoord11 : TEXCOORD11;
				float2 texcoord12 : TEXCOORD12;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4x4 _World;
			float4x4 _Parent;
			float4x4 _Parent2;
			float4 _Color;
			float _PixelSnap;
			float4 _MainTex_ST;
			float4 _MaskTex_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float4 _TextureSampleAdd;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _MaskTex;
			sampler2D _ParentMaskTex;
			sampler2D _Parent2MaskTex;
			
			// Keywords: 
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                o.color = v.color * _Color;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp1 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                tmp0 = unity_ObjectToWorld._m03_m13_m23_m33 * v.vertex.wwww + tmp0;
                tmp2 = tmp1.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp2 = unity_MatrixVP._m00_m10_m20_m30 * tmp1.xxxx + tmp2;
                tmp2 = unity_MatrixVP._m02_m12_m22_m32 * tmp1.zzzz + tmp2;
                tmp1 = unity_MatrixVP._m03_m13_m23_m33 * tmp1.wwww + tmp2;
                tmp2.xy = tmp1.xy / tmp1.ww;
                tmp2.zw = _ScreenParams.xy * float2(0.5, 0.5);
                tmp2.xy = tmp2.zw * tmp2.xy;
                tmp2.xy = round(tmp2.xy);
                tmp2.xy = tmp2.xy / tmp2.zw;
                tmp2.xy = tmp1.ww * tmp2.xy;
                tmp2.z = _PixelSnap != 0.0;
                o.position.xy = tmp2.zz ? tmp2.xy : tmp1.xy;
                o.position.zw = tmp1.zw;
                tmp1.xy = tmp0.yy * _World._m01_m11;
                tmp1.xy = _World._m00_m10 * tmp0.xx + tmp1.xy;
                tmp1.xy = _World._m02_m12 * tmp0.zz + tmp1.xy;
                tmp1.xy = _World._m03_m13 * tmp0.ww + tmp1.xy;
                tmp1.xy = tmp1.xy + float2(0.5, 0.5);
                o.texcoord1.xy = tmp1.xy * _MaskTex_ST.xy + _MaskTex_ST.zw;
                o.texcoord.xy = v.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                o.texcoord10 = v.vertex;
                tmp1.xy = tmp0.yy * _Parent._m01_m11;
                tmp1.xy = _Parent._m00_m10 * tmp0.xx + tmp1.xy;
                tmp1.xy = _Parent._m02_m12 * tmp0.zz + tmp1.xy;
                tmp1.xy = _Parent._m03_m13 * tmp0.ww + tmp1.xy;
                o.texcoord11.xy = tmp1.xy + float2(0.5, 0.5);
                tmp1.xy = tmp0.yy * _Parent2._m01_m11;
                tmp0.xy = _Parent2._m00_m10 * tmp0.xx + tmp1.xy;
                tmp0.xy = _Parent2._m02_m12 * tmp0.zz + tmp0.xy;
                tmp0.xy = _Parent2._m03_m13 * tmp0.ww + tmp0.xy;
                o.texcoord12.xy = tmp0.xy + float2(0.5, 0.5);
                return o;
			}
			// Keywords: 
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                tmp0 = tex2D(_MaskTex, inp.texcoord1.xy);
                tmp1 = tex2D(_ParentMaskTex, inp.texcoord11.xy);
                tmp0.x = tmp0.w * tmp1.w;
                tmp1 = tex2D(_Parent2MaskTex, inp.texcoord12.xy);
                tmp0.x = tmp0.x * tmp1.w;
                tmp1 = tex2D(_MainTex, inp.texcoord.xy);
                tmp1 = tmp1 + _TextureSampleAdd;
                tmp1 = tmp1 * inp.color;
                tmp0.y = tmp1.w * tmp0.x + -0.001;
                tmp0.x = tmp0.x * tmp1.w;
                o.sv_target.xyz = tmp0.xxx * tmp1.xyz;
                o.sv_target.w = tmp0.x;
                tmp0.x = tmp0.y < 0.0;
                if (tmp0.x) {
                    discard;
                }
                return o;
			}
			ENDCG
		}
	}
}