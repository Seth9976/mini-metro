using System;

// Token: 0x02000050 RID: 80
public class RXColorHSL
{
	// Token: 0x060002B6 RID: 694 RVA: 0x0000E25C File Offset: 0x0000C45C
	public RXColorHSL(float h, float s, float l)
	{
		this.h = h;
		this.s = s;
		this.l = l;
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x0000E279 File Offset: 0x0000C479
	public RXColorHSL()
		: this(0f, 0f, 0f)
	{
	}

	// Token: 0x0400018C RID: 396
	public float h;

	// Token: 0x0400018D RID: 397
	public float s;

	// Token: 0x0400018E RID: 398
	public float l;
}
