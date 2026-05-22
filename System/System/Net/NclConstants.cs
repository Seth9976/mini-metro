using System;

namespace System.Net
{
	// Token: 0x02000462 RID: 1122
	internal static class NclConstants
	{
		// Token: 0x04001199 RID: 4505
		internal static readonly object Sentinel = new object();

		// Token: 0x0400119A RID: 4506
		internal static readonly object[] EmptyObjectArray = new object[0];

		// Token: 0x0400119B RID: 4507
		internal static readonly Uri[] EmptyUriArray = new Uri[0];

		// Token: 0x0400119C RID: 4508
		internal static readonly byte[] CRLF = new byte[] { 13, 10 };

		// Token: 0x0400119D RID: 4509
		internal static readonly byte[] ChunkTerminator = new byte[] { 48, 13, 10, 13, 10 };
	}
}
