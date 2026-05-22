using System;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class MultiplicativeShader : FShader
{
	// Token: 0x17000029 RID: 41
	// (get) Token: 0x0600010B RID: 267 RVA: 0x00006EC5 File Offset: 0x000050C5
	// (set) Token: 0x0600010C RID: 268 RVA: 0x00006ECD File Offset: 0x000050CD
	public float StrengthScale { get; set; } = 2f;

	// Token: 0x0600010D RID: 269 RVA: 0x00006ED6 File Offset: 0x000050D6
	public MultiplicativeShader(string name, string shaderName, int index)
		: base(name, Shader.Find(shaderName), index)
	{
		this.strengthScaleId = Shader.PropertyToID("_StrengthScale");
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00006F08 File Offset: 0x00005108
	public override void Update(FFacetRenderLayer renderLayer)
	{
		renderLayer.material.SetFloat(this.strengthScaleId, this.StrengthScale);
	}

	// Token: 0x040000C9 RID: 201
	private int strengthScaleId = -1;
}
