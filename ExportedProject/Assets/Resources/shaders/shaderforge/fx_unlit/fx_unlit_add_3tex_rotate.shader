Shader "RD3FX/FX/Unlit/FX_Unlit_Add_3Tex_Rotate" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Tex2 ("Tex2", 2D) = "white" {}
		_Tex3 ("Tex3", 2D) = "white" {}
		_Exposure ("Exposure", Range(-20, 20)) = 0
		_Opacity ("Opacity", Float) = 1
		_RotationSpeed ("RotationSpeed", Range(0, 1)) = 1
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
			Blend One One, One One
			ZWrite Off
			Cull Off
			// GpuProgramID 56794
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
			float4 _Tex2_ST;
			float _Exposure;
			float4 _Tex3_ST;
			float _Opacity;
			float _RotationSpeed;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _Tex2;
			sampler2D _Tex3;
			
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
                float4 tmp4;
                tmp0.x = _RotationSpeed * _Time.w;
                tmp0.x = frac(tmp0.x);
                tmp0.y = tmp0.x * 6.283184;
                tmp0.x = tmp0.x + 0.5;
                tmp0.x = tmp0.x * -6.283184;
                tmp0.x = sin(tmp0.x);
                tmp1.x = cos(tmp0.x);
                tmp2.x = sin(tmp0.y);
                tmp3.x = cos(tmp0.y);
                tmp4.z = tmp2.x;
                tmp4.y = tmp3.x;
                tmp4.x = -tmp2.x;
                tmp0.yz = inp.texcoord.xy - float2(0.5, 0.5);
                tmp2.x = dot(tmp0.xy, tmp4.xy);
                tmp2.y = dot(tmp0.xy, tmp4.xy);
                tmp1.yz = tmp2.xy + float2(0.5, 0.5);
                tmp1.yz = tmp1.yz * _Tex2_ST.xy + _Tex2_ST.zw;
                tmp2 = tex2D(_Tex2, tmp1.yz);
                tmp1.yzw = tmp2.www * tmp2.xyz;
                tmp2.z = tmp0.x;
                tmp2.y = tmp1.x;
                tmp2.x = -tmp0.x;
                tmp3.y = dot(tmp0.xy, tmp2.xy);
                tmp3.x = dot(tmp0.xy, tmp2.xy);
                tmp0.xy = tmp3.xy + float2(0.5, 0.5);
                tmp0.xy = tmp0.xy * _Tex3_ST.xy + _Tex3_ST.zw;
                tmp0 = tex2D(_Tex3, tmp0.xy);
                tmp0.xyz = tmp0.xyz * tmp1.yzw;
                tmp0.xyz = tmp0.www * tmp0.xyz;
                tmp0.w = exp(_Exposure);
                tmp1.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp1 = tex2D(_MainTex, tmp1.xy);
                tmp1.xyz = tmp0.www * tmp1.xyz;
                tmp1.xyz = tmp1.xyz * _Opacity.xxx;
                tmp1.xyz = tmp1.www * tmp1.xyz;
                tmp1.xyz = tmp1.xyz * inp.color.www;
                tmp1.xyz = tmp1.xyz * inp.color.xyz;
                tmp1.xyz = tmp1.xyz * _TintColor.xyz;
                tmp0.xyz = tmp0.xyz * tmp1.xyz;
                o.sv_target.xyz = tmp0.xyz * _TintColor.www;
                o.sv_target.w = 1.0;
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ShaderForgeMaterialInspector"
}