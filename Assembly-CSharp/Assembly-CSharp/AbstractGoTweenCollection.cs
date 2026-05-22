using System;
using System.Collections.Generic;

// Token: 0x0200005A RID: 90
public class AbstractGoTweenCollection : AbstractGoTween
{
	// Token: 0x0600031F RID: 799 RVA: 0x0000EF50 File Offset: 0x0000D150
	public AbstractGoTweenCollection(GoTweenCollectionConfig config)
	{
		this.id = config.id;
		base.loopType = config.loopType;
		base.iterations = config.iterations;
		base.updateType = config.propertyUpdateType;
		this._onComplete = config.onCompleteHandler;
		this._onStart = config.onStartHandler;
		base.timeScale = 1f;
		base.state = GoTweenState.Paused;
		Go.addTween(this);
	}

	// Token: 0x06000320 RID: 800 RVA: 0x0000EFD0 File Offset: 0x0000D1D0
	public List<GoTween> tweensWithTarget(object target)
	{
		List<GoTween> list = new List<GoTween>();
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
		{
			if (tweenFlowItem.tween != null)
			{
				GoTween goTween = tweenFlowItem.tween as GoTween;
				if (goTween != null && goTween.target == target)
				{
					list.Add(goTween);
				}
				if (goTween == null)
				{
					AbstractGoTweenCollection abstractGoTweenCollection = tweenFlowItem.tween as AbstractGoTweenCollection;
					if (abstractGoTweenCollection != null)
					{
						List<GoTween> list2 = abstractGoTweenCollection.tweensWithTarget(target);
						if (list2.Count > 0)
						{
							list.AddRange(list2);
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x0000F07C File Offset: 0x0000D27C
	public bool anyTweensWithTarget(object target)
	{
		for (int i = 0; i < this._tweenFlows.Count; i++)
		{
			AbstractGoTweenCollection.TweenFlowItem tweenFlowItem = this._tweenFlows[i];
			if (tweenFlowItem.tween != null)
			{
				GoTween goTween = tweenFlowItem.tween as GoTween;
				if (goTween != null && goTween.target == target)
				{
					return true;
				}
				if (goTween == null)
				{
					AbstractGoTweenCollection abstractGoTweenCollection = tweenFlowItem.tween as AbstractGoTweenCollection;
					if (abstractGoTweenCollection != null && abstractGoTweenCollection.anyTweensWithTarget(target))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x0000F0EC File Offset: 0x0000D2EC
	public override bool removeTweenProperty(AbstractTweenProperty property)
	{
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
		{
			if (tweenFlowItem.tween != null && tweenFlowItem.tween.removeTweenProperty(property))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000323 RID: 803 RVA: 0x0000F158 File Offset: 0x0000D358
	public override bool containsTweenProperty(AbstractTweenProperty property)
	{
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
		{
			if (tweenFlowItem.tween != null && tweenFlowItem.tween.containsTweenProperty(property))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
	public override List<AbstractTweenProperty> allTweenProperties()
	{
		List<AbstractTweenProperty> list = new List<AbstractTweenProperty>();
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
		{
			if (tweenFlowItem.tween != null)
			{
				list.AddRange(tweenFlowItem.tween.allTweenProperties());
			}
		}
		return list;
	}

	// Token: 0x06000325 RID: 805 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool isValid()
	{
		return true;
	}

	// Token: 0x06000326 RID: 806 RVA: 0x0000F234 File Offset: 0x0000D434
	public override bool update(float deltaTime)
	{
		base.update(deltaTime);
		float num = (this._isLoopingBackOnPingPong ? (base.duration - this._elapsedTime) : this._elapsedTime);
		if (base.state == GoTweenState.Complete)
		{
			foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
			{
				if (tweenFlowItem.tween != null && tweenFlowItem.tween.state != GoTweenState.Complete)
				{
					tweenFlowItem.tween.complete();
					tweenFlowItem.tween.update(0f);
				}
			}
			if (!this._didComplete)
			{
				this.onComplete();
			}
			return true;
		}
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem2 in this._tweenFlows)
		{
			if (tweenFlowItem2.tween != null && tweenFlowItem2.startTime < num)
			{
				float num2 = num - tweenFlowItem2.startTime;
				tweenFlowItem2.tween.goTo(num2);
			}
		}
		return false;
	}

	// Token: 0x06000327 RID: 807 RVA: 0x0000F358 File Offset: 0x0000D558
	public override void rewind()
	{
		base.state = GoTweenState.Paused;
		this._elapsedTime = (this._totalElapsedTime = 0f);
		this._isLoopingBackOnPingPong = false;
		this._completedIterations = 0;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x0000F390 File Offset: 0x0000D590
	public override void complete()
	{
		if (base.iterations < 0)
		{
			return;
		}
		base.complete();
		foreach (AbstractGoTweenCollection.TweenFlowItem tweenFlowItem in this._tweenFlows)
		{
			if (tweenFlowItem.tween != null)
			{
				tweenFlowItem.tween.goTo(tweenFlowItem.tween.totalDuration);
			}
		}
	}

	// Token: 0x040001AF RID: 431
	protected List<AbstractGoTweenCollection.TweenFlowItem> _tweenFlows = new List<AbstractGoTweenCollection.TweenFlowItem>();

	// Token: 0x0200005B RID: 91
	protected class TweenFlowItem
	{
		// Token: 0x06000329 RID: 809 RVA: 0x0000F40C File Offset: 0x0000D60C
		public TweenFlowItem(float startTime, AbstractGoTween tween)
		{
			this.tween = tween;
			this.startTime = startTime;
			this.duration = tween.totalDuration;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000F42E File Offset: 0x0000D62E
		public TweenFlowItem(float startTime, float duration)
		{
			this.duration = duration;
			this.startTime = startTime;
		}

		// Token: 0x040001B0 RID: 432
		public float startTime;

		// Token: 0x040001B1 RID: 433
		public float duration;

		// Token: 0x040001B2 RID: 434
		public AbstractGoTween tween;
	}
}
