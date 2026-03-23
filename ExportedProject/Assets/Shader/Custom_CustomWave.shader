Shader "Custom/CustomWave" {
	Properties {
		[PreRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		[HideInInspector] _FillAmount ("FillAmount", Float) = 0
		[HideInInspector] _Timer ("Normalize Timer", Float) = 0
		[HideInInspector] _Lerp ("Lerp", Float) = 0.01
		_EdgeTex ("Edge Texture", 2D) = "white" {}
		[HideInInspector] _EdgeColor ("Edge Color", Color) = (0,0,0,0)
		[HideInInspector] _EdgeWidth ("Edge Width", Float) = 0
		[HideInInspector] _EdgePower ("Edge Power", Float) = 0
		[MaterialToggle] _AddOn ("Add On", Float) = 0
		_AddColor ("AddColor", Color) = (0,0,0,1)
		[KeywordEnum(Up, Bottom, Left, Right)] _Wave ("Direction", Float) = 0
		[Space] _SrcBlend ("_SrcBlend", Float) = 5
		_DstBlend ("_DstBlend", Float) = 10
		_BlendOp ("_BlendOp", Float) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	SubShader {
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend Zero Zero, Zero Zero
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
			GpuProgramID 43140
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
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _Color;
			// $Globals ConstantBuffers for Fragment Shader
			float _AddOn;
			float _EdgeWidth;
			float _EdgePower;
			float4 _EdgeColor;
			float4 _AddColor;
			float4 _TextureSampleAdd;
			float4 _ClipRect;
			float _FillAmount;
			float _Lerp;
			float _Timer;
			int _arrayLength;
			float _amplitudeArray[5];
			float _frequencyArray[5];
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			
			// Keywords: _EDGE_COLOR _WAVE_UP _TILE_UV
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
                o.color = v.color * _Color;
                o.texcoord.xy = v.texcoord.xy;
                o.texcoord1 = v.vertex;
                return o;
			}
			// Keywords: _EDGE_COLOR _WAVE_UP _TILE_UV
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0 = tex2D(_MainTex, inp.texcoord.xy);
                tmp0 = tmp0 + _TextureSampleAdd;
                tmp0 = tmp0 * inp.color;
                tmp1.xy = float2(0.0, 0.0);
                for (int i = tmp1.y; i < _arrayLength; i += 1) {
                    tmp1.z = inp.texcoord.x * _frequencyArray[i] + _Timer;
                    tmp1.z = sin(tmp1.z);
                    tmp1.x = _amplitudeArray[i] * tmp1.z + tmp1.x;
                }
                tmp1.x = tmp1.x + _FillAmount;
                tmp1.x = tmp1.x - inp.texcoord.y;
                tmp1.y = saturate(tmp1.x / _Lerp);
                tmp1.x = saturate(tmp1.x / _EdgeWidth);
                tmp1.x = 1.0 - tmp1.x;
                tmp1.x = log(tmp1.x);
                tmp1.x = tmp1.x * _EdgePower;
                tmp1.x = exp(tmp1.x);
                tmp0.xyz = _EdgeColor.xyz * tmp1.xxx + tmp0.xyz;
                tmp1.xz = inp.texcoord1.xy >= _ClipRect.xy;
                tmp1.xz = tmp1.xz ? 1.0 : 0.0;
                tmp2.xy = _ClipRect.zw >= inp.texcoord1.xy;
                tmp2.xy = tmp2.xy ? 1.0 : 0.0;
                tmp1.xz = tmp1.xz * tmp2.xy;
                tmp1.x = tmp1.z * tmp1.x;
                tmp1.x = tmp1.y * tmp1.x;
                o.sv_target.w = tmp0.w * tmp1.x;
                tmp0.w = _AddOn > 0.0;
                tmp1.xyz = tmp0.xyz + _AddColor.xyz;
                o.sv_target.xyz = tmp0.www ? tmp1.xyz : tmp0.xyz;
                return o;
			}
			ENDCG
		}
	}
}