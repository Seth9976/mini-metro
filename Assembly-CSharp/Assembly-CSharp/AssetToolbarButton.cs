using System;
using UI;
using UnityEngine;

// Token: 0x020001B8 RID: 440
public class AssetToolbarButton : CircleButton
{
	// Token: 0x170005CC RID: 1484
	// (get) Token: 0x0600144C RID: 5196 RVA: 0x00079114 File Offset: 0x00077314
	// (set) Token: 0x0600144D RID: 5197 RVA: 0x0007911C File Offset: 0x0007731C
	public AssetToolbarAtom Atom { get; set; }

	// Token: 0x0600144E RID: 5198 RVA: 0x00079128 File Offset: 0x00077328
	public AssetToolbarButton(AssetToolbar toolbar, ButtonContext buttonContext, bool onSecondRow = false)
		: base(toolbar.Theme, buttonContext, 1, -1, !toolbar.IsHorizontal, Main.AspectRatioDelta, true)
	{
		this.toolbar = toolbar;
		base.TouchTolerance = 0f;
		this.alertAnimator = new PulseAnimator(this.circleContainer);
		this.alertAnimator.SignalPeak = new PulseAnimator.SignalDelegate(this.OnThump);
		this.alertAnimator.SignalEnd = new PulseAnimator.SignalDelegate(this.OnThump);
		this.alertAnimator.DefaultScale = base.Radius;
		this.onSecondRow = onSecondRow;
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x000791C0 File Offset: 0x000773C0
	public virtual void Restart()
	{
		base.IsActive = true;
		base.IsSelected = false;
		this.Position = 0f;
		this.height = 0f;
		if (this.onSecondRow)
		{
			this.Position = -this.AtomWidth;
			this.height = -this.AtomWidth;
		}
		this.isForcedUp = false;
		if (this.tween != null)
		{
			this.tween.destroy();
			this.tween = null;
		}
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HideCount()
	{
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void ShowCount()
	{
	}

	// Token: 0x170005CD RID: 1485
	// (get) Token: 0x06001452 RID: 5202 RVA: 0x00079234 File Offset: 0x00077434
	// (set) Token: 0x06001453 RID: 5203 RVA: 0x0007923C File Offset: 0x0007743C
	public bool IsForcedUp
	{
		get
		{
			return this.isForcedUp;
		}
		set
		{
			if (this.isForcedUp == value)
			{
				return;
			}
			this.isForcedUp = value;
			if (!this.isForcedUp)
			{
				if (this.tween != null)
				{
					this.tween.destroy();
					this.tween = Go.to(this, AssetToolbarButton.DownTweenDuration, new GoTweenConfig().floatProp("Height", this.toolbar.DownY, false).setEaseType(GoEaseType.BackIn));
				}
				return;
			}
			if (this.tween != null)
			{
				this.tween.destroy();
			}
			if (this.Position >= this.ButtonUpY)
			{
				this.Position = this.ButtonUpY;
				this.height = this.Position;
				return;
			}
			this.tween = Go.to(this, AssetToolbarButton.UpTweenDuration, new GoTweenConfig().floatProp("Height", this.ButtonUpY, false).setEaseType(GoEaseType.ElasticOut));
		}
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x00079314 File Offset: 0x00077514
	public void SetIsForcedUp(bool forceUp, float panelHeight, float delay = 0f)
	{
		if (forceUp == this.IsForcedUp)
		{
			return;
		}
		if (this.tween != null)
		{
			this.tween.destroy();
			this.tween = null;
		}
		if (forceUp)
		{
			this.tween = Go.to(this, AssetToolbarButton.UpTweenDuration, new GoTweenConfig().floatProp("Height", this.ButtonUpY, false).setEaseType(GoEaseType.ElasticOut).setDelay(delay));
			this.isForcedUp = true;
			return;
		}
		if (this.Position > panelHeight)
		{
			this.tween = Go.to(this, AssetToolbarButton.DownTweenDuration, new GoTweenConfig().floatProp("Height", this.toolbar.DownY, false).setEaseType(GoEaseType.BackIn).setDelay(delay));
		}
		this.isForcedUp = false;
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x000793CD File Offset: 0x000775CD
	public virtual void Update(TimeInterval time)
	{
		this.alertAnimator.Update(time.UnsyncedDelta);
	}

	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x06001456 RID: 5206 RVA: 0x000793E0 File Offset: 0x000775E0
	public bool IsUp
	{
		get
		{
			return this.Position >= this.ButtonUpY;
		}
	}

	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x06001457 RID: 5207 RVA: 0x000793F3 File Offset: 0x000775F3
	public bool IsDown
	{
		get
		{
			return this.Position <= this.toolbar.DownY;
		}
	}

	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x06001458 RID: 5208 RVA: 0x0007940C File Offset: 0x0007760C
	public float TimeUntilForcedUp
	{
		get
		{
			if (!this.IsForcedUp)
			{
				return -1f;
			}
			if (this.tween == null)
			{
				return 0f;
			}
			if (this.tween.totalElapsedTime > 0f)
			{
				return this.tween.duration - this.tween.totalElapsedTime;
			}
			return this.tween.duration + this.tween.delay;
		}
	}

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x06001459 RID: 5209 RVA: 0x00079476 File Offset: 0x00077676
	// (set) Token: 0x0600145A RID: 5210 RVA: 0x0007947E File Offset: 0x0007767E
	public bool IsAlerting
	{
		get
		{
			return this.isAlerting;
		}
		set
		{
			if (this.isAlerting != value)
			{
				this.isAlerting = value;
				this.HandleAlertChanged(this.isAlerting);
				if (this.isAlerting)
				{
					this.alertAnimator.Start(PulseAnimator.PlayMode.Pulse, -1);
					return;
				}
				this.alertAnimator.Stop();
			}
		}
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x000794BE File Offset: 0x000776BE
	public void ScheduleAudioEvents(float latency)
	{
		if (this.alertAnimator.WillPulse(latency))
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.AssetPulse, this, null, -1f, GameScreen.None, false));
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x000794EC File Offset: 0x000776EC
	public void UpdateHeight(bool isPanelUp, float panelHeight)
	{
		float num = panelHeight;
		if (this.onSecondRow)
		{
			num -= this.AtomWidth;
		}
		if (this.tween != null && (this.tween.state == GoTweenState.Complete || this.tween.state == GoTweenState.Destroyed))
		{
			this.tween = null;
		}
		if (this.IsForcedUp)
		{
			this.Position = Mathf.Max(this.height, num) + this.heightOffset;
			return;
		}
		if (num >= base.y && this.tween != null)
		{
			this.tween.destroy();
			this.tween = null;
		}
		if (this.tween == null)
		{
			this.Height = num;
		}
	}

	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x0600145D RID: 5213 RVA: 0x0007958B File Offset: 0x0007778B
	// (set) Token: 0x0600145E RID: 5214 RVA: 0x00079593 File Offset: 0x00077793
	public float Height
	{
		get
		{
			return this.Position;
		}
		set
		{
			this.height = value;
			this.Position = value + this.heightOffset;
		}
	}

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x0600145F RID: 5215 RVA: 0x000795AA File Offset: 0x000777AA
	// (set) Token: 0x06001460 RID: 5216 RVA: 0x000795B2 File Offset: 0x000777B2
	public float HeightOffset
	{
		get
		{
			return this.heightOffset;
		}
		set
		{
			this.heightOffset = value;
		}
	}

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x06001461 RID: 5217 RVA: 0x000748EE File Offset: 0x00072AEE
	public virtual Vector2 NewAssetPosition
	{
		get
		{
			return this.toolbar.GetGlobalButtonPosition(base.GetPosition());
		}
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x000795BB File Offset: 0x000777BB
	public override void Pulse()
	{
		this.alertAnimator.Pulse();
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x000795C9 File Offset: 0x000777C9
	public void Thump()
	{
		if (!this.alertAnimator.IsPulsing)
		{
			this.alertAnimator.Start(PulseAnimator.PlayMode.Now, 1);
		}
	}

	// Token: 0x170005D5 RID: 1493
	// (get) Token: 0x06001464 RID: 5220 RVA: 0x000795E6 File Offset: 0x000777E6
	// (set) Token: 0x06001465 RID: 5221 RVA: 0x000795EE File Offset: 0x000777EE
	public bool IsFrozen
	{
		get
		{
			return this.isFrozen;
		}
		set
		{
			if (this.isFrozen == value)
			{
				return;
			}
			this.isFrozen = value;
			this.HandleFrozenChanged(this.isFrozen);
		}
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void OnThump()
	{
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x0007960D File Offset: 0x0007780D
	protected virtual void HandleFrozenChanged(bool isFrozen)
	{
		if (!isFrozen)
		{
			this.Thump();
		}
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x00079618 File Offset: 0x00077818
	protected override void HandleRadiusChanged()
	{
		base.HandleRadiusChanged();
		if (this.alertAnimator != null)
		{
			this.alertAnimator.DefaultScale = base.Radius;
		}
	}

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x06001469 RID: 5225 RVA: 0x00079639 File Offset: 0x00077839
	// (set) Token: 0x0600146A RID: 5226 RVA: 0x00079655 File Offset: 0x00077855
	private float Position
	{
		get
		{
			if (!this.toolbar.IsHorizontal)
			{
				return base.x;
			}
			return base.y;
		}
		set
		{
			if (this.toolbar.IsHorizontal)
			{
				base.y = value;
				return;
			}
			base.x = value;
		}
	}

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x0600146B RID: 5227 RVA: 0x00079674 File Offset: 0x00077874
	private float ButtonUpY
	{
		get
		{
			float num = this.toolbar.UpY;
			if (this.onSecondRow)
			{
				num -= this.AtomWidth;
			}
			return num;
		}
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void HandleAlertChanged(bool alerting)
	{
	}

	// Token: 0x04000C00 RID: 3072
	protected AssetToolbar toolbar;

	// Token: 0x04000C01 RID: 3073
	private bool isForcedUp;

	// Token: 0x04000C02 RID: 3074
	private bool isAlerting;

	// Token: 0x04000C03 RID: 3075
	private bool isFrozen;

	// Token: 0x04000C04 RID: 3076
	private float height;

	// Token: 0x04000C05 RID: 3077
	private float heightOffset;

	// Token: 0x04000C06 RID: 3078
	private GoTween tween;

	// Token: 0x04000C07 RID: 3079
	private bool onSecondRow;

	// Token: 0x04000C09 RID: 3081
	private PulseAnimator alertAnimator;

	// Token: 0x04000C0A RID: 3082
	private static float UpTweenDuration = 0.75f;

	// Token: 0x04000C0B RID: 3083
	private static float DownTweenDuration = 0.5f;

	// Token: 0x04000C0C RID: 3084
	public float AtomWidth;
}
