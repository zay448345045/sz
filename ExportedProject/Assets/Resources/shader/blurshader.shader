Shader "Custom/BlurShader" {
	Properties {
		_MainTex ("2D Texture", 2D) = "white" {}
		_BlurIntensity ("BlurIntensity", Range(0, 1)) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
	}
	SubShader {
		Tags { "QUEUE" = "Transparent" }
		GrabPass {
		}
		Pass {
			Tags { "QUEUE" = "Transparent" }
			ZWrite Off
			Stencil {
				ReadMask 0
				WriteMask 0
				Comp [Disabled]
				Pass Keep
				Fail Keep
				ZFail Keep
			}
			GpuProgramID 17252
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 texcoord : TEXCOORD0;
				float4 sv_position : SV_Position0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			// $Globals ConstantBuffers for Fragment Shader
			float _BlurIntensity;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _GrabTexture;
			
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
                tmp1.xyz = tmp0.xwy * float3(0.5, 0.5, -0.5);
                o.texcoord.xy = tmp1.yy + tmp1.xz;
                o.texcoord.zw = tmp0.zw;
                o.sv_position = tmp0;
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
                float4 tmp5;
                tmp0.xy = inp.texcoord.xy / inp.texcoord.ww;
                tmp0.z = _BlurIntensity * 0.01;
                tmp1 = float4(0.0, 0.0, 0.0, 0.0);
                tmp0.w = 0.0;
                tmp2.x = -1.0;
                while (true) {
                    tmp2.y = i > 1.0;
                    if (tmp2.y) {
                        break;
                    }
                    tmp3.x = i * tmp0.z + tmp0.x;
                    tmp4 = tmp1;
                    tmp2.y = tmp0.w;
                    tmp2.z = -1.0;
                    for (float j = tmp2.z; j <= 1.0; j += 1) {
                        tmp3.y = j * tmp0.z + tmp0.y;
                        tmp5 = tex2D(_GrabTexture, tmp3.xy);
                        tmp4 = tmp4 + tmp5;
                    }
                    tmp1 = tmp4;
                    tmp0.w = tmp2.y;
                    tmp2.x = tmp2.x + 0.25;
                }
                o.sv_target = tmp1 / tmp0.wwww;
                return o;
			}
			ENDCG
		}
	}
}