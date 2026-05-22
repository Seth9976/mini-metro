using System;

namespace System.Net
{
	// Token: 0x020004DC RID: 1244
	internal class FileWebRequestCreator : IWebRequestCreate
	{
		// Token: 0x06002049 RID: 8265 RVA: 0x000027B1 File Offset: 0x000009B1
		internal FileWebRequestCreator()
		{
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x00081AD4 File Offset: 0x0007FCD4
		public WebRequest Create(Uri uri)
		{
			return new FileWebRequest(uri);
		}
	}
}
