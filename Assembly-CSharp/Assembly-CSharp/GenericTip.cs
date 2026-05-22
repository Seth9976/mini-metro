using System;

// Token: 0x02000209 RID: 521
public class GenericTip : TextTip
{
	// Token: 0x06001723 RID: 5923 RVA: 0x0008BC20 File Offset: 0x00089E20
	public GenericTip(TipSystem tipSystem, LocalizedString message)
		: base(tipSystem, false, -1f)
	{
		this.message = message;
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x0008BC36 File Offset: 0x00089E36
	public override bool Update(TimeInterval time)
	{
		this.timer -= time.Delta;
		return this.timer >= 0f;
	}

	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x06001725 RID: 5925 RVA: 0x0008BC5B File Offset: 0x00089E5B
	protected override LocalizedString Message
	{
		get
		{
			return this.message;
		}
	}

	// Token: 0x04000DBE RID: 3518
	private LocalizedString message;
}
