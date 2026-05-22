using System;

// Token: 0x0200001C RID: 28
public class FNodeEnablerForResize : FNodeEnabler
{
	// Token: 0x060000C1 RID: 193 RVA: 0x00005A0D File Offset: 0x00003C0D
	public FNodeEnablerForResize(FScreen.ScreenResizeDelegate handleResizeCallback)
	{
		this.handleResizeCallback = handleResizeCallback;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00005A1C File Offset: 0x00003C1C
	public override void Connect()
	{
		Futile.screen.SignalResize += this.handleResizeCallback;
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00005A2E File Offset: 0x00003C2E
	public override void Disconnect()
	{
		Futile.screen.SignalResize -= this.handleResizeCallback;
	}

	// Token: 0x04000090 RID: 144
	public FScreen.ScreenResizeDelegate handleResizeCallback;
}
