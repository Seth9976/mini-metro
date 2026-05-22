using System;

// Token: 0x02000016 RID: 22
public class FNodeEnablerForEarlyUpdate : FNodeEnabler
{
	// Token: 0x060000AF RID: 175 RVA: 0x000058AB File Offset: 0x00003AAB
	public FNodeEnablerForEarlyUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.handleUpdateCallback = handleUpdateCallback;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000058BA File Offset: 0x00003ABA
	public override void Connect()
	{
		Futile.instance.SignalEarlyUpdate += this.handleUpdateCallback;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000058CC File Offset: 0x00003ACC
	public override void Disconnect()
	{
		Futile.instance.SignalEarlyUpdate -= this.handleUpdateCallback;
	}

	// Token: 0x0400008A RID: 138
	public Futile.FutileUpdateDelegate handleUpdateCallback;
}
