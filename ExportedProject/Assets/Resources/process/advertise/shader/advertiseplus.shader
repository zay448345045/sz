// Upgrade NOTE: replaced 'glstate_matrix_projection' with 'UNITY_MATRIX_P'

Shader "AdvertiseTitlePlus" {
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
		_FrequencyWaveR ("_FrequencyWave(R)", Range(10, 100)) = 15.85459
		_AmplitudeWaveG ("_AmplitudeWave(G)", Range(0, 1)) = 0.07608695
		_Speed ("_SpeedWave(B", Range(-100, 100)) = 0
		_DegreeWaveMax ("_DegreeWaveMax", Range(0, 360)) = 360
		_UI_ADV_PLUS_N ("UI_ADV_PLUS_N", 2D) = "white" {}
		_PhaseWave ("_PhaseWave", Range(-6.283, 6.283)) = 0
		_UI_ADV_Plus_Albedo ("UI_ADV_Plus_Albedo", 2D) = "white" {}
		_UI_ADV_Plus_Mask ("UI_ADV_Plus_Mask", 2D) = "white" {}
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
			// GpuProgramID 31815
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
			float _DegreeWaveMax;
			float _AmplitudeWaveG;
			float _FrequencyWaveR;
			float _Speed;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _UI_ADV_Plus_Albedo;
			sampler2D _UI_ADV_PLUS_N;
			sampler2D _UI_ADV_Plus_Mask;
			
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
                tmp0.x = _DegreeWaveMax * 0.0174533;
                tmp0.x = sin(tmp0.x);
                tmp1.x = cos(tmp0.x);
                tmp1.y = tmp0.x;
                tmp0.x = dot(tmp1.xy, tmp1.xy);
                tmp0.x = rsqrt(tmp0.x);
                tmp0.xy = tmp0.xx * tmp1.xy;
                tmp0.w = dot(inp.texcoord.xy, tmp0.xy);
                tmp1.xy = inp.color.zx * float2(_FrequencyWaveR.x, _Speed.x);
                tmp1.x = tmp1.x * _Time.y;
                tmp0.w = tmp0.w * tmp1.y + tmp1.x;
                tmp0.w = sin(tmp0.w);
                tmp1.x = inp.color.y * _AmplitudeWaveG;
                tmp0.w = tmp0.w * tmp1.x;
                tmp0.z = -tmp0.y;
                tmp0.xy = tmp0.zx * tmp0.ww + inp.texcoord.xy;
                tmp1 = tex2D(_UI_ADV_PLUS_N, tmp0.xy);
                tmp1.x = tmp1.w * tmp1.x;
                tmp0.zw = tmp1.xy * float2(2.0, 2.0) + float2(-1.0, -1.0);
                tmp1.xy = tmp0.zw * float2(1.41, 1.41);
                tmp2.z = 0.0;
                tmp3.x = sin(_Time.y);
                tmp4.x = cos(_Time.y);
                tmp2.x = -tmp3.x;
                tmp2.y = -tmp4.x;
                tmp2.xyz = tmp2.xyz + float3(0.0, 0.0, 0.1);
                tmp0.z = dot(tmp2.xyz, tmp2.xyz);
                tmp0.z = rsqrt(tmp0.z);
                tmp2.xyz = tmp0.zzz * tmp2.xyz;
                tmp0.z = dot(tmp1.xy, tmp1.xy);
                tmp0.z = min(tmp0.z, 1.0);
                tmp0.z = 1.0 - tmp0.z;
                tmp1.z = sqrt(tmp0.z);
                tmp0.z = dot(tmp1.xyz, tmp2.xyz);
                tmp3.y = tmp4.x;
                tmp0.w = dot(tmp3.xy, tmp3.xy);
                tmp0.w = rsqrt(tmp0.w);
                tmp2.xy = tmp0.ww * tmp3.xy;
                tmp0.w = saturate(dot(tmp1.xy, tmp2.xy));
                tmp0.w = max(tmp0.z, tmp0.w);
                tmp0.z = tmp0.z + tmp0.w;
                tmp0.w = dot(tmp1.xy, float2(0.2, -0.2));
                tmp0.z = tmp0.z + tmp0.w;
                tmp3.z = 0.0;
                tmp2.xyz = tmp3.xyz + float3(0.0, 0.0, 1.0);
                tmp0.w = dot(tmp2.xyz, tmp2.xyz);
                tmp0.w = rsqrt(tmp0.w);
                tmp2.xyz = tmp0.www * tmp2.xyz;
                tmp0.w = saturate(dot(tmp1.xyz, tmp2.xyz));
                tmp0.w = log(tmp0.w);
                tmp0.w = tmp0.w * 32.0;
                tmp0.w = exp(tmp0.w);
                tmp0.z = max(tmp0.z, tmp0.w);
                tmp0.w = tmp0.z * 5.312218;
                tmp0.w = min(tmp0.w, 1.0);
                tmp1.xyz = tmp0.www * float3(0.0901961, 0.0901961, 0.145098) + float3(0.8352942, 0.8313726, 0.8274511);
                tmp2.xyz = float3(0.8000001, 0.7843138, 0.9450981) - tmp1.xyz;
                tmp3 = tmp0.zzzz - float4(0.1882353, 0.3823606, 0.682353, 0.8588235);
                tmp3 = saturate(tmp3 * float4(5.151046, 3.333306, 5.66635, 7.082829));
                tmp1.xyz = tmp3.xxx * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.0392157, 0.3176471, 0.6235294) - tmp1.xyz;
                tmp1.xyz = tmp3.yyy * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.4039216, 0.3764706, 0.5254902) - tmp1.xyz;
                tmp1.xyz = tmp3.zzz * tmp2.xyz + tmp1.xyz;
                tmp2.xyz = float3(0.8000001, 0.7843138, 0.9450981) - tmp1.xyz;
                tmp1.xyz = tmp3.www * tmp2.xyz + tmp1.xyz;
                tmp2 = tex2D(_UI_ADV_Plus_Albedo, tmp0.xy);
                tmp3 = tex2D(_UI_ADV_Plus_Mask, tmp0.xy);
                tmp0.xyw = tmp1.xyz - tmp2.xyz;
                tmp0.xyz = tmp0.zzz * tmp0.xyw + tmp2.xyz;
                tmp1.xyz = float3(0.0, 0.1764706, 0.909804) - tmp0.xyz;
                tmp0.xyz = tmp3.xxx * tmp1.xyz + tmp0.xyz;
                o.sv_target.xyz = tmp2.www * tmp0.xyz;
                o.sv_target.w = tmp2.w;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}