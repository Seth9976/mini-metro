using System;

namespace Unity
{
	// Token: 0x0200004E RID: 78
	internal sealed class ThrowStub : ObjectDisposedException
	{
		// Token: 0x0600021E RID: 542 RVA: 0x00008718 File Offset: 0x00006918
		public static void ThrowNotSupportedException()
		{
			throw new PlatformNotSupportedException();
		}
	}
}
