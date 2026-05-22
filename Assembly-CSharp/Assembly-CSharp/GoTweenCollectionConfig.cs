using System;

// Token: 0x02000076 RID: 118
public class GoTweenCollectionConfig
{
	// Token: 0x06000395 RID: 917 RVA: 0x00010AF1 File Offset: 0x0000ECF1
	public GoTweenCollectionConfig setIterations(int iterations)
	{
		this.iterations = iterations;
		return this;
	}

	// Token: 0x06000396 RID: 918 RVA: 0x00010AFB File Offset: 0x0000ECFB
	public GoTweenCollectionConfig setIterations(int iterations, GoLoopType loopType)
	{
		this.iterations = iterations;
		this.loopType = loopType;
		return this;
	}

	// Token: 0x06000397 RID: 919 RVA: 0x00010B0C File Offset: 0x0000ED0C
	public GoTweenCollectionConfig setUpdateType(GoUpdateType setUpdateType)
	{
		this.propertyUpdateType = setUpdateType;
		return this;
	}

	// Token: 0x06000398 RID: 920 RVA: 0x00010B16 File Offset: 0x0000ED16
	public GoTweenCollectionConfig onComplete(Action<AbstractGoTween> onComplete)
	{
		this.onCompleteHandler = onComplete;
		return this;
	}

	// Token: 0x06000399 RID: 921 RVA: 0x00010B20 File Offset: 0x0000ED20
	public GoTweenCollectionConfig onStart(Action<AbstractGoTween> onStart)
	{
		this.onStartHandler = onStart;
		return this;
	}

	// Token: 0x0600039A RID: 922 RVA: 0x00010B2A File Offset: 0x0000ED2A
	public GoTweenCollectionConfig setId(int id)
	{
		this.id = id;
		return this;
	}

	// Token: 0x04000213 RID: 531
	public int id;

	// Token: 0x04000214 RID: 532
	public int iterations = 1;

	// Token: 0x04000215 RID: 533
	public GoLoopType loopType = Go.defaultLoopType;

	// Token: 0x04000216 RID: 534
	public GoUpdateType propertyUpdateType = Go.defaultUpdateType;

	// Token: 0x04000217 RID: 535
	public Action<AbstractGoTween> onCompleteHandler;

	// Token: 0x04000218 RID: 536
	public Action<AbstractGoTween> onStartHandler;
}
