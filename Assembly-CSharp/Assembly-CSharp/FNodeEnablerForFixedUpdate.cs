using System;

// Token: 0x02000019 RID: 25
public class FNodeEnablerForFixedUpdate : FNodeEnabler
{
	// Token: 0x060000B8 RID: 184 RVA: 0x00005944 File Offset: 0x00003B44
	public FNodeEnablerForFixedUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.handleUpdateCallback = handleUpdateCallback;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00005953 File Offset: 0x00003B53
	public override void Connect()
	{
		Futile.instance.SignalFixedUpdate += this.handleUpdateCallback;
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00005965 File Offset: 0x00003B65
	public override void Disconnect()
	{
		Futile.instance.SignalFixedUpdate -= this.handleUpdateCallback;
	}

	// Token: 0x0400008D RID: 141
	public Futile.FutileUpdateDelegate handleUpdateCallback;
}
