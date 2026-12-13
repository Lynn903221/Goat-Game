Shader "OneMoreTime/Mist Clear Pocket" {
 Properties {
  [PerRendererData] _MainTex("Sprite",2D)="white"{}
  _Center("Center",Vector)=(0,0,0,0)
  _Radius("Radius",Float)=2.6
  _Rim("Rim only",Float)=0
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
   sampler2D _MainTex;float4 _Center;float4 _Flip;float _Radius,_Rim;
   struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;float4 color:COLOR;};
   v2f vert(appdata v){v2f o;v.vertex.xy*=_Flip.xy;o.vertex=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xy;o.uv=v.uv;o.color=v.color;return o;}
   fixed4 frag(v2f i):SV_Target {
    float d=distance(i.world,_Center.xy)/_Radius;
    float edge=smoothstep(.94,1,d);
    fixed4 c=tex2D(_MainTex,i.uv)*i.color;
    c.a*=edge;
    return c;
   }
   ENDCG
  }
 }
}
