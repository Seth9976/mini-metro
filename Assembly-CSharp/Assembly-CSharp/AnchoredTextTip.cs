using System;

// Token: 0x020001F1 RID: 497
public abstract class AnchoredTextTip : Tip
{
	// Token: 0x17000640 RID: 1600
	// (get) Token: 0x060016C3 RID: 5827 RVA: 0x00089D6A File Offset: 0x00087F6A
	// (set) Token: 0x060016C4 RID: 5828 RVA: 0x00089D72 File Offset: 0x00087F72
	private protected City City { protected get; private set; }

	// Token: 0x060016C5 RID: 5829 RVA: 0x00089D7B File Offset: 0x00087F7B
	public AnchoredTextTip(TipSystem tipSystem)
	{
		this.City = tipSystem.Game.City;
		this.timer = 6f;
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x00089DA0 File Offset: 0x00087FA0
	public void Show()
	{
		TextMessage textMessage = new TextMessage(this.Message, this.City.Theme, 0);
		this.AddChild(textMessage);
		textMessage.Show();
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x00089DD2 File Offset: 0x00087FD2
	public override bool Update(TimeInterval time)
	{
		this.timer -= (time.IsPaused ? 0f : time.UnsyncedDelta);
		return this.timer >= 0f;
	}

	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x060016C8 RID: 5832
	protected abstract LocalizedString Message { get; }

	// Token: 0x04000D8F RID: 3471
	protected float timer;

	// Token: 0x04000D90 RID: 3472
	private const float DURATION = 6f;
}
