Shader "RD3FX/FX/hy/FX_PFC" {
	Properties {
		[HideInInspector] _MainTex ("MainTex", 2D) = "white" {}
		_Color ("Color", Color) = (1,1,1,1)
		_Effect ("Effect", Range(0, 1)) = 1
		_NoiseSpeed ("NoiseSpeed", Float) = 1
		_NoiseTex ("NoiseTex", 2D) = "white" {}
		_DistortionMask ("DistortionMask", 2D) = "white" {}
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
		GrabPass {
		}
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZWrite Off
			Cull Off
			// GpuProgramID 22075
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float3 texcoord1 : TEXCOORD1;
				float3 texcoord2 : TEXCOORD2;
				float4 texcoord3 : TEXCOORD3;
				float4 color : COLOR0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _texcoord_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float4 _Color;
			float4 _MainTex_ST;
			float _Effect;
			float _NoiseSpeed;
			float4 _DistortionMask_ST;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			sampler2D _NoiseTex;
			sampler2D _DistortionMask;
			sampler2D _GrabTexture;
			
			// Keywords: DIRECTIONAL
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp1 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                o.texcoord2.xyz = unity_ObjectToWorld._m03_m13_m23 * v.vertex.www + tmp0.xyz;
                tmp0 = tmp1.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp0 = unity_MatrixVP._m00_m10_m20_m30 * tmp1.xxxx + tmp0;
                tmp0 = unity_MatrixVP._m02_m12_m22_m32 * tmp1.zzzz + tmp0;
                tmp0 = unity_MatrixVP._m03_m13_m23_m33 * tmp1.wwww + tmp0;
                o.position = tmp0;
                o.texcoord.xy = v.texcoord.xy * _texcoord_ST.xy + _texcoord_ST.zw;
                tmp1.x = dot(v.normal.xyz, unity_WorldToObject._m00_m10_m20);
                tmp1.y = dot(v.normal.xyz, unity_WorldToObject._m01_m11_m21);
                tmp1.z = dot(v.normal.xyz, unity_WorldToObject._m02_m12_m22);
                tmp1.w = dot(tmp1.xyz, tmp1.xyz);
                tmp1.w = rsqrt(tmp1.w);
                o.texcoord1.xyz = tmp1.www * tmp1.xyz;
                tmp0.y = tmp0.y * _ProjectionParams.x;
                tmp1.xzw = tmp0.xwy * float3(0.5, 0.5, 0.5);
                o.texcoord3.zw = tmp0.zw;
                o.texcoord3.xy = tmp1.zz + tmp1.xw;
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
                float4 tmp3;
                float4 tmp4;
                float4 tmp5;
                float4 tmp6;
                float4 tmp7;
                tmp0.xy = inp.texcoord.xy - float2(0.5, 0.5);
                tmp0.z = max(abs(tmp0.y), abs(tmp0.x));
                tmp0.z = 1.0 / tmp0.z;
                tmp0.w = min(abs(tmp0.y), abs(tmp0.x));
                tmp0.z = tmp0.z * tmp0.w;
                tmp0.w = tmp0.z * tmp0.z;
                tmp1.x = tmp0.w * 0.0208351 + -0.085133;
                tmp1.x = tmp0.w * tmp1.x + 0.180141;
                tmp1.x = tmp0.w * tmp1.x + -0.3302995;
                tmp0.w = tmp0.w * tmp1.x + 0.999866;
                tmp1.x = tmp0.w * tmp0.z;
                tmp1.x = tmp1.x * -2.0 + 1.570796;
                tmp1.y = abs(tmp0.y) < abs(tmp0.x);
                tmp1.x = tmp1.y ? tmp1.x : 0.0;
                tmp0.z = tmp0.z * tmp0.w + tmp1.x;
                tmp0.w = tmp0.y < -tmp0.y;
                tmp0.w = tmp0.w ? -3.141593 : 0.0;
                tmp0.z = tmp0.w + tmp0.z;
                tmp0.w = min(tmp0.y, tmp0.x);
                tmp0.w = tmp0.w < -tmp0.w;
                tmp1.x = max(tmp0.y, tmp0.x);
                tmp0.x = dot(tmp0.xy, tmp0.xy);
                tmp0.x = sqrt(tmp0.x);
                tmp0.y = tmp1.x >= -tmp1.x;
                tmp0.y = tmp0.y ? tmp0.w : 0.0;
                tmp0.y = tmp0.y ? -tmp0.z : tmp0.z;
                tmp1.y = tmp0.y + 3.141592;
                tmp0.y = tmp0.x + tmp0.x;
                tmp0.x = -tmp0.x * 2.0 + 1.0;
                tmp0.y = log(tmp0.y);
                tmp0.yz = tmp0.yy * float2(0.0110485, 0.25);
                tmp0.yz = exp(tmp0.yz);
                tmp1.x = -_Time.y * _NoiseSpeed + tmp0.z;
                tmp0.zw = tmp1.xy * float2(6.55, 8.339722);
                tmp0.z = dot(tmp0.xy, float2(0.3660254, 0.3660254));
                tmp0.zw = tmp1.xy * float2(6.55, 8.339722) + tmp0.zz;
                tmp0.zw = floor(tmp0.zw);
                tmp1.zw = tmp0.zw * float2(0.0034602, 0.0034602);
                tmp1.zw = floor(tmp1.zw);
                tmp1.zw = -tmp1.zw * float2(289.0, 289.0) + tmp0.zw;
                tmp2.xy = tmp1.xy * float2(6.55, 8.339722) + -tmp0.zw;
                tmp0.z = dot(tmp0.xy, float2(0.2113249, 0.2113249));
                tmp0.zw = tmp0.zz + tmp2.xy;
                tmp2.x = tmp0.w < tmp0.z;
                tmp2 = tmp2.xxxx ? float4(1.0, 0.0, -1.0, -0.0) : float4(0.0, 1.0, -0.0, -1.0);
                tmp3.y = tmp2.y;
                tmp3.xz = float2(0.0, 1.0);
                tmp3.xyz = tmp1.www + tmp3.xyz;
                tmp4.xyz = tmp3.xyz * float3(34.0, 34.0, 34.0) + float3(1.0, 1.0, 1.0);
                tmp3.xyz = tmp3.xyz * tmp4.xyz;
                tmp4.xyz = tmp3.xyz * float3(0.0034602, 0.0034602, 0.0034602);
                tmp4.xyz = floor(tmp4.xyz);
                tmp3.xyz = -tmp4.xyz * float3(289.0, 289.0, 289.0) + tmp3.xyz;
                tmp3.xyz = tmp1.zzz + tmp3.xyz;
                tmp4.y = tmp2.x;
                tmp4.xz = float2(0.0, 1.0);
                tmp3.xyz = tmp3.xyz + tmp4.xyz;
                tmp4.xyz = tmp3.xyz * float3(34.0, 34.0, 34.0) + float3(1.0, 1.0, 1.0);
                tmp3.xyz = tmp3.xyz * tmp4.xyz;
                tmp4.xyz = tmp3.xyz * float3(0.0034602, 0.0034602, 0.0034602);
                tmp4.xyz = floor(tmp4.xyz);
                tmp3.xyz = -tmp4.xyz * float3(289.0, 289.0, 289.0) + tmp3.xyz;
                tmp3.xyz = tmp3.xyz * float3(0.0243902, 0.0243902, 0.0243902);
                tmp3.xyz = frac(tmp3.xyz);
                tmp4.xyz = tmp3.xyz * float3(2.0, 2.0, 2.0) + float3(-0.5, -0.5, -0.5);
                tmp3.xyz = tmp3.xyz * float3(2.0, 2.0, 2.0) + float3(-1.0, -1.0, -1.0);
                tmp4.xyz = floor(tmp4.xyz);
                tmp4.xyz = tmp3.xyz - tmp4.xyz;
                tmp3.xyz = abs(tmp3.xyz) - float3(0.5, 0.5, 0.5);
                tmp1.z = tmp0.w * tmp3.x;
                tmp5.x = tmp4.x * tmp0.z + tmp1.z;
                tmp6.x = dot(tmp0.xy, tmp0.xy);
                tmp7 = tmp0.zwzw + float4(0.2113249, 0.2113249, -0.5773503, -0.5773503);
                tmp6.z = dot(tmp7.xy, tmp7.xy);
                tmp7.xy = tmp2.zw + tmp7.xy;
                tmp6.y = dot(tmp7.xy, tmp7.xy);
                tmp2.xyz = float3(0.5, 0.5, 0.5) - tmp6.xyz;
                tmp2.xyz = max(tmp2.xyz, float3(0.0, 0.0, 0.0));
                tmp2.xyz = tmp2.xyz * tmp2.xyz;
                tmp2.xyz = tmp2.xyz * tmp2.xyz;
                tmp6.xyz = tmp3.xyz * tmp3.xyz;
                tmp0.zw = tmp3.yz * tmp7.yw;
                tmp5.yz = tmp4.yz * tmp7.xz + tmp0.zw;
                tmp3.xyz = tmp4.xyz * tmp4.xyz + tmp6.xyz;
                tmp3.xyz = -tmp3.xyz * float3(0.8537347, 0.8537347, 0.8537347) + float3(1.792843, 1.792843, 1.792843);
                tmp2.xyz = tmp2.xyz * tmp3.xyz;
                tmp0.z = dot(tmp2.xyz, tmp5.xyz);
                tmp0.z = tmp0.z * 65.0 + 0.5;
                tmp1.zw = inp.texcoord.xy * _DistortionMask_ST.xy + _DistortionMask_ST.zw;
                tmp2 = tex2D(_DistortionMask, tmp1.zw);
                tmp0.w = tmp0.z * tmp2.x;
                tmp0.z = dot(float2(_Effect.x, _NoiseSpeed.x), tmp0.xy);
                tmp1.z = _Effect * 0.05;
                tmp0.w = tmp0.w * tmp1.z;
                tmp1.z = inp.texcoord3.w + 0.0;
                tmp1.yw = tmp1.yz * float2(0.4774649, 0.5);
                tmp2.x = -tmp1.z * 0.5 + inp.texcoord3.y;
                tmp2.yw = -tmp2.xx * _ProjectionParams.xx + tmp1.ww;
                tmp2.xz = inp.texcoord3.xx;
                tmp2 = tmp2 / tmp1.zzzz;
                tmp3 = inp.texcoord.xyxy * float4(-1.0, 1.0, -1.0, 1.0) + float4(0.5, -0.5, 0.5, -0.5);
                tmp1.zw = tmp3.zw * tmp0.ww + tmp2.zw;
                tmp3 = tmp0.wwww * tmp3;
                tmp2 = tmp3 * float4(0.66, 0.66, 0.33, 0.33) + tmp2;
                tmp3 = tex2D(_GrabTexture, tmp1.zw);
                tmp4 = tex2D(_GrabTexture, tmp2.xy);
                tmp2 = tex2D(_GrabTexture, tmp2.zw);
                tmp3.z = tmp2.z;
                tmp3.y = tmp4.y;
                tmp2.xyz = float3(1.0, 1.0, 1.0) - tmp3.xyz;
                tmp2.xyz = tmp2.xyz + tmp2.xyz;
                tmp0.w = _NoiseSpeed * _Time.y;
                tmp1.x = tmp0.y * 5.0 + -tmp0.w;
                tmp1 = tex2D(_NoiseTex, tmp1.xy);
                tmp1.xyz = tmp1.xyz * _Color.xyz + float3(-0.5, -0.5, -0.5);
                tmp1.xyz = _Effect.xxx * tmp1.xyz + float3(0.5, 0.5, 0.5);
                tmp4.xyz = float3(1.0, 1.0, 1.0) - tmp1.xyz;
                tmp1.xyz = tmp3.xyz * tmp1.xyz;
                tmp3.xyz = tmp3.xyz > float3(0.5, 0.5, 0.5);
                tmp1.xyz = tmp1.xyz + tmp1.xyz;
                tmp2.xyz = -tmp2.xyz * tmp4.xyz + float3(1.0, 1.0, 1.0);
                tmp1.xyz = saturate(tmp3.xyz ? tmp2.xyz : tmp1.xyz);
                tmp2.xyz = inp.color.xyz - float3(1.0, 1.0, 1.0);
                tmp2.xyz = _Effect.xxx * tmp2.xyz + float3(1.0, 1.0, 1.0);
                tmp0.yw = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp3 = tex2D(_MainTex, tmp0.yw);
                tmp2.xyz = tmp2.xyz * tmp3.xyz;
                tmp0.y = tmp3.w * _Color.w;
                o.sv_target.w = tmp0.y * inp.color.w;
                tmp3.xyz = -tmp2.xyz * tmp1.xyz + float3(1.0, 1.0, 1.0);
                tmp3.xyz = tmp3.xyz + tmp3.xyz;
                tmp4.xyz = float3(1.0, 1.0, 1.0) - _Color.xyz;
                tmp3.xyz = -tmp3.xyz * tmp4.xyz + float3(1.0, 1.0, 1.0);
                tmp4.xyz = tmp1.xyz * tmp2.xyz;
                tmp5.xyz = tmp4.xyz * _Color.xyz;
                tmp5.xyz = tmp5.xyz + tmp5.xyz;
                tmp6.xyz = tmp4.xyz > float3(0.5, 0.5, 0.5);
                tmp3.xyz = tmp6.xyz ? tmp3.xyz : tmp5.xyz;
                tmp1.xyz = -tmp2.xyz * tmp1.xyz + tmp3.xyz;
                tmp0.y = _Effect * -0.2333539 + 1.0;
                tmp0.y = tmp0.x - tmp0.y;
                tmp0.y = saturate(tmp0.y * 4.20792 + tmp0.z);
                tmp0.x = tmp0.y * tmp0.x;
                o.sv_target.xyz = saturate(tmp0.xxx * tmp1.xyz + tmp4.xyz);
                return o;
			}
			ENDCG
		}
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "LIGHTMODE" = "FORWARDADD" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
			Blend SrcAlpha One, SrcAlpha One
			ColorMask RGB
			ZWrite Off
			Cull Off
			// GpuProgramID 86721
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord : TEXCOORD0;
				float3 texcoord1 : TEXCOORD1;
				float3 texcoord2 : TEXCOORD2;
				float4 color : COLOR0;
				float3 texcoord3 : TEXCOORD3;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4x4 unity_WorldToLight;
			float4 _texcoord_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float4 _Color;
			float4 _MainTex_ST;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler2D _MainTex;
			
			// Keywords: POINT
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp0 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp0;
                tmp0 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp0;
                tmp1 = tmp0 + unity_ObjectToWorld._m03_m13_m23_m33;
                tmp2 = tmp1.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp2 = unity_MatrixVP._m00_m10_m20_m30 * tmp1.xxxx + tmp2;
                tmp2 = unity_MatrixVP._m02_m12_m22_m32 * tmp1.zzzz + tmp2;
                o.position = unity_MatrixVP._m03_m13_m23_m33 * tmp1.wwww + tmp2;
                o.texcoord.xy = v.texcoord.xy * _texcoord_ST.xy + _texcoord_ST.zw;
                tmp1.x = dot(v.normal.xyz, unity_WorldToObject._m00_m10_m20);
                tmp1.y = dot(v.normal.xyz, unity_WorldToObject._m01_m11_m21);
                tmp1.z = dot(v.normal.xyz, unity_WorldToObject._m02_m12_m22);
                tmp1.w = dot(tmp1.xyz, tmp1.xyz);
                tmp1.w = rsqrt(tmp1.w);
                o.texcoord1.xyz = tmp1.www * tmp1.xyz;
                o.texcoord2.xyz = unity_ObjectToWorld._m03_m13_m23 * v.vertex.www + tmp0.xyz;
                tmp0 = unity_ObjectToWorld._m03_m13_m23_m33 * v.vertex.wwww + tmp0;
                o.color = v.color;
                tmp1.xyz = tmp0.yyy * unity_WorldToLight._m01_m11_m21;
                tmp1.xyz = unity_WorldToLight._m00_m10_m20 * tmp0.xxx + tmp1.xyz;
                tmp0.xyz = unity_WorldToLight._m02_m12_m22 * tmp0.zzz + tmp1.xyz;
                o.texcoord3.xyz = unity_WorldToLight._m03_m13_m23 * tmp0.www + tmp0.xyz;
                return o;
			}
			// Keywords: POINT
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                tmp0.xy = inp.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                tmp0 = tex2D(_MainTex, tmp0.xy);
                tmp0.x = tmp0.w * _Color.w;
                o.sv_target.w = tmp0.x * inp.color.w;
                o.sv_target.xyz = float3(0.0, 0.0, 0.0);
                return o;
			}
			ENDCG
		}
	}
	CustomEditor "ASEMaterialInspector"
}