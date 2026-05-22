using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000567 RID: 1383
	internal static class AddrofIntrinsics
	{
		// Token: 0x06002B09 RID: 11017 RVA: 0x000A9ECE File Offset: 0x000A80CE
		internal static IntPtr AddrOf<T>(T ftn)
		{
			return Marshal.GetFunctionPointerForDelegate<T>(ftn);
		}
	}
}
