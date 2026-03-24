Shader "Hidden/TextureAdapter"
{
  Properties
  {
    _Color ("Color", Color) = (1,1,1,1)
    _MainTex ("MainTex", 2D) = "white" {}
    [PerRendererData] _TargetRatio ("TargetRatio", Float) = 1
  }
  SubShader
  {
    Tags { "Queue" = "Transparent"  "RenderType"="Transparent" "CanUseSpriteAtlas"="true"  }
    ZWrite Off
    Cull Off
    Blend SrcAlpha OneMinusSrcAlpha
    Pass
    {
      CGPROGRAM
      #pragma vertex vert
      #pragma fragment frag

      #include "UnityCG.cginc"
      
      struct appdata_t
      {
        float4 vertex   : POSITION;
        float4 color : COLOR;
        float2 uv : TEXCOORD0;
      };
      
      struct v2f
      {
        float4 vertex   : POSITION;
        fixed4 color    : COLOR;
        float2 uv   : TEXCOORD0;
      };
      
      fixed4 _Color;
      sampler2D _MainTex;
      float _TargetRatio;
      
      v2f vert(appdata_t IN)
      {
        v2f OUT;
        OUT.vertex = UnityObjectToClipPos(IN.vertex);
        OUT.color = IN.color;
        OUT.uv = IN.uv;
        return OUT;
      }
      
      fixed4 frag(v2f IN) : SV_Target
      {
        float2 uv = IN.uv;
        if (_TargetRatio < 1) uv.x = uv.x * _TargetRatio + (1 - _TargetRatio) / 2;
        else if (_TargetRatio > 1) uv.y = uv.y / _TargetRatio + (1 - 1 / _TargetRatio) / 2;
        fixed4 result = tex2D(_MainTex, uv);
        result *= _Color * IN.color;
        return result;
      }
      ENDCG
    }
  }
}
