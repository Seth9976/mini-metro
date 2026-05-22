using System;

namespace System.Net
{
	// Token: 0x02000516 RID: 1302
	internal class HttpRequestCreator : IWebRequestCreate
	{
		// Token: 0x0600226D RID: 8813 RVA: 0x000027B1 File Offset: 0x000009B1
		internal HttpRequestCreator()
		{
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x000897E2 File Offset: 0x000879E2
		public WebRequest Create(Uri uri)
		{
			return new HttpWebRequest(uri);
		}
	}
}
