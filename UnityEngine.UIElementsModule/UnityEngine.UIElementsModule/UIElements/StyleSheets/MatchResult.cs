using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000414 RID: 1044
	internal struct MatchResult
	{
		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x000832D4 File Offset: 0x000814D4
		public bool success
		{
			get
			{
				return this.errorCode == MatchResultErrorCode.None;
			}
		}

		// Token: 0x04000FC1 RID: 4033
		public MatchResultErrorCode errorCode;

		// Token: 0x04000FC2 RID: 4034
		public string errorValue;
	}
}
