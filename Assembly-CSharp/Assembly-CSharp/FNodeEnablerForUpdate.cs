using System;

// Token: 0x02000017 RID: 23
public class FNodeEnablerForUpdate : FNodeEnabler
{
	// Token: 0x060000B2 RID: 178 RVA: 0x000058DE File Offset: 0x00003ADE
	public FNodeEnablerForUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.handleUpdateCallback = handleUpdateCallback;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x000058ED File Offset: 0x00003AED
	public override void Connect()
	{
		Futile.instance.SignalUpdate += this.handleUpdateCallback;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000058FF File Offset: 0x00003AFF
	public override void Disconnect()
	{
		Futile.instance.SignalUpdate -= this.handleUpdateCallback;
	}

	// Token: 0x0400008B RID: 139
	public Futile.FutileUpdateDelegate handleUpdateCallback;
}
