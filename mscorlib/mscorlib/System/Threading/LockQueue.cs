using System;

namespace System.Threading
{
	// Token: 0x0200026C RID: 620
	internal class LockQueue
	{
		// Token: 0x060016CC RID: 5836 RVA: 0x000584B5 File Offset: 0x000566B5
		public LockQueue(ReaderWriterLock rwlock)
		{
			this.rwlock = rwlock;
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000584C4 File Offset: 0x000566C4
		public bool Wait(int timeout)
		{
			bool flag = false;
			bool flag3;
			try
			{
				lock (this)
				{
					this.lockCount++;
					Monitor.Exit(this.rwlock);
					flag = true;
					flag3 = Monitor.Wait(this, timeout);
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Enter(this.rwlock);
					this.lockCount--;
				}
			}
			return flag3;
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x00058548 File Offset: 0x00056748
		public bool IsEmpty
		{
			get
			{
				bool flag2;
				lock (this)
				{
					flag2 = this.lockCount == 0;
				}
				return flag2;
			}
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x00058588 File Offset: 0x00056788
		public void Pulse()
		{
			lock (this)
			{
				Monitor.Pulse(this);
			}
		}

		// Token: 0x04000B47 RID: 2887
		private ReaderWriterLock rwlock;

		// Token: 0x04000B48 RID: 2888
		private int lockCount;
	}
}
