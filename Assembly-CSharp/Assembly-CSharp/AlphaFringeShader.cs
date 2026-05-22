using System;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class AlphaFringeShader : FShader
{
	// Token: 0x0600010F RID: 271 RVA: 0x00006F21 File Offset: 0x00005121
	public AlphaFringeShader(string name, string shaderName, int index)
		: base(name, Shader.Find(shaderName), index)
	{
		this.fringeScaleId = Shader.PropertyToID("_fringeScale");
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00006F48 File Offset: 0x00005148
	public override void Update(FFacetRenderLayer renderLayer)
	{
		float num = 1f;
		for (FNode fnode = ((renderLayer.Context.transform == null) ? renderLayer.stage : renderLayer.Context.transform); fnode != null; fnode = fnode.container)
		{
			num *= fnode.scale;
		}
		num = 1f / num;
		num *= Futile.displayScaleInverse;
		renderLayer.material.SetFloat(this.fringeScaleId, num);
	}

	// Token: 0x040000CB RID: 203
	private int fringeScaleId = -1;
}
