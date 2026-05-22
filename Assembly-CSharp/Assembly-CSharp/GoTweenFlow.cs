using System;
using UnityEngine;

// Token: 0x02000078 RID: 120
public class GoTweenFlow : AbstractGoTweenCollection
{
	// Token: 0x060003C4 RID: 964 RVA: 0x00010FBD File Offset: 0x0000F1BD
	public GoTweenFlow()
		: this(new GoTweenCollectionConfig())
	{
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x000108ED File Offset: 0x0000EAED
	public GoTweenFlow(GoTweenCollectionConfig config)
		: base(config)
	{
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00010FCC File Offset: 0x0000F1CC
	private void insert(AbstractGoTweenCollection.TweenFlowItem item)
	{
		if (item.tween != null && !item.tween.isValid())
		{
			return;
		}
		if (float.IsInfinity(item.duration))
		{
			Debug.Log("adding a Tween with infinite iterations to a TweenFlow is not permitted");
			return;
		}
		if (item.tween != null)
		{
			Go.removeTween(item.tween);
		}
		this._tweenFlows.Add(item);
		this._tweenFlows.Sort((AbstractGoTweenCollection.TweenFlowItem x, AbstractGoTweenCollection.TweenFlowItem y) => x.startTime.CompareTo(y.startTime));
		base.duration = Mathf.Max(item.startTime + item.duration, base.duration);
		base.totalDuration = base.duration * (float)base.iterations;
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00011084 File Offset: 0x0000F284
	public GoTweenFlow insert(float startTime, AbstractGoTween tween)
	{
		AbstractGoTweenCollection.TweenFlowItem tweenFlowItem = new AbstractGoTweenCollection.TweenFlowItem(startTime, tween);
		this.insert(tweenFlowItem);
		return this;
	}
}
