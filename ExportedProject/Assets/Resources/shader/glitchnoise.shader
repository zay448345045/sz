Shader "Custom/GlitchNoise" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Intensity ("Intensity", Range(0, 1)) = 0.5
		_Speed ("Speed", Range(0, 10)) = 1
		_LineThickness ("Line Thickness", Range(1, 10)) = 1
	}
	SubShader {
		LOD 200
		Tags { "RenderType" = "Opaque" }
		Pass {
			LOD 200
			Tags { "RenderType" = "Opaque" }
			// GpuProgramID 2945
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float2 texcoord : TEXCOORD0;
				float4 position : SV_POSITION0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _MainTex_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float _Intensity;
			float _Speed;
			float _LineThickness;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			
			// Keywords: 
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                o.texcoord.xy = v.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp0 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                tmp1 = tmp0.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp1 = unity_MatrixVP._m00_m10_m20_m30 * tmp0.xxxx + tmp1;
                tmp1 = unity_MatrixVP._m02_m12_m22_m32 * tmp0.zzzz + tmp1;
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp0.wwww + tmp1;
                return o;
			}
			// Keywords: 
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                tmp0.x = inp.texcoord.y * _LineThickness;
                tmp0.y = floor(tmp0.x);
                tmp0.z = _Speed * _Time.y;
                tmp0.y = dot(tmp0.xy, float2(12.9898, 78.233));
                tmp0.y = sin(tmp0.y);
                tmp0.y = tmp0.y * 43758.55;
                tmp0.x = frac(tmp0.y);
                tmp0.x = dot(tmp0.xy, float2(12.9898, 78.233));
                tmp0.x = sin(tmp0.x);
                tmp0.x = tmp0.x * 43758.55;
                tmp0.x = frac(tmp0.x);
                tmp0.x = tmp0.x - 0.5;
                tmp0.x = tmp0.x * _Intensity + inp.texcoord.x;
                tmp0.y = inp.texcoord.y;
                o.sv_target = tex2D(_MainTex, tmp0.xy);
                return o;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}