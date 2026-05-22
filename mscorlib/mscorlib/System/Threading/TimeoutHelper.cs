using System;

namespace System.Threading
{
	// Token: 0x02000220 RID: 544
	internal static class TimeoutHelper
	{
		// Token: 0x060013FF RID: 5119 RVA: 0x00051078 File Offset: 0x0004F278
		public static uint GetTime()
		{
			return (uint)Environment.TickCount;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00051080 File Offset: 0x0004F280
		public static int UpdateTimeOut(uint startTime, int originalWaitMillisecondsTimeout)
		{
			uint num = TimeoutHelper.GetTime() - startTime;
			if (num > 2147483647U)
			{
				return 0;
			}
			int num2 = originalWaitMillisecondsTimeout - (int)num;
			if (num2 <= 0)
			{
				return 0;
			}
			return num2;
		}
	}
}
