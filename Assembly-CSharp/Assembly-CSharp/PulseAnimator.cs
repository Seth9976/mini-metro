using System;

// Token: 0x02000310 RID: 784
public class PulseAnimator
{
	// Token: 0x06002145 RID: 8517 RVA: 0x000D7865 File Offset: 0x000D5A65
	public PulseAnimator(FNode target)
	{
		this.target = target;
		this.defaultScale = this.target.scale;
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x000D7890 File Offset: 0x000D5A90
	public void Reset()
	{
		this.remainingAnimationTime = -1f;
		this.target.scale = this.defaultScale;
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x000D78AE File Offset: 0x000D5AAE
	public bool Start(PulseAnimator.PlayMode playMode, int loopCount)
	{
		this.remainingLoopCount = loopCount;
		if (this.remainingAnimationTime <= 0f)
		{
			this.remainingAnimationTime = 0f;
			if (playMode == PulseAnimator.PlayMode.Now)
			{
				this.StartAnimation();
			}
		}
		return true;
	}

	// Token: 0x06002148 RID: 8520 RVA: 0x000D78D9 File Offset: 0x000D5AD9
	public void Stop()
	{
		this.remainingLoopCount = 0;
	}

	// Token: 0x06002149 RID: 8521 RVA: 0x000D78E2 File Offset: 0x000D5AE2
	public bool Pulse()
	{
		if (this.remainingLoopCount != 0 && this.remainingAnimationTime <= 0f)
		{
			this.StartAnimation();
			return true;
		}
		return false;
	}

	// Token: 0x0600214A RID: 8522 RVA: 0x000D7902 File Offset: 0x000D5B02
	public bool WillPulse(float latency)
	{
		return this.remainingLoopCount != 0 && this.remainingAnimationTime - latency < 0f;
	}

	// Token: 0x1700084D RID: 2125
	// (get) Token: 0x0600214B RID: 8523 RVA: 0x000D791D File Offset: 0x000D5B1D
	public bool IsPulsing
	{
		get
		{
			return this.remainingLoopCount > 0 || this.remainingAnimationTime > 0f;
		}
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x000D7938 File Offset: 0x000D5B38
	public void Update(float unsyncedDelta)
	{
		if (this.remainingAnimationTime > 0f)
		{
			this.remainingAnimationTime -= unsyncedDelta;
			if (this.remainingAnimationTime <= 0f)
			{
				this.EndAnimation();
				return;
			}
			float num = this.defaultScale * 1.75f;
			float num2 = 0.70000005f - this.remainingAnimationTime;
			if (num2 < 0.05f)
			{
				this.target.scale = GoEaseSinusoidal.EaseInOut(num2, this.initialScale, num - this.initialScale, 0.05f);
				return;
			}
			if (!this.hasPeaked)
			{
				this.hasPeaked = true;
				if (this.SignalPeak != null)
				{
					this.SignalPeak();
				}
			}
			num2 -= 0.1f;
			if (num2 < 0f)
			{
				this.target.scale = num;
				return;
			}
			if (num2 < 0.6f)
			{
				this.target.scale = GoEaseElastic.EaseOut(num2, num, this.defaultScale - num, 0.6f);
				return;
			}
			this.target.scale = this.defaultScale;
		}
	}

	// Token: 0x1700084E RID: 2126
	// (get) Token: 0x0600214D RID: 8525 RVA: 0x000D7A36 File Offset: 0x000D5C36
	// (set) Token: 0x0600214E RID: 8526 RVA: 0x000D7A3E File Offset: 0x000D5C3E
	public float DefaultScale
	{
		get
		{
			return this.defaultScale;
		}
		set
		{
			this.defaultScale = value;
		}
	}

	// Token: 0x0600214F RID: 8527 RVA: 0x000D7A48 File Offset: 0x000D5C48
	private void StartAnimation()
	{
		if (this.remainingLoopCount != 0)
		{
			if (this.remainingLoopCount > 0)
			{
				this.remainingLoopCount--;
			}
			this.remainingAnimationTime = 0.70000005f;
			this.initialScale = this.target.scale;
			this.hasPeaked = false;
			return;
		}
		this.EndAnimation();
	}

	// Token: 0x06002150 RID: 8528 RVA: 0x000D7A9E File Offset: 0x000D5C9E
	private void EndAnimation()
	{
		this.remainingAnimationTime = -1f;
		this.target.scale = this.defaultScale;
		if (this.remainingLoopCount == 0 && this.SignalEnd != null)
		{
			this.SignalEnd();
		}
	}

	// Token: 0x04001648 RID: 5704
	private FNode target;

	// Token: 0x04001649 RID: 5705
	private float defaultScale;

	// Token: 0x0400164A RID: 5706
	private float remainingAnimationTime = -1f;

	// Token: 0x0400164B RID: 5707
	private int remainingLoopCount;

	// Token: 0x0400164C RID: 5708
	private float initialScale;

	// Token: 0x0400164D RID: 5709
	private bool hasPeaked;

	// Token: 0x0400164E RID: 5710
	public PulseAnimator.SignalDelegate SignalPeak;

	// Token: 0x0400164F RID: 5711
	public PulseAnimator.SignalDelegate SignalEnd;

	// Token: 0x04001650 RID: 5712
	private const float GrowDuration = 0.05f;

	// Token: 0x04001651 RID: 5713
	private const float ShrinkDelay = 0.1f;

	// Token: 0x04001652 RID: 5714
	private const float ShrinkDuration = 0.6f;

	// Token: 0x04001653 RID: 5715
	private const float AnimationDuration = 0.70000005f;

	// Token: 0x02000311 RID: 785
	public enum PlayMode
	{
		// Token: 0x04001655 RID: 5717
		Now,
		// Token: 0x04001656 RID: 5718
		Pulse
	}

	// Token: 0x02000312 RID: 786
	// (Invoke) Token: 0x06002152 RID: 8530
	public delegate void SignalDelegate();
}
