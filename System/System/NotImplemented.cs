using System;

namespace System
{
	// Token: 0x020000F7 RID: 247
	internal static class NotImplemented
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x00011B53 File Offset: 0x0000FD53
		internal static Exception ByDesignWithMessage(string message)
		{
			return new NotImplementedException(message);
		}
	}
}
