using System;

namespace System.Threading
{
	// Token: 0x0200021F RID: 543
	internal static class PlatformHelper
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x00051024 File Offset: 0x0004F224
		internal static int ProcessorCount
		{
			get
			{
				int tickCount = Environment.TickCount;
				int num = PlatformHelper.s_processorCount;
				if (num == 0 || tickCount - PlatformHelper.s_lastProcessorCountRefreshTicks >= 30000)
				{
					num = (PlatformHelper.s_processorCount = Environment.ProcessorCount);
					PlatformHelper.s_lastProcessorCountRefreshTicks = tickCount;
				}
				return num;
			}
		}

		// Token: 0x04000A4A RID: 2634
		private const int PROCESSOR_COUNT_REFRESH_INTERVAL_MS = 30000;

		// Token: 0x04000A4B RID: 2635
		private static volatile int s_processorCount;

		// Token: 0x04000A4C RID: 2636
		private static volatile int s_lastProcessorCountRefreshTicks;

		// Token: 0x04000A4D RID: 2637
		internal static readonly bool IsSingleProcessor = PlatformHelper.ProcessorCount == 1;
	}
}
