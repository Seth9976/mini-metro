using System;

namespace UnityEngine
{
	// Token: 0x0200000D RID: 13
	public enum FocusType
	{
		// Token: 0x04000056 RID: 86
		[Obsolete("FocusType.Native now behaves the same as FocusType.Passive in all OS cases. (UnityUpgradable) -> Passive", false)]
		Native,
		// Token: 0x04000057 RID: 87
		Keyboard,
		// Token: 0x04000058 RID: 88
		Passive
	}
}
