using System;

namespace System.Net
{
	// Token: 0x02000416 RID: 1046
	internal class FtpWebRequestCreator : IWebRequestCreate
	{
		// Token: 0x06001B60 RID: 7008 RVA: 0x000027B1 File Offset: 0x000009B1
		internal FtpWebRequestCreator()
		{
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0006F4D5 File Offset: 0x0006D6D5
		public WebRequest Create(Uri uri)
		{
			return new FtpWebRequest(uri);
		}
	}
}
