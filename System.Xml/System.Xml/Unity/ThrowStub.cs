using System;

namespace Unity
{
	// Token: 0x020002FC RID: 764
	internal sealed class ThrowStub : ObjectDisposedException
	{
		// Token: 0x06002235 RID: 8757 RVA: 0x000BC1D4 File Offset: 0x000BA3D4
		public static void ThrowNotSupportedException()
		{
			throw new PlatformNotSupportedException();
		}
	}
}
