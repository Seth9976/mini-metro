using System;
using System.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	// Token: 0x020002A8 RID: 680
	internal class StackGuard
	{
		// Token: 0x0600187D RID: 6269 RVA: 0x0005D48E File Offset: 0x0005B68E
		internal bool TryBeginInliningScope()
		{
			if (this.m_inliningDepth < 20 || RuntimeHelpers.TryEnsureSufficientExecutionStack())
			{
				this.m_inliningDepth++;
				return true;
			}
			return false;
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0005D4B2 File Offset: 0x0005B6B2
		internal void EndInliningScope()
		{
			this.m_inliningDepth--;
			if (this.m_inliningDepth < 0)
			{
				this.m_inliningDepth = 0;
			}
		}

		// Token: 0x04000C32 RID: 3122
		private int m_inliningDepth;

		// Token: 0x04000C33 RID: 3123
		private const int MAX_UNCHECKED_INLINING_DEPTH = 20;
	}
}
