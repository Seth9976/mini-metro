using System;

namespace UnityEngine
{
	// Token: 0x020000B5 RID: 181
	public enum ScreenOrientation
	{
		// Token: 0x04000214 RID: 532
		Portrait = 1,
		// Token: 0x04000215 RID: 533
		PortraitUpsideDown,
		// Token: 0x04000216 RID: 534
		LandscapeLeft,
		// Token: 0x04000217 RID: 535
		LandscapeRight,
		// Token: 0x04000218 RID: 536
		AutoRotation,
		// Token: 0x04000219 RID: 537
		[Obsolete("Enum member Unknown has been deprecated.", false)]
		Unknown = 0,
		// Token: 0x0400021A RID: 538
		[Obsolete("Use LandscapeLeft instead (UnityUpgradable) -> LandscapeLeft", true)]
		Landscape = 3
	}
}
