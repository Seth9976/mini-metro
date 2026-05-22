using System;

// Token: 0x0200002A RID: 42
public class FTouchSlot
{
	// Token: 0x0600011B RID: 283 RVA: 0x00007FD7 File Offset: 0x000061D7
	public FTouchSlot(int index)
	{
		this.index = index;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00007FED File Offset: 0x000061ED
	public override string ToString()
	{
		return string.Format("[FTouchSlot index={0} touch={1} touchable={2}]", this.index, this.touch, this.touchable);
	}

	// Token: 0x040000E1 RID: 225
	public int index;

	// Token: 0x040000E2 RID: 226
	public FTouch touch;

	// Token: 0x040000E3 RID: 227
	public bool doesHaveTouch;

	// Token: 0x040000E4 RID: 228
	public FCapturedTouchableInterface touchable;

	// Token: 0x040000E5 RID: 229
	public bool isSingleTouchable = true;
}
