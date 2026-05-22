using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020005B3 RID: 1459
	internal static class JitHelpers
	{
		// Token: 0x06002BDB RID: 11227 RVA: 0x000AB57B File Offset: 0x000A977B
		internal static T UnsafeCast<T>(object o) where T : class
		{
			return Array.UnsafeMov<object, T>(o);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000AB583 File Offset: 0x000A9783
		internal static int UnsafeEnumCast<T>(T val) where T : struct
		{
			return Array.UnsafeMov<T, int>(val);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000AB58B File Offset: 0x000A978B
		internal static long UnsafeEnumCastLong<T>(T val) where T : struct
		{
			return Array.UnsafeMov<T, long>(val);
		}
	}
}
