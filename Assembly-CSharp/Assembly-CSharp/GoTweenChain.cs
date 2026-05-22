using System;
using UnityEngine;

// Token: 0x02000075 RID: 117
public class GoTweenChain : AbstractGoTweenCollection
{
	// Token: 0x0600038D RID: 909 RVA: 0x000108E0 File Offset: 0x0000EAE0
	public GoTweenChain()
		: this(new GoTweenCollectionConfig())
	{
	}

	// Token: 0x0600038E RID: 910 RVA: 0x000108ED File Offset: 0x0000EAED
	public GoTweenChain(GoTweenCollectionConfig config)
		: base(config)
	{
	}

	// Token: 0x0600038F RID: 911 RVA: 0x000108F8 File Offset: 0x0000EAF8
	private void append(AbstractGoTweenCollection.TweenFlowItem item)
	{
		if (item.tween != null && !item.tween.isValid())
		{
			return;
		}
		if (float.IsInfinity(item.duration))
		{
			Debug.Log("adding a Tween with infinite iterations to a TweenChain is not permitted");
			return;
		}
		if (item.tween != null)
		{
			Go.removeTween(item.tween);
		}
		this._tweenFlows.Add(item);
		base.duration += item.duration;
		if (base.iterations > 0)
		{
			base.totalDuration = base.duration * (float)base.iterations;
			return;
		}
		base.totalDuration = float.PositiveInfinity;
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00010990 File Offset: 0x0000EB90
	private void prepend(AbstractGoTweenCollection.TweenFlowItem item)
	{
		if (item.tween != null && !item.tween.isValid())
		{
			return;
		}
		if (float.IsInfinity(item.duration))
		{
			Debug.Log("adding a Tween with infinite iterations to a TweenChain is not permitted");
			return;
		}
		if (item.tween != null)
		{
			Go.removeTween(item.tween);
		}
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
		{
			tweenFlowItem.startTime += item.duration;
		}
		this._tweenFlows.Add(item);
		base.duration += item.duration;
		base.totalDuration = base.duration * (float)base.iterations;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00010A64 File Offset: 0x0000EC64
	public GoTweenChain append(AbstractGoTween tween)
	{
		AbstractGoTweenCollection.TweenFlowItem tweenFlowItem = new AbstractGoTweenCollection.TweenFlowItem(base.duration, tween);
		this.append(tweenFlowItem);
		return this;
	}

	// Token: 0x06000392 RID: 914 RVA: 0x00010A88 File Offset: 0x0000EC88
	public GoTweenChain appendDelay(float delay)
	{
		AbstractGoTweenCollection.TweenFlowItem tweenFlowItem = new AbstractGoTweenCollection.TweenFlowItem(base.duration, delay);
		this.append(tweenFlowItem);
		return this;
	}

	// Token: 0x06000393 RID: 915 RVA: 0x00010AAC File Offset: 0x0000ECAC
	public GoTweenChain prepend(AbstractGoTween tween)
	{
		AbstractGoTweenCollection.TweenFlowItem tweenFlowItem = new AbstractGoTweenCollection.TweenFlowItem(0f, tween);
		this.prepend(tweenFlowItem);
		return this;
	}

	// Token: 0x06000394 RID: 916 RVA: 0x00010AD0 File Offset: 0x0000ECD0
	public GoTweenChain prependDelay(float delay)
	{
		AbstractGoTweenCollection.TweenFlowItem tweenFlowItem = new AbstractGoTweenCollection.TweenFlowItem(0f, delay);
		this.prepend(tweenFlowItem);
		return this;
	}
}
