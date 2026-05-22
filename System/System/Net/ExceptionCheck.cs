using System;

namespace System.Net
{
	// Token: 0x020003E6 RID: 998
	internal static class ExceptionCheck
	{
		// Token: 0x060019A3 RID: 6563 RVA: 0x00066F22 File Offset: 0x00065122
		internal static bool IsFatal(Exception exception)
		{
			return exception is OutOfMemoryException;
		}
	}
}
