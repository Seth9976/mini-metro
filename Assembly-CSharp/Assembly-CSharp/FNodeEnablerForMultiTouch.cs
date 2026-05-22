using System;

// Token: 0x0200001B RID: 27
public class FNodeEnablerForMultiTouch : FNodeEnabler
{
	// Token: 0x060000BE RID: 190 RVA: 0x000059C2 File Offset: 0x00003BC2
	public FNodeEnablerForMultiTouch(FNode node)
	{
		this.multiTouchable = node as FMultiTouchableInterface;
		if (this.multiTouchable == null)
		{
			throw new FutileException("Trying to enable multi touch on a node that doesn't implement FMultiTouchableInterface");
		}
	}

	// Token: 0x060000BF RID: 191 RVA: 0x000059E9 File Offset: 0x00003BE9
	public override void Connect()
	{
		Futile.touchManager.AddMultiTouchTarget(this.multiTouchable);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x000059FB File Offset: 0x00003BFB
	public override void Disconnect()
	{
		Futile.touchManager.RemoveMultiTouchTarget(this.multiTouchable);
	}

	// Token: 0x0400008F RID: 143
	public FMultiTouchableInterface multiTouchable;
}
