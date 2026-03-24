Shader "RD3FX/FX/Unlit/FX_Unlit_Rate_1Tex_ColorBlend" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		[MaterialToggle] _OverExposure_MulToOpacity ("OverExposure_MulToOpacity", Float) = 1
		[MaterialToggle] _OverExposure_ClampEmission ("OverExposure_ClampEmission", Float) = 1
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			// GpuProgramID 18710
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float4 color : COLOR0;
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
			float _OverExposure_MulToOpacity;
			float _Opacity;
			float _OverExposure_ClampEmission;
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
                tmp0 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                tmp1 = tmp0.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp1 = unity_MatrixVP._m00_m10_m20_m30 * tmp0.xxxx + tmp1;
                tmp1 = unity_MatrixVP._m02_m12_m22_m32 * tmp0.zzzz + tmp1;
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp0.wwww + tmp1;
                o.texcoord.xy = v.texcoord.xy;
                o.color = v.color;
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
                tmp0.zw = float2(-1.0, 0.6666667);
                tmp1.zw = float2(1.0, -1.0);
                tmp2.xyw = inp.color.yzx * _TintColor.yzx;
                tmp3.x = tmp2.x >= tmp2.y;
                tmp3.x = tmp3.x ? 1.0 : 0.0;
                tmp0.xy = tmp2.yx;
                tmp1.xy = _TintColor.yz * inp.color.yz + -tmp0.xy;
                tmp0 = tmp3.xxxx * tmp1 + tmp0;
                tmp2.xyz = tmp0.xyw;
                tmp1.x = tmp2.w >= tmp2.x;
                tmp1.x = tmp1.x ? 1.0 : 0.0;
                tmp0.xyw = tmp2.wyx;
                tmp0 = tmp0 - tmp2;
                tmp0 = tmp1.xxxx * tmp0 + tmp2;
                tmp1.x = min(tmp0.y, tmp0.w);
                tmp1.x = tmp0.x - tmp1.x;
                tmp1.y = tmp1.x * 6.0 + 0.0;
                tmp0.y = tmp0.w - tmp0.y;
                tmp0.y = tmp0.y / tmp1.y;
                tmp0.y = tmp0.y + tmp0.z;
                tmp0.yzw = abs(tmp0.yyy) + float3(0.0, -0.3333333, 0.3333333);
                tmp0.yzw = frac(tmp0.yzw);
                tmp0.yzw = -tmp0.yzw * float3(2.0, 2.0, 2.0) + float3(1.0, 1.0, 1.0);
                tmp0.yzw = saturate(abs(tmp0.yzw) * float3(3.0, 3.0, 3.0) + float3(-1.0, -1.0, -1.0));
                tmp0.yzw = tmp0.yzw - float3(1.0, 1.0, 1.0);
                tmp1.y = exp(_Exposure);
                tmp1.z = min(tmp1.y, 1.0);
                tmp1.z = tmp1.z - tmp1.y;
                tmp1.z = _OverExposure_ClampEmission * tmp1.z + tmp1.y;
                tmp1.y = tmp1.y - 1.0;
                tmp1.y = _OverExposure_MulToOpacity * tmp1.y + 1.0;
                tmp1.y = max(tmp1.y, 1.0);
                tmp1.y = min(tmp1.y, 1048576.0);
                tmp2.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp2 = tex2D(_MainTex, tmp2.xy);
                tmp3.xyz = tmp1.zzz * tmp2.yzx;
                tmp1.zw = tmp2.yz * tmp1.zz + -tmp3.yx;
                tmp2.x = tmp2.w * inp.color.w;
                tmp2.x = tmp2.x * _TintColor.w;
                tmp2.x = tmp2.x * _Opacity;
                o.sv_target.w = tmp1.y * tmp2.x;
                tmp1.y = tmp3.x >= tmp3.y;
                tmp1.y = tmp1.y ? 1.0 : 0.0;
                tmp3.xy = tmp1.yy * tmp1.zw + tmp3.yx;
                tmp1.y = tmp3.z >= tmp3.x;
                tmp1.y = tmp1.y ? 1.0 : 0.0;
                tmp2.xyz = tmp3.zyx - tmp3.xyz;
                tmp1.yzw = tmp1.yyy * tmp2.xyz + tmp3.xyz;
                tmp1.z = min(tmp1.z, tmp1.w);
                tmp1.z = tmp1.y - tmp1.z;
                tmp1.w = tmp1.y + 0.0;
                tmp1.z = tmp1.z / tmp1.w;
                tmp0.yzw = tmp1.zzz * tmp0.yzw + float3(1.0, 1.0, 1.0);
                tmp1.z = 1.0 - tmp1.z;
                tmp1.z = min(tmp1.y, tmp1.z);
                tmp0.yzw = tmp0.yzw * tmp1.yyy + -tmp1.zzz;
                tmp1.y = tmp0.x + 0.0;
                tmp1.x = tmp1.x / tmp1.y;
                tmp0.yzw = tmp1.xxx * tmp0.yzw + tmp1.zzz;
                o.sv_target.xyz = tmp0.xxx * tmp0.yzw;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}