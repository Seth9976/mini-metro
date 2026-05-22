using System;

namespace System.Threading
{
	// Token: 0x020001FE RID: 510
	internal interface IAsyncLocalValueMap
	{
		// Token: 0x0600135B RID: 4955
		bool TryGetValue(IAsyncLocal key, out object value);

		// Token: 0x0600135C RID: 4956
		IAsyncLocalValueMap Set(IAsyncLocal key, object value);
	}
}
