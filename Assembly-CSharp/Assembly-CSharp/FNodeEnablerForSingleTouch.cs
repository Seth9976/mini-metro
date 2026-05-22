using System;

// Token: 0x0200001A RID: 26
public class FNodeEnablerForSingleTouch : FNodeEnabler
{
	// Token: 0x060000BB RID: 187 RVA: 0x00005977 File Offset: 0x00003B77
	public FNodeEnablerForSingleTouch(FNode node)
	{
		this.singleTouchable = node as FSingleTouchableInterface;
		if (this.singleTouchable == null)
		{
			throw new FutileException("Trying to enable single touch on a node that doesn't implement FSingleTouchableInterface");
		}
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0000599E File Offset: 0x00003B9E
	public override void Connect()
	{
		Futile.touchManager.AddSingleTouchTarget(this.singleTouchable);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x000059B0 File Offset: 0x00003BB0
	public override void Disconnect()
	{
		Futile.touchManager.RemoveSingleTouchTarget(this.singleTouchable);
	}

	// Token: 0x0400008E RID: 142
	public FSingleTouchableInterface singleTouchable;
}
