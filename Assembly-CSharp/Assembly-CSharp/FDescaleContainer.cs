using System;
using UnityEngine;

// Token: 0x0200018B RID: 395
public class FDescaleContainer : FContainer
{
	// Token: 0x0600118E RID: 4494 RVA: 0x00064C47 File Offset: 0x00062E47
	public override void AddChild(FNode node)
	{
		node.scale = this.descale;
		base.AddChild(node);
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x00064C5C File Offset: 0x00062E5C
	public void SetScale(float scale)
	{
		scale = (Mathf.Approximately(scale, 0f) ? 0f : (1f / scale));
		if (this.descale == scale)
		{
			return;
		}
		this.descale = scale;
		for (int i = 0; i < base.GetChildCount(); i++)
		{
			base.GetChildAt(i).scale = this.descale;
		}
	}

	// Token: 0x04000A21 RID: 2593
	private float descale;
}
