using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000058 RID: 88
public abstract class AbstractGoTween
{
	// Token: 0x1700007B RID: 123
	// (get) Token: 0x060002EE RID: 750 RVA: 0x0000EAA2 File Offset: 0x0000CCA2
	// (set) Token: 0x060002EF RID: 751 RVA: 0x0000EAAA File Offset: 0x0000CCAA
	public GoTweenState state { get; protected set; }

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000EAB3 File Offset: 0x0000CCB3
	// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000EABB File Offset: 0x0000CCBB
	public float duration { get; protected set; }

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000EAC4 File Offset: 0x0000CCC4
	// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000EACC File Offset: 0x0000CCCC
	public float totalDuration { get; protected set; }

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000EAD5 File Offset: 0x0000CCD5
	// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000EADD File Offset: 0x0000CCDD
	public float timeScale { get; set; }

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000EAE6 File Offset: 0x0000CCE6
	// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000EAEE File Offset: 0x0000CCEE
	public GoUpdateType updateType { get; protected set; }

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000EAF7 File Offset: 0x0000CCF7
	// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000EAFF File Offset: 0x0000CCFF
	public GoLoopType loopType { get; protected set; }

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060002FA RID: 762 RVA: 0x0000EB08 File Offset: 0x0000CD08
	// (set) Token: 0x060002FB RID: 763 RVA: 0x0000EB10 File Offset: 0x0000CD10
	public int iterations { get; protected set; }

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x060002FC RID: 764 RVA: 0x0000EB19 File Offset: 0x0000CD19
	// (set) Token: 0x060002FD RID: 765 RVA: 0x0000EB21 File Offset: 0x0000CD21
	public bool autoRemoveOnComplete { get; set; }

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x060002FE RID: 766 RVA: 0x0000EB2A File Offset: 0x0000CD2A
	// (set) Token: 0x060002FF RID: 767 RVA: 0x0000EB32 File Offset: 0x0000CD32
	public bool isReversed { get; protected set; }

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000300 RID: 768 RVA: 0x0000EB3B File Offset: 0x0000CD3B
	public float totalElapsedTime
	{
		get
		{
			return this._totalElapsedTime;
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000301 RID: 769 RVA: 0x0000EB43 File Offset: 0x0000CD43
	public bool isLoopoingBackOnPingPong
	{
		get
		{
			return this._isLoopingBackOnPingPong;
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x06000302 RID: 770 RVA: 0x0000EB4B File Offset: 0x0000CD4B
	public int completedIterations
	{
		get
		{
			return this._completedIterations;
		}
	}

	// Token: 0x06000303 RID: 771 RVA: 0x0000EB53 File Offset: 0x0000CD53
	public void setOnStartHandler(Action<AbstractGoTween> onStart)
	{
		this._onStart = onStart;
	}

	// Token: 0x06000304 RID: 772 RVA: 0x0000EB5C File Offset: 0x0000CD5C
	public void setOnCompleteHandler(Action<AbstractGoTween> onComplete)
	{
		this._onComplete = onComplete;
	}

	// Token: 0x06000305 RID: 773 RVA: 0x0000EB65 File Offset: 0x0000CD65
	protected virtual void onStart()
	{
		this._didStart = true;
		if (this._onStart != null)
		{
			this._onStart(this);
		}
	}

	// Token: 0x06000306 RID: 774 RVA: 0x0000EB82 File Offset: 0x0000CD82
	protected virtual void onComplete()
	{
		this._didComplete = true;
		if (this._onComplete != null)
		{
			this._onComplete(this);
		}
	}

	// Token: 0x06000307 RID: 775 RVA: 0x0000EBA0 File Offset: 0x0000CDA0
	public virtual bool update(float deltaTime)
	{
		if (!this._didStart)
		{
			this.onStart();
		}
		if (this.isReversed)
		{
			this._totalElapsedTime -= deltaTime;
		}
		else
		{
			this._totalElapsedTime += deltaTime;
		}
		this._totalElapsedTime = Mathf.Clamp(this._totalElapsedTime, 0f, this.totalDuration);
		this._completedIterations = (int)Mathf.Floor(this._totalElapsedTime / this.duration);
		this._isLoopingBackOnPingPong = false;
		if (this.loopType == GoLoopType.PingPong)
		{
			if (this.iterations < 0 && this._completedIterations % 2 != 0)
			{
				this._isLoopingBackOnPingPong = true;
			}
			else if (this.iterations > 0)
			{
				if (this.completedIterations >= this.iterations && this._completedIterations % 2 == 0)
				{
					this._isLoopingBackOnPingPong = true;
				}
				else if (this.completedIterations < this.iterations && this._completedIterations % 2 != 0)
				{
					this._isLoopingBackOnPingPong = true;
				}
			}
		}
		if (this.iterations > 0 && this._completedIterations >= this.iterations)
		{
			this._elapsedTime = this.duration;
			if (!this.isReversed)
			{
				this.state = GoTweenState.Complete;
			}
		}
		else if (this._totalElapsedTime < this.duration)
		{
			this._elapsedTime = this._totalElapsedTime;
		}
		else
		{
			this._elapsedTime = this._totalElapsedTime % this.duration;
		}
		if (this.isReversed && this._totalElapsedTime <= 0f)
		{
			this.state = GoTweenState.Complete;
		}
		return false;
	}

	// Token: 0x06000308 RID: 776
	public abstract bool isValid();

	// Token: 0x06000309 RID: 777
	public abstract bool removeTweenProperty(AbstractTweenProperty property);

	// Token: 0x0600030A RID: 778
	public abstract bool containsTweenProperty(AbstractTweenProperty property);

	// Token: 0x0600030B RID: 779
	public abstract List<AbstractTweenProperty> allTweenProperties();

	// Token: 0x0600030C RID: 780 RVA: 0x0000ED0B File Offset: 0x0000CF0B
	public virtual void destroy()
	{
		this.state = GoTweenState.Destroyed;
	}

	// Token: 0x0600030D RID: 781 RVA: 0x0000ED14 File Offset: 0x0000CF14
	public void pause()
	{
		this.state = GoTweenState.Paused;
	}

	// Token: 0x0600030E RID: 782 RVA: 0x0000ED1D File Offset: 0x0000CF1D
	public void play()
	{
		this.state = GoTweenState.Running;
	}

	// Token: 0x0600030F RID: 783 RVA: 0x0000ED26 File Offset: 0x0000CF26
	public void playForward()
	{
		this.isReversed = false;
		this.state = GoTweenState.Running;
	}

	// Token: 0x06000310 RID: 784 RVA: 0x0000ED36 File Offset: 0x0000CF36
	public void playBackwards()
	{
		this.isReversed = true;
		this.state = GoTweenState.Running;
	}

	// Token: 0x06000311 RID: 785
	public abstract void rewind();

	// Token: 0x06000312 RID: 786 RVA: 0x0000ED46 File Offset: 0x0000CF46
	public void restart(bool skipDelay = true)
	{
		this._didComplete = false;
		this.rewind();
		this.state = GoTweenState.Running;
	}

	// Token: 0x06000313 RID: 787 RVA: 0x0000ED5C File Offset: 0x0000CF5C
	public void reverse()
	{
		this.isReversed = !this.isReversed;
	}

	// Token: 0x06000314 RID: 788 RVA: 0x0000ED70 File Offset: 0x0000CF70
	public virtual void complete()
	{
		if (this.iterations < 0)
		{
			return;
		}
		this._elapsedTime = (this.isReversed ? 0f : this.duration);
		this._totalElapsedTime = (this.isReversed ? 0f : this.totalDuration);
		this._completedIterations = (this.isReversed ? 0 : this.iterations);
		this.state = GoTweenState.Running;
	}

	// Token: 0x06000315 RID: 789 RVA: 0x0000EDDC File Offset: 0x0000CFDC
	public virtual void goTo(float time)
	{
		if (this.loopType == GoLoopType.PingPong)
		{
			time = Mathf.Clamp(time, 0f, this.totalDuration * 2f);
		}
		else
		{
			time = Mathf.Clamp(time, 0f, this.totalDuration);
		}
		this._totalElapsedTime = time;
		this._elapsedTime = this._totalElapsedTime;
		if (this.iterations > 0 || this.iterations < 0)
		{
			this._completedIterations = (int)Mathf.Floor(this._totalElapsedTime / this.duration);
			if (this.loopType == GoLoopType.PingPong)
			{
				this._isLoopingBackOnPingPong = this._completedIterations % 2 != 0;
			}
			if (this.iterations < 0 || (this.iterations > 0 && this._completedIterations < this.iterations + 1))
			{
				this._elapsedTime = this._totalElapsedTime % this.duration;
			}
		}
		this.update(0f);
	}

	// Token: 0x06000316 RID: 790 RVA: 0x0000EEB9 File Offset: 0x0000D0B9
	public void goToAndPlay(float time)
	{
		this.state = GoTweenState.Running;
		this.goTo(time);
	}

	// Token: 0x06000317 RID: 791 RVA: 0x0000EEC9 File Offset: 0x0000D0C9
	public IEnumerator waitForCompletion()
	{
		while (this.state != GoTweenState.Complete && this.state != GoTweenState.Destroyed)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x0400019A RID: 410
	public int id;

	// Token: 0x040001A4 RID: 420
	protected bool _didStart;

	// Token: 0x040001A5 RID: 421
	protected bool _didComplete;

	// Token: 0x040001A6 RID: 422
	protected float _elapsedTime;

	// Token: 0x040001A7 RID: 423
	protected float _totalElapsedTime;

	// Token: 0x040001A8 RID: 424
	protected bool _isLoopingBackOnPingPong;

	// Token: 0x040001A9 RID: 425
	protected int _completedIterations;

	// Token: 0x040001AA RID: 426
	protected Action<AbstractGoTween> _onStart;

	// Token: 0x040001AB RID: 427
	protected Action<AbstractGoTween> _onComplete;
}
