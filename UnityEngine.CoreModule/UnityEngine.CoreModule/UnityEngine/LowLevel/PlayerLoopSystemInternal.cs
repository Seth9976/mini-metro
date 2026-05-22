using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.LowLevel
{
	// Token: 0x020001AB RID: 427
	[RequiredByNativeCode]
	[NativeType(Header = "Runtime/Misc/PlayerLoop.h")]
	[MovedFrom("UnityEngine.Experimental.LowLevel")]
	internal struct PlayerLoopSystemInternal
	{
		// Token: 0x040005E8 RID: 1512
		public Type type;

		// Token: 0x040005E9 RID: 1513
		public PlayerLoopSystem.UpdateFunction updateDelegate;

		// Token: 0x040005EA RID: 1514
		public IntPtr updateFunction;

		// Token: 0x040005EB RID: 1515
		public IntPtr loopConditionFunction;

		// Token: 0x040005EC RID: 1516
		public int numSubSystems;
	}
}
