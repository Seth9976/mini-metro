using System;

namespace System.Globalization
{
	// Token: 0x02000692 RID: 1682
	internal struct HebrewNumberParsingContext
	{
		// Token: 0x0600358A RID: 13706 RVA: 0x000CAFFF File Offset: 0x000C91FF
		public HebrewNumberParsingContext(int result)
		{
			this.state = HebrewNumber.HS.Start;
			this.result = result;
		}

		// Token: 0x04001D04 RID: 7428
		internal HebrewNumber.HS state;

		// Token: 0x04001D05 RID: 7429
		internal int result;
	}
}
