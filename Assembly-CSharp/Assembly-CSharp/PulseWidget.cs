using System;

// Token: 0x02000313 RID: 787
public class PulseWidget : FContainer
{
	// Token: 0x06002155 RID: 8533 RVA: 0x000D7AD7 File Offset: 0x000D5CD7
	public PulseWidget(FNode sprite, bool repeat = true, float delay = 0f)
	{
		this.sprite = sprite;
		this.AddChild(this.sprite);
		this.isPulsing = true;
		this.DoPulse(delay);
		if (!repeat)
		{
			this.isPulsing = false;
		}
	}

	// Token: 0x06002156 RID: 8534 RVA: 0x000D7B0A File Offset: 0x000D5D0A
	public void Release()
	{
		this.isPulsing = false;
	}

	// Token: 0x1700084F RID: 2127
	// (get) Token: 0x06002157 RID: 8535 RVA: 0x000D7B13 File Offset: 0x000D5D13
	// (set) Token: 0x06002158 RID: 8536 RVA: 0x000D7B1B File Offset: 0x000D5D1B
	public bool IsPulsing
	{
		get
		{
			return this.isPulsing;
		}
		set
		{
			this.isPulsing = value;
		}
	}

	// Token: 0x06002159 RID: 8537 RVA: 0x000D7B24 File Offset: 0x000D5D24
	private void DoPulse(float delay = 0f)
	{
		if (this.isPulsing)
		{
			this.sprite.scale = 0f;
			this.sprite.alpha = 255;
			GoTweenFlow goTweenFlow = new GoTweenFlow();
			goTweenFlow.insert(0f, new GoTween(this.sprite, 1.567f, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.ExpoOut), null));
			goTweenFlow.insert(0f, new GoTween(this.sprite, 1.667f, new GoTweenConfig().floatProp("scale", 6f, false).setEaseType(GoEaseType.ExpoOut), null));
			goTweenFlow.setOnCompleteHandler(new Action<AbstractGoTween>(this.DoPulse));
			goTweenFlow.play();
			return;
		}
		base.RemoveFromContainer();
	}

	// Token: 0x0600215A RID: 8538 RVA: 0x000D7BED File Offset: 0x000D5DED
	private void DoPulse(AbstractGoTween tween)
	{
		this.DoPulse(0f);
	}

	// Token: 0x04001657 RID: 5719
	private FNode sprite;

	// Token: 0x04001658 RID: 5720
	private bool isPulsing;
}
