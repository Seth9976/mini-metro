using System;

// Token: 0x02000018 RID: 24
public class FNodeEnablerForLateUpdate : FNodeEnabler
{
	// Token: 0x060000B5 RID: 181 RVA: 0x00005911 File Offset: 0x00003B11
	public FNodeEnablerForLateUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.handleUpdateCallback = handleUpdateCallback;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00005920 File Offset: 0x00003B20
	public override void Connect()
	{
		Futile.instance.SignalLateUpdate += this.handleUpdateCallback;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00005932 File Offset: 0x00003B32
	public override void Disconnect()
	{
		Futile.instance.SignalLateUpdate -= this.handleUpdateCallback;
	}

	// Token: 0x0400008C RID: 140
	public Futile.FutileUpdateDelegate handleUpdateCallback;
}
