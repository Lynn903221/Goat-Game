Shader "OneMoreTime/Replay Era Window" {
 Properties {
  [PerRendererData] _MainTex("Sprite",2D)="white"{}
  _Center("Center",Vector)=(0,0,0,0)
  _Radius("Radius",Float)=2.6
  _Rim("Rim only",Float)=0
  _HoleCenter("Clear pocket",Vector)=(0,0,0,0)
  _HoleRadius("Clear pocket radius",Float)=0
  [HideInInspector] _Flip("Flip",Vector)=(1,1,1,1)
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
  Cull Off Lighting Off ZWrite Off ZTest Always
  Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;float4 _Center;float4 _Flip;float _Radius,_Rim,_HoleRadius;float4 _HoleCenter;
   struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;float4 color:COLOR;};
   v2f vert(appdata v){v2f o;v.vertex.xy*=_Flip.xy;o.vertex=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xy;o.uv=v.uv;o.color=v.color;return o;}
   fixed4 frag(v2f i):SV_Target {
    float d=distance(i.world,_Center.xy)/_Radius;
    float edge=1-smoothstep(.94,1,d);
    fixed4 c=tex2D(_MainTex,i.uv)*i.color;
    if(_HoleRadius>0)c.a*=smoothstep(.94,1,distance(i.world,_HoleCenter.xy)/_HoleRadius);
    c.a*=edge*lerp(1,smoothstep(.86,.95,d),_Rim);
    return c;
   }
   ENDCG
  }
 }
}
