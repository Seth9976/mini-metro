using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000074 RID: 116
public class GoTween : AbstractGoTween
{
	// Token: 0x1700008C RID: 140
	// (get) Token: 0x06000377 RID: 887 RVA: 0x00010462 File Offset: 0x0000E662
	// (set) Token: 0x06000378 RID: 888 RVA: 0x0001046A File Offset: 0x0000E66A
	public object target { get; private set; }

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x06000379 RID: 889 RVA: 0x00010473 File Offset: 0x0000E673
	// (set) Token: 0x0600037A RID: 890 RVA: 0x0001047B File Offset: 0x0000E67B
	public float delay { get; private set; }

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x0600037B RID: 891 RVA: 0x00010484 File Offset: 0x0000E684
	// (set) Token: 0x0600037C RID: 892 RVA: 0x0001048C File Offset: 0x0000E68C
	public bool isFrom { get; private set; }

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x0600037D RID: 893 RVA: 0x00010495 File Offset: 0x0000E695
	// (set) Token: 0x0600037E RID: 894 RVA: 0x000104A0 File Offset: 0x0000E6A0
	public GoEaseType easeType
	{
		get
		{
			return this._easeType;
		}
		set
		{
			this._easeType = value;
			foreach (AbstractTweenProperty abstractTweenProperty in this._tweenPropertyList)
			{
				abstractTweenProperty.setEaseType(value);
			}
		}
	}

	// Token: 0x0600037F RID: 895 RVA: 0x000104F8 File Offset: 0x0000E6F8
	public GoTween(object target, float duration, GoTweenConfig config, Action<AbstractGoTween> onComplete = null)
	{
		base.autoRemoveOnComplete = true;
		this.target = target;
		this.targetTypeString = target.GetType().ToString();
		base.duration = duration;
		this.id = config.id;
		this.delay = config.delay;
		base.loopType = config.loopType;
		base.iterations = config.iterations;
		this._easeType = config.easeType;
		base.updateType = config.propertyUpdateType;
		this.isFrom = config.isFrom;
		base.timeScale = (float)config.timeScale;
		this._onComplete = config.onCompleteHandler;
		this._onStart = config.onStartHandler;
		if (config.isPaused)
		{
			base.state = GoTweenState.Paused;
		}
		if (onComplete != null)
		{
			this._onComplete = onComplete;
		}
		for (int i = 0; i < config.tweenProperties.Count; i++)
		{
			AbstractTweenProperty abstractTweenProperty = config.tweenProperties[i];
			if (abstractTweenProperty.isInitialized)
			{
				abstractTweenProperty = abstractTweenProperty.clone();
			}
			this.addTweenProperty(abstractTweenProperty);
		}
		if (base.iterations < 0)
		{
			base.totalDuration = float.PositiveInfinity;
			return;
		}
		base.totalDuration = (float)base.iterations * duration;
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00010630 File Offset: 0x0000E830
	public override bool update(float deltaTime)
	{
		if (Go.validateTargetObjectsEachTick && (this.target == null || this.target.Equals(null)))
		{
			Debug.LogWarning("target validation failed. destroying the tween to avoid errors. Target type: " + this.targetTypeString);
			base.autoRemoveOnComplete = true;
			return true;
		}
		if (!this._delayComplete && this._elapsedDelay < this.delay)
		{
			if (base.timeScale != 0f)
			{
				this._elapsedDelay += deltaTime / base.timeScale;
			}
			if (this._elapsedDelay >= this.delay)
			{
				this._delayComplete = true;
			}
			return false;
		}
		base.update(deltaTime);
		float num = (this._isLoopingBackOnPingPong ? (base.duration - this._elapsedTime) : this._elapsedTime);
		for (int i = 0; i < this._tweenPropertyList.Count; i++)
		{
			this._tweenPropertyList[i].tick(num);
		}
		if (base.state == GoTweenState.Complete)
		{
			if (!this._didComplete)
			{
				this.onComplete();
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000381 RID: 897 RVA: 0x0001072F File Offset: 0x0000E92F
	public override bool isValid()
	{
		return this.target != null;
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0001073C File Offset: 0x0000E93C
	public void addTweenProperty(AbstractTweenProperty tweenProp)
	{
		if (!tweenProp.validateTarget(this.target))
		{
			Debug.Log("tween failed to validate target: " + ((tweenProp != null) ? tweenProp.ToString() : null));
			return;
		}
		if (this._tweenPropertyList.Contains(tweenProp))
		{
			Debug.Log("not adding tween property because one already exists: " + ((tweenProp != null) ? tweenProp.ToString() : null));
			return;
		}
		this._tweenPropertyList.Add(tweenProp);
		tweenProp.init(this);
	}

	// Token: 0x06000383 RID: 899 RVA: 0x000107B2 File Offset: 0x0000E9B2
	public override bool removeTweenProperty(AbstractTweenProperty property)
	{
		if (this._tweenPropertyList.Contains(property))
		{
			this._tweenPropertyList.Remove(property);
			return true;
		}
		return false;
	}

	// Token: 0x06000384 RID: 900 RVA: 0x000107D2 File Offset: 0x0000E9D2
	public override bool containsTweenProperty(AbstractTweenProperty property)
	{
		return this._tweenPropertyList.Contains(property);
	}

	// Token: 0x06000385 RID: 901 RVA: 0x000107E0 File Offset: 0x0000E9E0
	public void clearTweenProperties()
	{
		this._tweenPropertyList.Clear();
	}

	// Token: 0x06000386 RID: 902 RVA: 0x000107ED File Offset: 0x0000E9ED
	public override List<AbstractTweenProperty> allTweenProperties()
	{
		return this._tweenPropertyList;
	}

	// Token: 0x06000387 RID: 903 RVA: 0x000107F8 File Offset: 0x0000E9F8
	protected override void onStart()
	{
		base.onStart();
		for (int i = 0; i < this._tweenPropertyList.Count; i++)
		{
			this._tweenPropertyList[i].prepareForUse();
		}
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00010832 File Offset: 0x0000EA32
	public override void destroy()
	{
		base.destroy();
		this._tweenPropertyList.Clear();
		this.target = null;
	}

	// Token: 0x06000389 RID: 905 RVA: 0x0001084C File Offset: 0x0000EA4C
	public override void goTo(float time)
	{
		this._delayComplete = true;
		this._elapsedDelay = this.delay;
		base.goTo(time);
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00010868 File Offset: 0x0000EA68
	public override void rewind()
	{
		this.rewind(true);
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00010874 File Offset: 0x0000EA74
	public void rewind(bool skipDelay)
	{
		base.state = GoTweenState.Paused;
		this._elapsedTime = (this._totalElapsedTime = 0f);
		this._elapsedDelay = (skipDelay ? base.duration : 0f);
		this._delayComplete = skipDelay;
		this._isLoopingBackOnPingPong = false;
		this._completedIterations = 0;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x000108C7 File Offset: 0x0000EAC7
	public override void complete()
	{
		if (base.iterations < 0)
		{
			return;
		}
		base.complete();
		this._delayComplete = true;
	}

	// Token: 0x0400020D RID: 525
	private float _elapsedDelay;

	// Token: 0x0400020E RID: 526
	private bool _delayComplete;

	// Token: 0x04000210 RID: 528
	private List<AbstractTweenProperty> _tweenPropertyList = new List<AbstractTweenProperty>();

	// Token: 0x04000211 RID: 529
	private string targetTypeString;

	// Token: 0x04000212 RID: 530
	private GoEaseType _easeType;
}
