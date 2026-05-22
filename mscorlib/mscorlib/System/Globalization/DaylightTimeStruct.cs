using System;

namespace System.Globalization
{
	// Token: 0x02000691 RID: 1681
	internal readonly struct DaylightTimeStruct
	{
		// Token: 0x06003589 RID: 13705 RVA: 0x000CAFE8 File Offset: 0x000C91E8
		public DaylightTimeStruct(DateTime start, DateTime end, TimeSpan delta)
		{
			this.Start = start;
			this.End = end;
			this.Delta = delta;
		}

		// Token: 0x04001D01 RID: 7425
		public readonly DateTime Start;

		// Token: 0x04001D02 RID: 7426
		public readonly DateTime End;

		// Token: 0x04001D03 RID: 7427
		public readonly TimeSpan Delta;
	}
}
