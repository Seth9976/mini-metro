using System;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class FDelayedCallback
{
	// Token: 0x06000258 RID: 600 RVA: 0x0000C478 File Offset: 0x0000A678
	public FDelayedCallback(Action func, float delayTime)
	{
		this.func = func;
		this.delayTime = delayTime;
		this.timeRemaining = delayTime;
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000259 RID: 601 RVA: 0x0000C495 File Offset: 0x0000A695
	public float percentComplete
	{
		get
		{
			return Mathf.Clamp01(1f - this.timeRemaining / this.delayTime);
		}
	}

	// Token: 0x04000179 RID: 377
	public float delayTime;

	// Token: 0x0400017A RID: 378
	public float timeRemaining;

	// Token: 0x0400017B RID: 379
	public Action func;
}
