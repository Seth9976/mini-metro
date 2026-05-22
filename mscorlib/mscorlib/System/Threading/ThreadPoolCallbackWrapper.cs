using System;
using Internal.Runtime.Augments;

namespace System.Threading
{
	// Token: 0x0200022E RID: 558
	internal struct ThreadPoolCallbackWrapper
	{
		// Token: 0x06001448 RID: 5192 RVA: 0x00051E74 File Offset: 0x00050074
		public static ThreadPoolCallbackWrapper Enter()
		{
			return new ThreadPoolCallbackWrapper
			{
				_currentThread = RuntimeThread.InitializeThreadPoolThread()
			};
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00051E96 File Offset: 0x00050096
		public void Exit(bool resetThread = true)
		{
			if (resetThread)
			{
				this._currentThread.ResetThreadPoolThread();
			}
		}

		// Token: 0x04000A76 RID: 2678
		private RuntimeThread _currentThread;
	}
}
