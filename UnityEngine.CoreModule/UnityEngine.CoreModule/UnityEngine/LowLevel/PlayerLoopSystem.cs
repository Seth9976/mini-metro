using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.LowLevel
{
	// Token: 0x020001AC RID: 428
	[MovedFrom("UnityEngine.Experimental.LowLevel")]
	public struct PlayerLoopSystem
	{
		// Token: 0x06000887 RID: 2183 RVA: 0x00013EE6 File Offset: 0x000120E6
		public override string ToString()
		{
			return this.type.Name;
		}

		// Token: 0x040005ED RID: 1517
		public Type type;

		// Token: 0x040005EE RID: 1518
		public PlayerLoopSystem[] subSystemList;

		// Token: 0x040005EF RID: 1519
		public PlayerLoopSystem.UpdateFunction updateDelegate;

		// Token: 0x040005F0 RID: 1520
		public IntPtr updateFunction;

		// Token: 0x040005F1 RID: 1521
		public IntPtr loopConditionFunction;

		// Token: 0x020001AD RID: 429
		// (Invoke) Token: 0x06000889 RID: 2185
		public delegate void UpdateFunction();
	}
}
