using System;

namespace Unity
{
	// Token: 0x02000620 RID: 1568
	internal sealed class ThrowStub : ObjectDisposedException
	{
		// Token: 0x06002934 RID: 10548 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		public static void ThrowNotSupportedException()
		{
			throw new PlatformNotSupportedException();
		}
	}
}
