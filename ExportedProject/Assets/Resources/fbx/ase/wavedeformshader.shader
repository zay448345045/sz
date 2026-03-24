// Upgrade NOTE: replaced 'glstate_matrix_projection' with 'UNITY_MATRIX_P'

Shader "WaveDeformShader_v1.1" {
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
		[Toggle( _USEDEFORMTEXTURE_ON )] _UseDeformTexture ("_UseDeformTexture", Float) = 1
		[Toggle( _USE1DTEXTURE_ON )] _Use1DTexture ("_Use1DTexture", Float) = 0
		_DeformTilling ("_DeformTilling", Vector) = (1,1,0,0)
		_AmplitudeWave ("_AmplitudeWave", Range(0, 1)) = 0.15
		_DirectionWave ("_DirectionWave", Vector) = (1,0.2,0,0)
		[Toggle( _USEDIGREE_ON )] _UseDigree ("_UseDigree", Float) = 1
		_DegreeWave ("_DegreeWave", Range(0, 360)) = 0
		_Speed ("_SpeedWave", Range(-10, 10)) = 2
		_FrequencyWave ("_FrequencyWave", Range(10, 40)) = 10
		_PhaseWave ("_PhaseWave", Range(-6.283, 6.283)) = 0
		_LineGradationTexture ("_LineGradationTexture", 2D) = "white" {}
		_LineGradationDegreen ("_LineGradationDegreen", Range(0, 360)) = 0
		_ColorGlowInner1 ("_LineGradationA", Color) = (1,0.8941177,0.9960785,1)
		_ColorGlowInner2 ("_LineGradationB", Color) = (1,0.6117647,0.8666667,1)
		_LineGradationStretch ("_LineGradationStretch", Vector) = (1,1,0,0)
		_SpeedLineGradation ("_SpeedLineGradation", Range(-10, 10)) = 1
		_ColorShadow ("_ColorShadow", Color) = (1,0.135849,0.9090008,0)
		_ColorGlowInner ("_ColorGlowInner", Color) = (1,1,1,0)
		_1DDeformTexture ("_1DDeformTexture", 2D) = "white" {}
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
			// GpuProgramID 23524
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
			float4 _ColorShadow;
			float2 _DirectionWave;
			float _AmplitudeWave;
			float _FrequencyWave;
			float _Speed;
			float _PhaseWave;
			float4 _ColorGlowInner1;
			float4 _ColorGlowInner2;
			float _SpeedLineGradation;
			float2 _LineGradationStretch;
			float _LineGradationDegreen;
			float4 _ColorGlowInner;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _LineGradationTexture;
			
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
                tmp0.xy = inp.texcoord.xy * _LineGradationStretch + float2(-0.5, -0.5);
                tmp0.z = _LineGradationDegreen * 0.0174533;
                tmp1.x = sin(tmp0.z);
                tmp2.x = cos(tmp0.z);
                tmp2.y = tmp1.x;
                tmp0.x = dot(tmp0.xy, tmp2.xy);
                tmp0.x = tmp0.x + 0.5;
                tmp0.x = _Time.y * _SpeedLineGradation + tmp0.x;
                tmp0.x = sin(tmp0.x);
                tmp0.y = 0.5;
                tmp0 = tex2D(_LineGradationTexture, tmp0.xy);
                tmp0.yzw = _ColorGlowInner2.xyz - _ColorGlowInner1.xyz;
                tmp0.xyz = tmp0.xxx * tmp0.yzw + _ColorGlowInner1.xyz;
                tmp0.xyz = tmp0.xyz - _ColorShadow.xyz;
                tmp0.w = _Speed * _Time.y;
                tmp1.x = dot(_DirectionWave, _DirectionWave);
                tmp1.x = rsqrt(tmp1.x);
                tmp1.xy = tmp1.xx * _DirectionWave;
                tmp1.w = dot(inp.texcoord.xy, tmp1.xy);
                tmp0.w = tmp1.w * _FrequencyWave + tmp0.w;
                tmp0.w = tmp0.w + _PhaseWave;
                tmp0.w = sin(tmp0.w);
                tmp0.w = tmp0.w * _AmplitudeWave;
                tmp1.z = -tmp1.y;
                tmp1.xy = tmp1.zx * tmp0.ww + inp.texcoord.xy;
                tmp1 = tex2D(_MainTex, tmp1.xy);
                tmp0.xyz = tmp1.yyy * tmp0.xyz + _ColorShadow.xyz;
                tmp2.xyz = _ColorGlowInner.xyz - tmp0.xyz;
                tmp0.xyz = tmp1.xxx * tmp2.xyz + tmp0.xyz;
                tmp0.w = saturate(_ColorShadow.w * tmp1.z + tmp1.y);
                tmp0.xyz = tmp0.xyz * inp.color.xyz;
                o.sv_target.xyz = tmp0.www * tmp0.xyz;
                o.sv_target.w = tmp0.w;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}