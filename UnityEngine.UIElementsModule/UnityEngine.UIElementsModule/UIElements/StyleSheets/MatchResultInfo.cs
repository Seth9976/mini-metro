using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000409 RID: 1033
	internal struct MatchResultInfo
	{
		// Token: 0x06001BA1 RID: 7073 RVA: 0x00081C72 File Offset: 0x0007FE72
		public MatchResultInfo(bool success, PseudoStates triggerPseudoMask, PseudoStates dependencyPseudoMask)
		{
			this.success = success;
			this.triggerPseudoMask = triggerPseudoMask;
			this.dependencyPseudoMask = dependencyPseudoMask;
		}

		// Token: 0x04000FA6 RID: 4006
		public readonly bool success;

		// Token: 0x04000FA7 RID: 4007
		public readonly PseudoStates triggerPseudoMask;

		// Token: 0x04000FA8 RID: 4008
		public readonly PseudoStates dependencyPseudoMask;
	}
}
