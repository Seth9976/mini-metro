using System;

// Token: 0x0200021A RID: 538
public abstract class TextTip : Tip
{
	// Token: 0x1700067B RID: 1659
	// (get) Token: 0x06001769 RID: 5993 RVA: 0x0008CC9B File Offset: 0x0008AE9B
	// (set) Token: 0x0600176A RID: 5994 RVA: 0x0008CCA3 File Offset: 0x0008AEA3
	private protected City City { protected get; private set; }

	// Token: 0x1700067C RID: 1660
	// (get) Token: 0x0600176B RID: 5995 RVA: 0x0008CCAC File Offset: 0x0008AEAC
	public bool PauseIndependent
	{
		get
		{
			return this.pauseIndependent;
		}
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x0008CCB4 File Offset: 0x0008AEB4
	public TextTip(TipSystem tipSystem, bool pauseIndependent = false, float delay = -1f)
	{
		this.City = tipSystem.Game.City;
		this.timer = 6f;
		this.pauseIndependent = pauseIndependent;
		this.delay = delay;
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x0008CCE8 File Offset: 0x0008AEE8
	public virtual bool Show()
	{
		if (!this.doDelay && this.delay > 0f)
		{
			this.doDelay = true;
			return false;
		}
		TextMessage textMessage = new TextMessage(this.Message, this.City.Theme, 0);
		this.AddChild(textMessage);
		return true;
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x0008CD38 File Offset: 0x0008AF38
	public override bool Update(TimeInterval time)
	{
		float num = ((time.IsPaused && !this.pauseIndependent) ? 0f : time.UnsyncedDelta);
		if (this.doDelay)
		{
			this.delay -= num;
			if (this.delay <= 0f)
			{
				if (this.ShouldShow())
				{
					this.Show();
				}
				this.doDelay = false;
			}
		}
		else
		{
			this.timer -= num;
		}
		return this.timer >= 0f;
	}

	// Token: 0x1700067D RID: 1661
	// (get) Token: 0x0600176F RID: 5999
	protected abstract LocalizedString Message { get; }

	// Token: 0x06001770 RID: 6000 RVA: 0x0000F230 File Offset: 0x0000D430
	protected virtual bool ShouldShow()
	{
		return true;
	}

	// Token: 0x04000DD4 RID: 3540
	protected float timer;

	// Token: 0x04000DD5 RID: 3541
	private const float DURATION = 6f;

	// Token: 0x04000DD6 RID: 3542
	private float delay;

	// Token: 0x04000DD7 RID: 3543
	private bool doDelay;

	// Token: 0x04000DD8 RID: 3544
	private bool pauseIndependent;
}
