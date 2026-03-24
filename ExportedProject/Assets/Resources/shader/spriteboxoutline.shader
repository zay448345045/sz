Shader "Custom/Sprites/BoxOutline" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
		_OutLineSpread ("Outline Spread", Range(0, 0.1)) = 0
		_OutLineColor ("Outline Color", Color) = (1,1,1,1)
		_Smoothness ("Outline Smoothness", Range(0, 0.5)) = 0.1
	}
	SubShader {
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			Fog {
				// Mode 0
			}
			// GpuProgramID 41760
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
			float _OutLineSpread;
			float4 _OutLineColor;
			float _Smoothness;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			
			// Keywords: DUMMY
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
			// Keywords: DUMMY
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0.x = _OutLineSpread > 0.0;
                tmp0.y = _OutLineSpread < 0.0;
                tmp0.x = tmp0.y - tmp0.x;
                tmp0.x = max(tmp0.x, 0);
                tmp0.x = floor(tmp0.x);
                tmp0.yz = inp.texcoord.xy + _OutLineSpread.xx;
                tmp1 = tex2D(_MainTex, tmp0.yz);
                tmp0.yz = inp.texcoord.xy - _OutLineSpread.xx;
                tmp2 = tex2D(_MainTex, tmp0.yz);
                tmp0.y = tmp1.w + tmp2.w;
                tmp1.y = 0.0;
                tmp1.x = _OutLineSpread;
                tmp0.zw = tmp1.xy - tmp1.yx;
                tmp1.xy = tmp0.zw + inp.texcoord.xy;
                tmp0.zw = inp.texcoord.xy - tmp0.zw;
                tmp2 = tex2D(_MainTex, tmp0.zw);
                tmp1 = tex2D(_MainTex, tmp1.xy);
                tmp0.y = tmp0.y + tmp1.w;
                tmp0.y = tmp2.w + tmp0.y;
                tmp1 = tex2D(_MainTex, inp.texcoord.xy);
                tmp2.w = -tmp1.w * inp.color.w + tmp0.y;
                tmp2.xyz = -tmp1.xyz * inp.color.xyz + _OutLineColor.xyz;
                tmp0 = tmp0.xxxx * tmp2;
                tmp2 = tmp1 * inp.color;
                tmp1.x = -tmp1.w * inp.color.w + 1.0;
                tmp0 = tmp1.xxxx * tmp0 + tmp2;
                tmp0.w = tmp0.w - _Smoothness;
                o.sv_target.xyz = tmp0.xyz;
                tmp0.x = tmp0.w > 0.0;
                tmp0.y = tmp0.w < 0.0;
                tmp0.x = tmp0.y - tmp0.x;
                tmp0.x = max(tmp0.x, 0);
                tmp0.x = floor(tmp0.x);
                o.sv_target.w = tmp0.x * inp.color.w;
                return o;
			}
			ENDCG
		}
	}
}