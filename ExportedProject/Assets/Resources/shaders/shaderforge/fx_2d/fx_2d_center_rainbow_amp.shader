Shader "RD3FX/FX/FX_2D/FX_2D_Center_Rainbow_Amp" {
	Properties {
		_Color_A ("Color_A", Color) = (1,0.2980392,0,1)
		_Color_B ("Color_B", Color) = (1,0.8,0,1)
		_Color_C ("Color_C", Color) = (0.6980392,0.8,0,1)
		_Color_D ("Color_D", Color) = (0,0.6,0.8980392,1)
		_Color_E ("Color_E", Color) = (0.8980392,0.1960784,0.6,1)
		_Color_F ("Color_F", Color) = (0.4980392,0.4980392,0.4980392,1)
		_Repeat_Count ("Repeat_Count", Range(0, 10)) = 3
		_Color_Count ("Color_Count", Range(1, 6)) = 5
		[Toggle(_ROTATE_FLOOR_ON)] _Rotate_Floor ("Rotate_Floor", Float) = 1
		_Rotate_Speed ("Rotate_Speed", Range(-36, 36)) = 9
		_In_Key ("In_Key", Float) = 0.2
		_Out_Key ("Out_Key", Float) = 0.4
		_OutLine_FallOff ("OutLine_FallOff", Range(0, 1)) = 1
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader {
		Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZWrite Off
			// GpuProgramID 65003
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
				float3 texcoord4 : TEXCOORD4;
				float4 texcoord7 : TEXCOORD7;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			float4 _texcoord_ST;
			// $Globals ConstantBuffers for Fragment Shader
			float _Rotate_Speed;
			float _Color_Count;
			float _Repeat_Count;
			float4 _Color_F;
			float4 _Color_E;
			float4 _Color_D;
			float4 _Color_C;
			float4 _Color_B;
			float4 _Color_A;
			float _In_Key;
			float _Out_Key;
			float _OutLine_FallOff;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			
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
                o.texcoord4.xyz = float3(0.0, 0.0, 0.0);
                o.texcoord7 = float4(0.0, 0.0, 0.0, 0.0);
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
                tmp0.xy = inp.texcoord.yx * float2(2.0, 2.0) + float2(-1.0, -1.0);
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
                tmp0.x = max(tmp0.y, tmp0.x);
                tmp0.x = tmp0.x >= -tmp0.x;
                tmp0.y = tmp0.w < -tmp0.w;
                tmp0.x = tmp0.x ? tmp0.y : 0.0;
                tmp0.x = tmp0.x ? -tmp0.z : tmp0.z;
                tmp0.x = tmp0.x + 3.141593;
                tmp0.x = tmp0.x * _Repeat_Count;
                tmp0.yz = tmp0.xx * float2(0.1591549, 0.7957747);
                tmp0.x = tmp0.x * 0.7957747 + 0.03;
                tmp0.xyz = frac(tmp0.xyz);
                tmp0.w = _Rotate_Speed * _Time.y;
                tmp1.x = floor(_Color_Count);
                tmp1.x = 1.0 / tmp1.x;
                tmp0.y = tmp0.w * tmp1.x + tmp0.y;
                tmp0.xz = tmp0.xz <= float2(0.56, 0.5);
                tmp0.y = frac(tmp0.y);
                tmp1.yzw = tmp1.xxx * float3(5.0, 4.0, 3.0);
                tmp1.yzw = tmp0.yyy >= tmp1.yzw;
                tmp2.xyz = tmp1.yyy ? _Color_F.xyz : _Color_E.xyz;
                tmp2.xyz = tmp1.zzz ? tmp2.xyz : _Color_D.xyz;
                tmp1.yzw = tmp1.www ? tmp2.xyz : _Color_C.xyz;
                tmp0.w = tmp1.x + tmp1.x;
                tmp1.x = tmp0.y >= tmp1.x;
                tmp0.y = tmp0.y >= tmp0.w;
                tmp1.yzw = tmp0.yyy ? tmp1.yzw : _Color_B.xyz;
                tmp1.xyz = tmp1.xxx ? tmp1.yzw : _Color_A.xyz;
                tmp0.y = inp.texcoord3.w + 0.0;
                tmp0.yw = inp.texcoord3.xy / tmp0.yy;
                tmp0.yw = tmp0.yw * float2(2.0, 2.0) + float2(-1.0, -1.0);
                tmp0.yw = tmp0.yw * float2(64.0, 64.0);
                tmp0.yw = frac(tmp0.yw);
                tmp0.yw = tmp0.yw - float2(0.5, 0.5);
                tmp0.y = dot(tmp0.xy, tmp0.xy);
                tmp0.y = sqrt(tmp0.y);
                tmp0.y = 1.0 - tmp0.y;
                tmp0.y = tmp0.y * tmp0.y;
                tmp0.w = 1.0 - inp.color.w;
                tmp1.w = tmp0.w + tmp0.w;
                tmp0.w = saturate(tmp0.w / _In_Key);
                tmp2.xy = inp.texcoord.xy - float2(0.5, 0.5);
                tmp2.x = dot(tmp2.xy, tmp2.xy);
                tmp2.x = sqrt(tmp2.x);
                tmp1.w = tmp2.x * 4.0 + -tmp1.w;
                tmp1.w = frac(tmp1.w);
                tmp2.y = tmp1.w * tmp1.w;
                tmp2.y = tmp2.y * 1.125 + 0.1;
                tmp2.zw = tmp1.ww - float2(0.8, 0.82);
                tmp3.xyz = tmp1.www <= float3(0.8, 0.82, 1.0);
                tmp3.xyz = tmp3.xyz ? 1.0 : 0.0;
                tmp2.zw = tmp2.zw * float2(-25.0, -2.777778) + float2(1.0, 0.5);
                tmp1.w = tmp2.y - tmp2.z;
                tmp1.w = tmp3.x * tmp1.w + tmp2.z;
                tmp1.w = tmp1.w - tmp2.w;
                tmp1.w = tmp3.y * tmp1.w + tmp2.w;
                tmp1.w = tmp1.w * tmp3.z;
                tmp0.y = tmp0.y * tmp1.w + -0.1;
                tmp0.y = saturate(tmp0.y * 24.0 + 0.1);
                tmp0.y = 1.0 - tmp0.y;
                tmp0.x = tmp0.x ? 1.0 : tmp0.y;
                tmp0.y = tmp2.x - 0.25;
                tmp0.y = abs(tmp0.y) * 3.0 + 0.25;
                tmp2.yzw = tmp1.xyz * tmp0.yyy + -tmp1.xyz;
                tmp1.xyz = tmp0.xxx * tmp2.yzw + tmp1.xyz;
                tmp2.yzw = tmp0.yyy - tmp1.xyz;
                tmp0.x = tmp0.z ? 1.0 : 0.0;
                tmp0.y = tmp0.z ? 0.5 : 1.0;
                o.sv_target.xyz = tmp0.xxx * tmp2.yzw + tmp1.xyz;
                tmp0.x = tmp2.x - tmp0.w;
                tmp0.x = saturate(tmp0.x * -3.0 + -0.5);
                tmp0.z = saturate(inp.color.w / _Out_Key);
                tmp0.z = tmp0.z + tmp2.x;
                tmp0.z = saturate(tmp0.z * 2.0 + -1.0);
                tmp0.x = tmp0.x * tmp0.z;
                tmp0.z = tmp2.x <= 0.5;
                tmp0.z = tmp0.z ? 1.0 : 0.0;
                tmp0.y = tmp0.y * tmp0.z;
                tmp0.x = tmp0.x * tmp0.y;
                tmp0.y = _OutLine_FallOff * 0.2499 + 0.25;
                tmp0.z = tmp2.x - tmp0.y;
                tmp0.y = 0.5 - tmp0.y;
                tmp0.y = -tmp0.z / tmp0.y;
                tmp0.y = saturate(tmp0.y + 1.0);
                tmp0.x = tmp0.y * tmp0.x;
                o.sv_target.w = tmp0.x * 0.75;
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
			// GpuProgramID 103766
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
			float _Repeat_Count;
			float _In_Key;
			float _Out_Key;
			float _OutLine_FallOff;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			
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
                float4 tmp1;
                tmp0.xy = inp.texcoord.yx * float2(2.0, 2.0) + float2(-1.0, -1.0);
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
                tmp0.x = max(tmp0.y, tmp0.x);
                tmp0.x = tmp0.x >= -tmp0.x;
                tmp0.y = tmp0.w < -tmp0.w;
                tmp0.x = tmp0.x ? tmp0.y : 0.0;
                tmp0.x = tmp0.x ? -tmp0.z : tmp0.z;
                tmp0.x = tmp0.x + 3.141593;
                tmp0.x = tmp0.x * _Repeat_Count;
                tmp0.x = tmp0.x * 0.7957747;
                tmp0.x = frac(tmp0.x);
                tmp0.x = tmp0.x <= 0.5;
                tmp0.x = tmp0.x ? 0.5 : 1.0;
                tmp0.yz = inp.texcoord.xy - float2(0.5, 0.5);
                tmp0.y = dot(tmp0.xy, tmp0.xy);
                tmp0.y = sqrt(tmp0.y);
                tmp0.z = tmp0.y <= 0.5;
                tmp0.z = tmp0.z ? 1.0 : 0.0;
                tmp0.x = tmp0.x * tmp0.z;
                tmp0.z = 1.0 - inp.color.w;
                tmp0.z = saturate(tmp0.z / _In_Key);
                tmp0.z = tmp0.y - tmp0.z;
                tmp0.z = saturate(tmp0.z * -3.0 + -0.5);
                tmp0.w = saturate(inp.color.w / _Out_Key);
                tmp0.w = tmp0.w + tmp0.y;
                tmp0.w = saturate(tmp0.w * 2.0 + -1.0);
                tmp0.z = tmp0.z * tmp0.w;
                tmp0.x = tmp0.z * tmp0.x;
                tmp0.z = _OutLine_FallOff * 0.2499 + 0.25;
                tmp0.y = tmp0.y - tmp0.z;
                tmp0.z = 0.5 - tmp0.z;
                tmp0.y = -tmp0.y / tmp0.z;
                tmp0.y = saturate(tmp0.y + 1.0);
                tmp0.x = tmp0.y * tmp0.x;
                o.sv_target.w = tmp0.x * 0.75;
                o.sv_target.xyz = float3(0.0, 0.0, 0.0);
                return o;
			}
			ENDCG
		}
		Pass {
			Name "ShadowCaster"
			Tags { "IGNOREPROJECTOR" = "true" "IsEmissive" = "true" "LIGHTMODE" = "SHADOWCASTER" "QUEUE" = "Transparent+0" "RenderType" = "Transparent" "SHADOWSUPPORT" = "true" }
			ColorMask RGB
			// GpuProgramID 200389
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"
			struct v2f
			{
				float4 position : SV_POSITION0;
				float2 texcoord1 : TEXCOORD1;
				float3 texcoord2 : TEXCOORD2;
				float4 texcoord3 : TEXCOORD3;
				float4 color : COLOR0;
			};
			struct fout
			{
				float4 sv_target : SV_Target0;
			};
			// $Globals ConstantBuffers for Vertex Shader
			// $Globals ConstantBuffers for Fragment Shader
			float _Repeat_Count;
			float _In_Key;
			float _Out_Key;
			float _OutLine_FallOff;
			// Custom ConstantBuffers for Vertex Shader
			// Custom ConstantBuffers for Fragment Shader
			// Texture params for Vertex Shader
			// Texture params for Fragment Shader
			sampler3D _DitherMaskLOD;
			
			// Keywords: SHADOWS_DEPTH UNITY_PASS_SHADOWCASTER
			v2f vert(appdata_full v)
			{
                v2f o;
                float4 tmp0;
                float4 tmp1;
                float4 tmp2;
                tmp0.x = dot(v.normal.xyz, unity_WorldToObject._m00_m10_m20);
                tmp0.y = dot(v.normal.xyz, unity_WorldToObject._m01_m11_m21);
                tmp0.z = dot(v.normal.xyz, unity_WorldToObject._m02_m12_m22);
                tmp0.w = dot(tmp0.xyz, tmp0.xyz);
                tmp0.w = rsqrt(tmp0.w);
                tmp0.xyz = tmp0.www * tmp0.xyz;
                tmp1 = v.vertex.yyyy * unity_ObjectToWorld._m01_m11_m21_m31;
                tmp1 = unity_ObjectToWorld._m00_m10_m20_m30 * v.vertex.xxxx + tmp1;
                tmp1 = unity_ObjectToWorld._m02_m12_m22_m32 * v.vertex.zzzz + tmp1;
                tmp1 = unity_ObjectToWorld._m03_m13_m23_m33 * v.vertex.wwww + tmp1;
                tmp2.xyz = -tmp1.xyz * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
                tmp0.w = dot(tmp2.xyz, tmp2.xyz);
                tmp0.w = rsqrt(tmp0.w);
                tmp2.xyz = tmp0.www * tmp2.xyz;
                tmp0.w = dot(tmp0.xyz, tmp2.xyz);
                tmp0.w = -tmp0.w * tmp0.w + 1.0;
                tmp0.w = sqrt(tmp0.w);
                tmp0.w = tmp0.w * unity_LightShadowBias.z;
                tmp0.xyz = -tmp0.xyz * tmp0.www + tmp1.xyz;
                tmp0.w = unity_LightShadowBias.z != 0.0;
                tmp0.xyz = tmp0.www ? tmp0.xyz : tmp1.xyz;
                tmp2 = tmp0.yyyy * unity_MatrixVP._m01_m11_m21_m31;
                tmp2 = unity_MatrixVP._m00_m10_m20_m30 * tmp0.xxxx + tmp2;
                tmp0 = unity_MatrixVP._m02_m12_m22_m32 * tmp0.zzzz + tmp2;
                tmp0 = unity_MatrixVP._m03_m13_m23_m33 * tmp1.wwww + tmp0;
                tmp1.x = unity_LightShadowBias.x / tmp0.w;
                tmp1.x = min(tmp1.x, 0.0);
                tmp1.x = max(tmp1.x, -1.0);
                tmp1.x = tmp0.z + tmp1.x;
                tmp1.y = min(tmp0.w, tmp1.x);
                tmp1.y = tmp1.y - tmp1.x;
                tmp0.z = unity_LightShadowBias.y * tmp1.y + tmp1.x;
                o.position = tmp0;
                o.texcoord3.zw = tmp0.zw;
                o.texcoord1.xy = v.texcoord.xy;
                tmp1.xyz = v.vertex.yyy * unity_ObjectToWorld._m01_m11_m21;
                tmp1.xyz = unity_ObjectToWorld._m00_m10_m20 * v.vertex.xxx + tmp1.xyz;
                tmp1.xyz = unity_ObjectToWorld._m02_m12_m22 * v.vertex.zzz + tmp1.xyz;
                o.texcoord2.xyz = unity_ObjectToWorld._m03_m13_m23 * v.vertex.www + tmp1.xyz;
                tmp0.y = tmp0.y * _ProjectionParams.x;
                tmp0.xz = tmp0.xw * float2(0.5, 0.5);
                tmp0.w = tmp0.y * 0.5;
                o.texcoord3.xy = tmp0.zz + tmp0.xw;
                o.color = v.color;
                return o;
			}
			// Keywords: SHADOWS_DEPTH UNITY_PASS_SHADOWCASTER
			fout frag(v2f inp)
			{
                fout o;
                float4 tmp0;
                float4 tmp1;
                tmp0.xy = inp.texcoord1.yx * float2(2.0, 2.0) + float2(-1.0, -1.0);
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
                tmp0.x = max(tmp0.y, tmp0.x);
                tmp0.x = tmp0.x >= -tmp0.x;
                tmp0.y = tmp0.w < -tmp0.w;
                tmp0.x = tmp0.x ? tmp0.y : 0.0;
                tmp0.x = tmp0.x ? -tmp0.z : tmp0.z;
                tmp0.x = tmp0.x + 3.141593;
                tmp0.x = tmp0.x * _Repeat_Count;
                tmp0.x = tmp0.x * 0.7957747;
                tmp0.x = frac(tmp0.x);
                tmp0.x = tmp0.x <= 0.5;
                tmp0.x = tmp0.x ? 0.5 : 1.0;
                tmp0.yz = inp.texcoord1.xy - float2(0.5, 0.5);
                tmp0.y = dot(tmp0.xy, tmp0.xy);
                tmp0.y = sqrt(tmp0.y);
                tmp0.z = tmp0.y <= 0.5;
                tmp0.z = tmp0.z ? 1.0 : 0.0;
                tmp0.x = tmp0.x * tmp0.z;
                tmp0.z = 1.0 - inp.color.w;
                tmp0.z = saturate(tmp0.z / _In_Key);
                tmp0.z = tmp0.y - tmp0.z;
                tmp0.z = saturate(tmp0.z * -3.0 + -0.5);
                tmp0.w = saturate(inp.color.w / _Out_Key);
                tmp0.w = tmp0.w + tmp0.y;
                tmp0.w = saturate(tmp0.w * 2.0 + -1.0);
                tmp0.z = tmp0.z * tmp0.w;
                tmp0.x = tmp0.z * tmp0.x;
                tmp0.z = _OutLine_FallOff * 0.2499 + 0.25;
                tmp0.y = tmp0.y - tmp0.z;
                tmp0.z = 0.5 - tmp0.z;
                tmp0.y = -tmp0.y / tmp0.z;
                tmp0.y = saturate(tmp0.y + 1.0);
                tmp0.x = tmp0.y * tmp0.x;
                tmp0.z = tmp0.x * 0.703125;
                tmp0.xy = inp.position.xy * float2(0.25, 0.25);
                tmp0 = tex3D(_DitherMaskLOD, tmp0.xyz);
                tmp0.x = tmp0.w - 0.01;
                tmp0.x = tmp0.x < 0.0;
                if (tmp0.x) {
                    discard;
                }
                o.sv_target = float4(0.0, 0.0, 0.0, 0.0);
                return o;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
	CustomEditor "ASEMaterialInspector"
}