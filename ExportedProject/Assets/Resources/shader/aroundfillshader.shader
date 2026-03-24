Shader "Custom/AroundFillShade" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
		_Amount ("Amount", Range(0, 1)) = 1
		[MaterialToggle] _Flip ("Flip", Float) = 0
	}
	SubShader {
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			// GpuProgramID 34431
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float4 color : COLOR0;
				float2 texcoord : TEXCOORD0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _Color;
			// $Globals ConstantBuffers for Fragment Shader
			float _Amount;
			int _Flip;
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
                return o;
			}
			// Keywords: 
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0 = tex2D(_MainTex, inp.texcoord.xy);
                if (_Flip) {
                    tmp1.xy = inp.texcoord.xy - float2(0.5, 0.5);
                    tmp1.z = min(abs(tmp1.y), abs(tmp1.x));
                    tmp1.w = max(abs(tmp1.y), abs(tmp1.x));
                    tmp1.w = 1.0 / tmp1.w;
                    tmp1.z = tmp1.w * tmp1.z;
                    tmp1.w = tmp1.z * tmp1.z;
                    tmp2.x = tmp1.w * 0.0208351 + -0.085133;
                    tmp2.x = tmp1.w * tmp2.x + 0.180141;
                    tmp2.x = tmp1.w * tmp2.x + -0.3302995;
                    tmp1.w = tmp1.w * tmp2.x + 0.999866;
                    tmp2.x = tmp1.w * tmp1.z;
                    tmp2.y = abs(tmp1.y) < abs(tmp1.x);
                    tmp2.x = tmp2.x * -2.0 + 1.570796;
                    tmp2.x = tmp2.y ? tmp2.x : 0.0;
                    tmp1.z = tmp1.z * tmp1.w + tmp2.x;
                    tmp1.w = -tmp1.y < tmp1.y;
                    tmp1.w = tmp1.w ? -3.141593 : 0.0;
                    tmp1.z = tmp1.w + tmp1.z;
                    tmp1.w = min(-tmp1.y, -tmp1.x);
                    tmp1.x = max(-tmp1.y, -tmp1.x);
                    tmp1.y = tmp1.w < -tmp1.w;
                    tmp1.x = tmp1.x >= -tmp1.x;
                    tmp1.x = tmp1.x ? tmp1.y : 0.0;
                    tmp1.x = tmp1.x ? -tmp1.z : tmp1.z;
                    tmp1.x = tmp1.x * 57.29578 + 180.0;
                    tmp1.y = _Amount * 360.0;
                    tmp1.x = tmp1.y < tmp1.x;
                    tmp0.x = tmp1.x ? 0.0 : tmp0.x;
                } else {
                    tmp1.xy = inp.texcoord.xy - float2(0.5, 0.5);
                    tmp1.z = min(abs(tmp1.y), abs(tmp1.x));
                    tmp1.w = max(abs(tmp1.y), abs(tmp1.x));
                    tmp1.w = 1.0 / tmp1.w;
                    tmp1.z = tmp1.w * tmp1.z;
                    tmp1.w = tmp1.z * tmp1.z;
                    tmp2.x = tmp1.w * 0.0208351 + -0.085133;
                    tmp2.x = tmp1.w * tmp2.x + 0.180141;
                    tmp2.x = tmp1.w * tmp2.x + -0.3302995;
                    tmp1.w = tmp1.w * tmp2.x + 0.999866;
                    tmp2.x = tmp1.w * tmp1.z;
                    tmp2.y = abs(tmp1.y) < abs(tmp1.x);
                    tmp2.x = tmp2.x * -2.0 + 1.570796;
                    tmp2.x = tmp2.y ? tmp2.x : 0.0;
                    tmp1.z = tmp1.z * tmp1.w + tmp2.x;
                    tmp1.w = tmp1.y < -tmp1.y;
                    tmp1.w = tmp1.w ? -3.141593 : 0.0;
                    tmp1.z = tmp1.w + tmp1.z;
                    tmp1.w = min(tmp1.y, tmp1.x);
                    tmp1.x = max(tmp1.y, tmp1.x);
                    tmp1.y = tmp1.w < -tmp1.w;
                    tmp1.x = tmp1.x >= -tmp1.x;
                    tmp1.x = tmp1.x ? tmp1.y : 0.0;
                    tmp1.x = tmp1.x ? -tmp1.z : tmp1.z;
                    tmp1.x = tmp1.x * 57.29578 + 180.0;
                    tmp1.y = _Amount * 360.0;
                    tmp1.x = tmp1.x < tmp1.y;
                    tmp0.x = tmp1.x ? 0.0 : tmp0.x;
                }
                tmp0 = tmp0.yzwx * inp.color;
                o.sv_target.xyz = tmp0.www * tmp0.xyz;
                o.sv_target.w = tmp0.w;
                return o;
			}
			ENDCG
		}
	}
}