using System;

namespace Unity
{
	// Token: 0x02000810 RID: 2064
	internal sealed class ThrowStub : ObjectDisposedException
	{
		// Token: 0x06004107 RID: 16647 RVA: 0x00014F8B File Offset: 0x0001318B
		public static void ThrowNotSupportedException()
		{
			throw new PlatformNotSupportedException();
		}
	}
}
