using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x020004BE RID: 1214
	internal sealed class Semaphore : WaitHandle
	{
		// Token: 0x06001F47 RID: 8007 RVA: 0x0007C978 File Offset: 0x0007AB78
		internal Semaphore(int initialCount, int maxCount)
		{
			lock (this)
			{
				int num;
				this.Handle = Semaphore.CreateSemaphore_internal(initialCount, maxCount, null, out num);
			}
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x0007C9C4 File Offset: 0x0007ABC4
		internal bool ReleaseSemaphore()
		{
			int num;
			return Semaphore.ReleaseSemaphore_internal(this.Handle, 1, out num);
		}
	}
}
