using System;

// Token: 0x020000C0 RID: 192
[Flags]
public enum LineChangeType
{
	// Token: 0x04000386 RID: 902
	None = 0,
	// Token: 0x04000387 RID: 903
	Created = 1,
	// Token: 0x04000388 RID: 904
	Extended = 2,
	// Token: 0x04000389 RID: 905
	LoopBroken = 4,
	// Token: 0x0400038A RID: 906
	Edited = 8,
	// Token: 0x0400038B RID: 907
	StationAdded = 16,
	// Token: 0x0400038C RID: 908
	StationRemoved = 32,
	// Token: 0x0400038D RID: 909
	Completed = 64,
	// Token: 0x0400038E RID: 910
	FailedEdit = 128,
	// Token: 0x0400038F RID: 911
	LinkReleased = 256,
	// Token: 0x04000390 RID: 912
	Mothballed = 512,
	// Token: 0x04000391 RID: 913
	Released = 1024
}
