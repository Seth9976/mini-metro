using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x02000086 RID: 134
	internal static class SafeHandleCache<T> where T : SafeHandle
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00011013 File Offset: 0x0000F213
		internal static bool IsCachedInvalidHandle(SafeHandle handle)
		{
			return handle == Volatile.Read<T>(ref SafeHandleCache<T>.s_invalidHandle);
		}

		// Token: 0x0400025B RID: 603
		private static T s_invalidHandle;
	}
}
