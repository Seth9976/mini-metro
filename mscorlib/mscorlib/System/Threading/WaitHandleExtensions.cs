using System;
using Microsoft.Win32.SafeHandles;

namespace System.Threading
{
	// Token: 0x02000266 RID: 614
	public static class WaitHandleExtensions
	{
		// Token: 0x06001692 RID: 5778 RVA: 0x00058233 File Offset: 0x00056433
		public static SafeWaitHandle GetSafeWaitHandle(this WaitHandle waitHandle)
		{
			if (waitHandle == null)
			{
				throw new ArgumentNullException("waitHandle");
			}
			return waitHandle.SafeWaitHandle;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00058249 File Offset: 0x00056449
		public static void SetSafeWaitHandle(this WaitHandle waitHandle, SafeWaitHandle value)
		{
			if (waitHandle == null)
			{
				throw new ArgumentNullException("waitHandle");
			}
			waitHandle.SafeWaitHandle = value;
		}
	}
}
