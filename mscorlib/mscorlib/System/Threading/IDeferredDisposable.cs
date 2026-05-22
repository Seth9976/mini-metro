using System;

namespace System.Threading
{
	// Token: 0x0200021A RID: 538
	internal interface IDeferredDisposable
	{
		// Token: 0x060013CF RID: 5071
		void OnFinalRelease(bool disposed);
	}
}
