using System;

// Token: 0x0200001D RID: 29
public class FNodeEnablerForOrientationChange : FNodeEnabler
{
	// Token: 0x060000C4 RID: 196 RVA: 0x00005A40 File Offset: 0x00003C40
	public FNodeEnablerForOrientationChange(FScreen.ScreenOrientationChangeDelegate handleOrientationChangeCallback)
	{
		this.handleOrientationChangeCallback = handleOrientationChangeCallback;
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00005A4F File Offset: 0x00003C4F
	public override void Connect()
	{
		Futile.screen.SignalOrientationChange += this.handleOrientationChangeCallback;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00005A61 File Offset: 0x00003C61
	public override void Disconnect()
	{
		Futile.screen.SignalOrientationChange -= this.handleOrientationChangeCallback;
	}

	// Token: 0x04000091 RID: 145
	public FScreen.ScreenOrientationChangeDelegate handleOrientationChangeCallback;
}
