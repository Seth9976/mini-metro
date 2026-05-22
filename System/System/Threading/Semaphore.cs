using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Threading
{
	/// <summary>Limits the number of threads that can access a resource or pool of resources concurrently. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200011E RID: 286
	[ComVisible(false)]
	public sealed class Semaphore : WaitHandle
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0001CA0C File Offset: 0x0001AC0C
		internal unsafe static IntPtr CreateSemaphore_internal(int initialCount, int maximumCount, string name, out int errorCode)
		{
			char* ptr = name;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			return Semaphore.CreateSemaphore_icall(initialCount, maximumCount, ptr, (name != null) ? name.Length : 0, out errorCode);
		}

		// Token: 0x06000583 RID: 1411
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern IntPtr CreateSemaphore_icall(int initialCount, int maximumCount, char* name, int name_length, out int errorCode);

		// Token: 0x06000584 RID: 1412
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool ReleaseSemaphore_internal(IntPtr handle, int releaseCount, out int previousCount);
	}
}
