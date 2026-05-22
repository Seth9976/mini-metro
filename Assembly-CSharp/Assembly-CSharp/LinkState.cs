using System;

// Token: 0x02000116 RID: 278
[Flags]
public enum LinkState
{
	// Token: 0x0400064C RID: 1612
	DANGLING = 1,
	// Token: 0x0400064D RID: 1613
	PENDING = 2,
	// Token: 0x0400064E RID: 1614
	ACTIVE = 4,
	// Token: 0x0400064F RID: 1615
	MOTHBALLED = 8,
	// Token: 0x04000650 RID: 1616
	CONCRETE = 6,
	// Token: 0x04000651 RID: 1617
	LIVE = 12
}
