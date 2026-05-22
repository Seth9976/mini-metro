using System;

namespace System.Threading
{
	// Token: 0x02000257 RID: 599
	internal static class ThreadPoolGlobals
	{
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x00056365 File Offset: 0x00054565
		public static bool tpHosted
		{
			get
			{
				return ThreadPool.IsThreadPoolHosted();
			}
		}

		// Token: 0x04000B00 RID: 2816
		public const uint tpQuantum = 30U;

		// Token: 0x04000B01 RID: 2817
		public static int processorCount = Environment.ProcessorCount;

		// Token: 0x04000B02 RID: 2818
		public static volatile bool vmTpInitialized;

		// Token: 0x04000B03 RID: 2819
		public static bool enableWorkerTracking;

		// Token: 0x04000B04 RID: 2820
		public static readonly ThreadPoolWorkQueue workQueue = new ThreadPoolWorkQueue();
	}
}
