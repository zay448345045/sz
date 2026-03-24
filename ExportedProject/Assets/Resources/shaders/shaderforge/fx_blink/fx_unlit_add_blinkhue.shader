Shader "RD3FX/FX/Blink/FX_ParticleAdd_BlinkHue" {
	Properties {
		_Tex1 ("Tex1", 2D) = "white" {}
		_Lamp ("Lamp", Range(0, 10)) = 1
		_Tex2 ("Tex2", 2D) = "white" {}
		_Blink_BaseColor ("Blink_BaseColor", Color) = (1,1,1,1)
		_Blink_Intensity ("Blink_Intensity", Range(0, 1)) = 0.2
		_Tex1_Luminance ("Tex1_Luminance", Range(0, 10)) = 1
		_Tex2_Luminance ("Tex2_Luminance", Range(0, 10)) = 1
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
			Blend One One, One One
			ZWrite Off
			// GpuProgramID 56354
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
				float4 color : COLOR0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			// $Globals ConstantBuffers for Fragment Shader
			float4 _Tex1_ST;
			float _Lamp;
			float4 _Tex2_ST;
			float4 _Blink_BaseColor;
			float _Blink_Intensity;
			float _Tex1_Luminance;
			float _Tex2_Luminance;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _Tex1;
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
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp0.wwww + tmp1;
                o.texcoord.xy = v.texcoord.xy;
                o.texcoord1.xy = v.texcoord1.xy;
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
                tmp0.xy = inp.texcoord.xy * _Tex1_ST.xy + _Tex1_ST.zw;
                tmp0 = tex2D(_Tex1, tmp0.xy);
                tmp0.xyz = tmp0.xyz * _Tex1_Luminance.xxx;
                tmp1.xy = inp.texcoord1.xy * _Tex2_ST.xy + _Tex2_ST.zw;
                tmp1 = tex2D(_Tex2, tmp1.xy);
                tmp1.xyz = tmp1.xyz * _Tex2_Luminance.xxx;
                tmp0.xyz = tmp0.xyz * tmp1.xyz;
                tmp0.xyz = tmp0.xyz * inp.color.xyz;
                tmp1.xyz = _Time.www + float3(0.0, -0.3333333, 0.3333333);
                tmp1.xyz = frac(tmp1.xyz);
                tmp1.xyz = -tmp1.xyz * float3(2.0, 2.0, 2.0) + float3(1.0, 1.0, 1.0);
                tmp1.xyz = saturate(abs(tmp1.xyz) * float3(3.0, 3.0, 3.0) + float3(-1.0, -1.0, -1.0));
                tmp2.xyz = _Blink_BaseColor.xyz - tmp1.xyz;
                tmp0.w = 1.0 - _Blink_Intensity;
                tmp1.xyz = tmp0.www * tmp2.xyz + tmp1.xyz;
                tmp0.xyz = tmp0.xyz * tmp1.xyz;
                o.sv_target.xyz = tmp0.xyz * _Lamp.xxx;
                o.sv_target.w = 1.0;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}