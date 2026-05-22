using System;

namespace System.Net
{
	// Token: 0x02000541 RID: 1345
	internal enum ReadState
	{
		// Token: 0x040016E3 RID: 5859
		None,
		// Token: 0x040016E4 RID: 5860
		Status,
		// Token: 0x040016E5 RID: 5861
		Headers,
		// Token: 0x040016E6 RID: 5862
		Content,
		// Token: 0x040016E7 RID: 5863
		Aborted
	}
}
