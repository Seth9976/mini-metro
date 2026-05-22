using System;

namespace System.Net
{
	// Token: 0x020004A8 RID: 1192
	internal enum WebParseErrorCode
	{
		// Token: 0x04001386 RID: 4998
		Generic,
		// Token: 0x04001387 RID: 4999
		InvalidHeaderName,
		// Token: 0x04001388 RID: 5000
		InvalidContentLength,
		// Token: 0x04001389 RID: 5001
		IncompleteHeaderLine,
		// Token: 0x0400138A RID: 5002
		CrLfError,
		// Token: 0x0400138B RID: 5003
		InvalidChunkFormat,
		// Token: 0x0400138C RID: 5004
		UnexpectedServerResponse
	}
}
