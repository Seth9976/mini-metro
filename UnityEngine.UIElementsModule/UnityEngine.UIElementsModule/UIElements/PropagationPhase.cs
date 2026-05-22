using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200019C RID: 412
	public enum PropagationPhase
	{
		// Token: 0x040005D7 RID: 1495
		None,
		// Token: 0x040005D8 RID: 1496
		TrickleDown,
		// Token: 0x040005D9 RID: 1497
		AtTarget,
		// Token: 0x040005DA RID: 1498
		DefaultActionAtTarget = 5,
		// Token: 0x040005DB RID: 1499
		BubbleUp = 3,
		// Token: 0x040005DC RID: 1500
		DefaultAction
	}
}
