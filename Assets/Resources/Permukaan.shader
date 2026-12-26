Shader "Rumah/Malam" {
Properties {
 _MainTex ("Warna", 2D) = "white" {}
 _Benturan ("Relief", 2D) = "bump" {}
 _Color ("Nada", Color) = (1,1,1,1)
 _Nyala ("Pijar", Color) = (0,0,0,0)
}
SubShader {
 Tags { "RenderType"="Opaque" }
 Cull Off
 CGPROGRAM
 #pragma surface permukaan BlinnPhong fullforwardshadows addshadow
 #pragma target 3.0
 sampler2D _MainTex, _Benturan;
 fixed4 _Color, _Nyala;
 struct Input { float2 uv_MainTex; float3 worldPos; };
 void permukaan(Input masukan, inout SurfaceOutput hasil) {
    float2 uv=masukan.uv_MainTex;
    float3 arah=tex2D(_Benturan,uv).xyz*2-1;
    hasil.Normal=normalize(float3(arah.xy*.52,1));
    float tepi=saturate(min(masukan.worldPos.y,3.45-masukan.worldPos.y)*2);
    hasil.Albedo=tex2D(_MainTex,uv).rgb*_Color.rgb*(.65+.35*tepi);
    hasil.Gloss=.105;
    hasil.Specular=.18;
    hasil.Emission=_Nyala.rgb;
    hasil.Alpha=1;
 }
 ENDCG
}
Fallback "Diffuse"
}
