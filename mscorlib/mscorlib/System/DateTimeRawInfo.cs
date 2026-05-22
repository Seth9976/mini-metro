using System;

namespace System
{
	// Token: 0x020000EA RID: 234
	internal struct DateTimeRawInfo
	{
		// Token: 0x060007FC RID: 2044 RVA: 0x00025146 File Offset: 0x00023346
		internal unsafe void Init(int* numberBuffer)
		{
			this.month = -1;
			this.year = -1;
			this.dayOfWeek = -1;
			this.era = -1;
			this.timeMark = DateTimeParse.TM.NotSet;
			this.fraction = -1.0;
			this.num = numberBuffer;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00025184 File Offset: 0x00023384
		internal unsafe void AddNumber(int value)
		{
			ref int ptr = ref *this.num;
			int num = this.numCount;
			this.numCount = num + 1;
			*((ref ptr) + (IntPtr)num * 4) = value;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x000251AE File Offset: 0x000233AE
		internal unsafe int GetNumber(int index)
		{
			return this.num[index];
		}

		// Token: 0x04000393 RID: 915
		private unsafe int* num;

		// Token: 0x04000394 RID: 916
		internal int numCount;

		// Token: 0x04000395 RID: 917
		internal int month;

		// Token: 0x04000396 RID: 918
		internal int year;

		// Token: 0x04000397 RID: 919
		internal int dayOfWeek;

		// Token: 0x04000398 RID: 920
		internal int era;

		// Token: 0x04000399 RID: 921
		internal DateTimeParse.TM timeMark;

		// Token: 0x0400039A RID: 922
		internal double fraction;

		// Token: 0x0400039B RID: 923
		internal bool hasSameDateAndTimeSeparators;
	}
}
