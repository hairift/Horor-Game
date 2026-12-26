Shader "Rumah/Film" {
Properties { _MainTex ("Gambar",2D)="white"{} }
SubShader {
 Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment warna
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Bahaya, _Menu, _Terang;
 fixed4 warna(v2f_img data):SV_Target {
    float2 uv=data.uv;
    float2 jarak=(uv-.5)*1.45;
    float tepi=dot(jarak,jarak);
    float3 dasar=tex2D(_MainTex,uv).rgb;
    float abu=dot(dasar,float3(.299,.587,.114));
    dasar=lerp(dasar,abu.xxx,.22);
    dasar=dasar*_Terang*(1-.79*tepi)+float3(.012,.022,.026);
    dasar*=lerp(1,.12+.88*smoothstep(.04,.71,uv.x),_Menu);
    dasar+=float3(.32,.005,0)*tepi*_Bahaya;
    float bintik=frac(52.982*frac(dot(data.pos.xy+floor(_Time.y*22),float2(.06711,.005837))));
    return float4(dasar+(bintik-.5)*(.035+.06*_Bahaya),1);
 }
 ENDCG
 }
}
}
