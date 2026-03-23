Shader "MAI2/UI/MultiImage" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_MaskTex ("Mask Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_AddColor ("AddColor", Color) = (0,0,0,1)
		_FillColor ("Fill Color", Color) = (0,0,0,0)
		[MaterialToggle] _AddOn ("Add On", Float) = 0
		[MaterialToggle] _FillOn ("Fill On", Float) = 0
		[MaterialToggle] _DecalMaskOn ("DM On", Float) = 0
		_SrcBlend ("_SrcBlend", Float) = 5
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
			GpuProgramID 60631
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float4 color : COLOR0;
				float4 texcoord : TEXCOORD0;
				float4 texcoord1 : TEXCOORD1;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			// $Globals ConstantBuffers for Fragment Shader
			float4 _AddColor;
			float4 _TextureSampleAdd;
			float4 _ClipRect;
			float4 _FillColor;
			float _FillOn;
			float _AddOn;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _MaskTex;
			
			// Keywords: _MODE_MASK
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
                o.color = v.color;
                o.texcoord.xy = v.texcoord.xy;
                o.texcoord.zw = v.texcoord1.xy;
                o.texcoord1 = v.vertex;
                return o;
			}
			// Keywords: _MODE_MASK
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0 = tex2D(_MainTex, inp.texcoord.xy);
                tmp0 = tmp0 + _TextureSampleAdd;
                tmp1 = -tmp0 * inp.color + _FillColor;
                tmp0 = tmp0 * inp.color;
                tmp1 = _FillOn.xxxx * tmp1 + tmp0;
                tmp1 = tmp0.wwww * tmp1;
                tmp2.xy = float2(_FillOn.x, _AddOn.x) > float2(0.0, 0.0);
                tmp0 = tmp2.xxxx ? tmp1 : tmp0;
                tmp1.xyz = tmp0.xyz + _AddColor.xyz;
                o.sv_target.xyz = tmp2.yyy ? tmp1.xyz : tmp0.xyz;
                tmp1 = tex2D(_MaskTex, inp.texcoord.zw);
                tmp0.yz = inp.texcoord1.xy >= _ClipRect.xy;
                tmp0.yz = tmp0.yz ? 1.0 : 0.0;
                tmp1.xy = _ClipRect.zw >= inp.texcoord1.xy;
                tmp1.xy = tmp1.xy ? 1.0 : 0.0;
                tmp0.xyz = tmp0.wyz * tmp1.wxy;
                tmp0.y = tmp0.z * tmp0.y;
                o.sv_target.w = tmp0.y * tmp0.x;
                return o;
			}
			ENDCG
		}
	}
}