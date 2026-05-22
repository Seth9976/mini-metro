using System;
using System.Globalization;

namespace System
{
	// Token: 0x020000EE RID: 238
	internal struct ParsingInfo
	{
		// Token: 0x06000807 RID: 2055 RVA: 0x00025297 File Offset: 0x00023497
		internal void Init()
		{
			this.dayOfWeek = -1;
			this.timeMark = DateTimeParse.TM.NotSet;
		}

		// Token: 0x040003C7 RID: 967
		internal Calendar calendar;

		// Token: 0x040003C8 RID: 968
		internal int dayOfWeek;

		// Token: 0x040003C9 RID: 969
		internal DateTimeParse.TM timeMark;

		// Token: 0x040003CA RID: 970
		internal bool fUseHour12;

		// Token: 0x040003CB RID: 971
		internal bool fUseTwoDigitYear;

		// Token: 0x040003CC RID: 972
		internal bool fAllowInnerWhite;

		// Token: 0x040003CD RID: 973
		internal bool fAllowTrailingWhite;

		// Token: 0x040003CE RID: 974
		internal bool fCustomNumberParser;

		// Token: 0x040003CF RID: 975
		internal DateTimeParse.MatchNumberDelegate parseNumberDelegate;
	}
}
