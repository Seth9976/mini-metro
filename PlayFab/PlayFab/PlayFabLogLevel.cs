using System;

namespace PlayFab
{
	// Token: 0x0200002C RID: 44
	[Flags]
	public enum PlayFabLogLevel
	{
		// Token: 0x04000329 RID: 809
		None = 0,
		// Token: 0x0400032A RID: 810
		Debug = 1,
		// Token: 0x0400032B RID: 811
		Info = 2,
		// Token: 0x0400032C RID: 812
		Warning = 4,
		// Token: 0x0400032D RID: 813
		Error = 8,
		// Token: 0x0400032E RID: 814
		All = 15
	}
}
