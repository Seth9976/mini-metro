using System;

namespace System.IO
{
	// Token: 0x020003B3 RID: 947
	internal interface IFileWatcher
	{
		// Token: 0x0600184F RID: 6223
		void StartDispatching(object fsw);

		// Token: 0x06001850 RID: 6224
		void StopDispatching(object fsw);

		// Token: 0x06001851 RID: 6225
		void Dispose(object fsw);
	}
}
