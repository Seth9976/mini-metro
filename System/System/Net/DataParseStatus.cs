using System;

namespace System.Net
{
	// Token: 0x020004A5 RID: 1189
	internal enum DataParseStatus
	{
		// Token: 0x04001376 RID: 4982
		NeedMoreData,
		// Token: 0x04001377 RID: 4983
		ContinueParsing,
		// Token: 0x04001378 RID: 4984
		Done,
		// Token: 0x04001379 RID: 4985
		Invalid,
		// Token: 0x0400137A RID: 4986
		DataTooBig
	}
}
