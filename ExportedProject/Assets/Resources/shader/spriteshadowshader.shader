Shader "Custom/Sprites/SpriteShadowShader" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Radius ("Radius", Range(0, 1)) = 0
		_Angle ("Angle", Range(-360, 360)) = 0
		_ShadowColor ("Shadow Color", Color) = (0,0,0,1)
	}
	SubShader {
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "RenderType" = "Transparent" }
		Pass {
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			Fog {
				// Mode 0
			}
			// GpuProgramID 8164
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
			// $Globals ConstantBuffers for Fragment Shader
			float _Radius;
			float _Angle;
			float4 _ShadowColor;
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
                o.color = v.color;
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
                tmp0.x = _Radius > 0.0;
                tmp0.y = _Radius < 0.0;
                tmp0.x = tmp0.y - tmp0.x;
                tmp0.x = max(tmp0.x, 0);
                tmp0.x = floor(tmp0.x);
                tmp0.y = _Angle + 90.0;
                tmp0.y = tmp0.y * -0.0174444;
                tmp1.x = sin(tmp0.y);
                tmp2.x = cos(tmp0.y);
                tmp1.x = tmp1.x * _Radius;
                tmp1.y = tmp2.x * _Radius;
                tmp0.yz = tmp1.xy + inp.texcoord.xy;
                tmp1 = tex2D(_MainTex, tmp0.yz);
                tmp2 = tex2D(_MainTex, inp.texcoord.xy);
                tmp1.w = -tmp2.w * inp.color.w + tmp1.w;
                tmp1.xyz = -tmp2.xyz * inp.color.xyz + _ShadowColor.xyz;
                tmp0 = tmp0.xxxx * tmp1;
                tmp1 = tmp2 * inp.color;
                tmp2.x = -tmp2.w * inp.color.w + 1.0;
                o.sv_target = tmp2.xxxx * tmp0 + tmp1;
                return o;
			}
			ENDCG
		}
	}
}