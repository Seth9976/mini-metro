using System;

namespace System.Threading
{
	// Token: 0x0200025D RID: 605
	internal static class _ThreadPoolWaitCallback
	{
		// Token: 0x0600161F RID: 5663 RVA: 0x00056F6C File Offset: 0x0005516C
		internal static bool PerformWaitCallback()
		{
			return ThreadPoolWorkQueue.Dispatch();
		}
	}
}
