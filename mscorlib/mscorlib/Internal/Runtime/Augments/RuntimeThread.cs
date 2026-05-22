using System;
using System.Threading;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000096 RID: 150
	internal sealed class RuntimeThread
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x000112B6 File Offset: 0x0000F4B6
		private RuntimeThread(Thread t)
		{
			this.thread = t;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void ResetThreadPoolThread()
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000112C5 File Offset: 0x0000F4C5
		public static RuntimeThread InitializeThreadPoolThread()
		{
			return new RuntimeThread(null);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000112CD File Offset: 0x0000F4CD
		public static RuntimeThread Create(ParameterizedThreadStart start, int maxStackSize)
		{
			return new RuntimeThread(new Thread(start, maxStackSize));
		}

		// Token: 0x17000051 RID: 81
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x000112DB File Offset: 0x0000F4DB
		public bool IsBackground
		{
			set
			{
				this.thread.IsBackground = value;
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000112E9 File Offset: 0x0000F4E9
		public void Start(object state)
		{
			this.thread.Start(state);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000112F7 File Offset: 0x0000F4F7
		public static void Sleep(int millisecondsTimeout)
		{
			Thread.Sleep(millisecondsTimeout);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000112FF File Offset: 0x0000F4FF
		public static bool Yield()
		{
			return Thread.Yield();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00011306 File Offset: 0x0000F506
		public static bool SpinWait(int iterations)
		{
			Thread.SpinWait(iterations);
			return true;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public static int GetCurrentProcessorId()
		{
			return 1;
		}

		// Token: 0x04000263 RID: 611
		internal static readonly int OptimalMaxSpinWaitsPerSpinIteration = 64;

		// Token: 0x04000264 RID: 612
		private readonly Thread thread;
	}
}
