using System;
using System.Runtime.CompilerServices;

namespace System.Runtime
{
	// Token: 0x02000415 RID: 1045
	public static class RuntimeImports
	{
		// Token: 0x0600233C RID: 9020 RVA: 0x0008EE04 File Offset: 0x0008D004
		internal unsafe static void RhZeroMemory(ref byte b, ulong byteLength)
		{
			fixed (byte* ptr = &b)
			{
				RuntimeImports.ZeroMemory((void*)ptr, (uint)byteLength);
			}
		}

		// Token: 0x0600233D RID: 9021
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void ZeroMemory(void* p, uint byteLength);

		// Token: 0x0600233E RID: 9022
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern void Memmove(byte* dest, byte* src, uint len);

		// Token: 0x0600233F RID: 9023
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern void Memmove_wbarrier(byte* dest, byte* src, uint len, IntPtr type_handle);

		// Token: 0x06002340 RID: 9024
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern void _ecvt_s(byte* buffer, int sizeInBytes, double value, int count, int* dec, int* sign);
	}
}
