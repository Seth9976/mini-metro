using System;

namespace System.Net
{
	// Token: 0x0200045F RID: 1119
	internal static class IntPtrHelper
	{
		// Token: 0x06001D3D RID: 7485 RVA: 0x00075038 File Offset: 0x00073238
		internal static IntPtr Add(IntPtr a, int b)
		{
			return (IntPtr)((long)a + (long)b);
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00075048 File Offset: 0x00073248
		internal static long Subtract(IntPtr a, IntPtr b)
		{
			return (long)a - (long)b;
		}
	}
}
