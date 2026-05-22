using System;

namespace System.Threading
{
	// Token: 0x0200025C RID: 604
	internal sealed class ThreadPoolWorkQueueThreadLocals
	{
		// Token: 0x0600161C RID: 5660 RVA: 0x00056E7F File Offset: 0x0005507F
		public ThreadPoolWorkQueueThreadLocals(ThreadPoolWorkQueue tpq)
		{
			this.workQueue = tpq;
			this.workStealingQueue = new ThreadPoolWorkQueue.WorkStealingQueue();
			ThreadPoolWorkQueue.allThreadQueues.Add(this.workStealingQueue);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00056EC0 File Offset: 0x000550C0
		private void CleanUp()
		{
			if (this.workStealingQueue != null)
			{
				if (this.workQueue != null)
				{
					bool flag = false;
					while (!flag)
					{
						try
						{
						}
						finally
						{
							IThreadPoolWorkItem threadPoolWorkItem = null;
							if (this.workStealingQueue.LocalPop(out threadPoolWorkItem))
							{
								this.workQueue.Enqueue(threadPoolWorkItem, true);
							}
							else
							{
								flag = true;
							}
						}
					}
				}
				ThreadPoolWorkQueue.allThreadQueues.Remove(this.workStealingQueue);
			}
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00056F2C File Offset: 0x0005512C
		~ThreadPoolWorkQueueThreadLocals()
		{
			if (!Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload())
			{
				this.CleanUp();
			}
		}

		// Token: 0x04000B16 RID: 2838
		[ThreadStatic]
		public static ThreadPoolWorkQueueThreadLocals threadLocals;

		// Token: 0x04000B17 RID: 2839
		public readonly ThreadPoolWorkQueue workQueue;

		// Token: 0x04000B18 RID: 2840
		public readonly ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue;

		// Token: 0x04000B19 RID: 2841
		public readonly Random random = new Random(Thread.CurrentThread.ManagedThreadId);
	}
}
