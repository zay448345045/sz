// Upgrade NOTE: replaced 'glstate_matrix_projection' with 'UNITY_MATRIX_P'

Shader "AdvertiseTitleKira" {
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
		_Outline01_Width ("Outline01_Width", Float) = 0
		_PhaseMIN ("PhaseMIN", Float) = 0
		_PhaseMAX ("PhaseMAX", Float) = 1
		_Outline02_Width ("Outline02_Width", Float) = 0
		_Innerline_WidthMin ("Innerline_WidthMin", Float) = 0
		_Innerline_WidthMax ("Innerline_WidthMax", Float) = 0
		_Outline03_Width ("Outline03_Width", Float) = 0
		_Texture0 ("Texture 0", 2D) = "white" {}
		_InnerLinePhase ("InnerLinePhase", Range(0, 1)) = 0.6452199
		[Toggle( _USESTATICINNERLINE_ON )] _UseStaticInnerLine ("UseStaticInnerLine", Float) = 0
		[Toggle( _USEINNERLINE_ON )] _UseInnerLine ("UseInnerLine", Float) = 0
		_RotateInnerLineGradation ("RotateInnerLineGradation", Range(0, 360)) = 0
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
			// GpuProgramID 31979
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
			float _PhaseMIN;
			float _PhaseMAX;
			float4 _Texture0_ST;
			float _Outline01_Width;
			float _Outline02_Width;
			float _Outline03_Width;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _Texture0;
			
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
                tmp0 = unity_MatrixVP._m03_m13_m23_m33 * tmp0.wwww + tmp1;
                o.position = tmp0;
                o.color = v.color * _Color;
                o.texcoord.xy = v.texcoord.xy;
                o.texcoord1 = v.vertex;
                tmp0.xy = _ScreenParams.yy * UNITY_MATRIX_P._m01_m11;
                tmp0.xy = UNITY_MATRIX_P._m00_m10 * _ScreenParams.xx + tmp0.xy;
                tmp0.xy = tmp0.ww / abs(tmp0.xy);
                tmp0.xy = float2(_UIMaskSoftnessX.x, _UIMaskSoftnessY.x) * float2(0.25, 0.25) + abs(tmp0.xy);
                o.texcoord2.zw = float2(0.25, 0.25) / tmp0.xy;
                tmp0 = max(_ClipRect, float4(-20000000000.0, -20000000000.0, -20000000000.0, -20000000000.0));
                tmp0 = min(tmp0, float4(20000000000.0, 20000000000.0, 20000000000.0, 20000000000.0));
                tmp0.xy = v.vertex.xy * float2(2.0, 2.0) + -tmp0.xy;
                o.texcoord2.xy = tmp0.xy - tmp0.zw;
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
                tmp0.xy = inp.texcoord.xy - float2(0.5, 0.5);
                tmp0.xy = tmp0.xy * float2(0.8, 0.8) + float2(0.5, 0.5);
                tmp0 = tex2D(_Texture0, tmp0.xy);
                tmp0.z = saturate(tmp0.y * 21.24549);
                tmp1.xyz = tmp0.zzz * float3(-0.0313726, -0.1607843, -0.3098039) + float3(0.9960785, 0.9843138, 0.9803922);
                tmp2.xyz = float3(0.9803922, 0.9764706, 0.6431373) - tmp1.xyz;
                tmp3 = tmp0.yyyy - float4(0.0470588, 0.2647135, 0.320592, 0.4235294);
                tmp3 = saturate(tmp3 * float4(4.594223, 17.89277, 9.713698, 2.344752));
                tmp1.xyz = tmp3.xxx * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.1137255, 1.0, 0.9607844) - tmp1.xyz;
                tmp1.xyz = tmp3.yyy * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.2901961, 0.282353, 0.9921569) - tmp1.xyz;
                tmp1.xyz = tmp3.zzz * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.6235294, 0.0901961, 0.9333334) - tmp1.xyz;
                tmp1.xyz = tmp3.www * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.9607844, 0.8196079, 0.6745098) - tmp1.xyz;
                tmp0.zw = tmp0.yy - float2(0.8500038, 0.9382315);
                tmp0.zw = saturate(tmp0.zw * float2(11.33302, 16.18687));
                tmp1.xyz = tmp0.zzz * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(1.0, 1.0, 1.0) - tmp1.xyz;
                tmp1.xyz = tmp0.www * tmp2.xyz + tmp1.xyz;
                tmp0.z = sin(_Time.y);
                tmp0.z = tmp0.z + 1.0;
                tmp0.z = tmp0.z * 0.5;
                tmp0.w = _PhaseMAX - _PhaseMIN;
                tmp0.z = tmp0.z * tmp0.w + _PhaseMIN;
                tmp0.x = tmp0.x + tmp0.z;
                tmp0.x = frac(tmp0.x);
                tmp0.z = tmp0.x * 21.24549;
                tmp0.z = min(tmp0.z, 1.0);
                tmp2.xyz = tmp0.zzz * float3(-0.0313726, -0.1607843, -0.3098039) + float3(0.9960785, 0.9843138, 0.9803922);
                tmp3.xyz = float3(0.9803922, 0.9764706, 0.6431373) - tmp2.xyz;
                tmp4 = tmp0.xxxx - float4(0.0470588, 0.2647135, 0.320592, 0.4235294);
                tmp0.xz = tmp0.xx - float2(0.8500038, 0.9382315);
                tmp0.xz = tmp0.xz * float2(11.33302, 16.18687);
                tmp4 = saturate(tmp4 * float4(4.594223, 17.89277, 9.713698, 2.344752));
                tmp2.xyz = tmp4.xxx * tmp3.xyz + tmp2.xyz;
                tmp3.xyz = float3(0.1137255, 1.0, 0.9607844) - tmp2.xyz;
                tmp2.xyz = tmp4.yyy * tmp3.xyz + tmp2.xyz;
                tmp3.xyz = float3(0.2901961, 0.282353, 0.9921569) - tmp2.xyz;
                tmp2.xyz = tmp4.zzz * tmp3.xyz + tmp2.xyz;
                tmp3.xyz = float3(0.6235294, 0.0901961, 0.9333334) - tmp2.xyz;
                tmp2.xyz = tmp4.www * tmp3.xyz + tmp2.xyz;
                tmp3.xyz = float3(0.9607844, 0.8196079, 0.6745098) - tmp2.xyz;
                tmp0.x = saturate(tmp0.x);
                tmp0.z = max(tmp0.z, 0.0);
                tmp2.xyz = tmp0.xxx * tmp3.xyz + tmp2.xyz;
                tmp3.xyz = float3(1.0, 1.0, 1.0) - tmp2.xyz;
                tmp0.xzw = tmp0.zzz * tmp3.xyz + tmp2.xyz;
                tmp1.xyz = tmp1.xyz - tmp0.xzw;
                tmp0.xyz = tmp0.yyy * tmp1.xyz + tmp0.xzw;
                tmp0.xyz = tmp0.xyz - float3(0.0, 0.1764706, 0.909804);
                tmp1.xy = inp.texcoord.xy * _Texture0_ST.xy + _Texture0_ST.zw;
                tmp1 = tex2D(_Texture0, tmp1.xy);
                tmp0.xyz = tmp1.www * tmp0.xyz + float3(-1.0, -0.027451, 0.2470589);
                tmp0.w = max(tmp1.z, tmp1.w);
                tmp1.xy = -float2(_Outline01_Width.x, _Outline02_Width.x) * float2(0.5, 0.5) + tmp0.ww;
                tmp2.xyz = float3(_Outline01_Width.x, _Outline02_Width.x, _Outline03_Width.x) * float3(0.5, 0.5, 0.5);
                tmp2.xyz = float3(1.0, 1.0, 1.0) / tmp2.xyz;
                tmp1.xy = saturate(tmp1.xy * tmp2.xy);
                tmp2.xy = tmp1.xy * float2(-2.0, -2.0) + float2(3.0, 3.0);
                tmp1.xy = tmp1.xy * tmp1.xy;
                tmp1.xy = tmp1.xy * tmp2.xy;
                tmp0.xyz = tmp1.xxx * tmp0.xyz + float3(0.0, -0.7960784, -0.3372549);
                tmp0.xyz = tmp1.yyy * tmp0.xyz + float3(1.0, 1.0, 1.0);
                tmp0.w = -_Outline03_Width * 0.5 + tmp1.z;
                tmp0.w = saturate(tmp2.z * tmp0.w);
                tmp1.x = tmp0.w * -2.0 + 3.0;
                tmp0.w = tmp0.w * tmp0.w;
                tmp0.w = tmp0.w * tmp1.x;
                tmp0.w = max(tmp0.w, tmp1.w);
                o.sv_target.xyz = tmp0.www * tmp0.xyz;
                o.sv_target.w = tmp0.w;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}