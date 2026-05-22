using System;
using System.Runtime.CompilerServices;

namespace System.Numerics
{
	// Token: 0x02000681 RID: 1665
	[Intrinsic]
	public static class Vector
	{
		// Token: 0x060034B8 RID: 13496 RVA: 0x000C70D6 File Offset: 0x000C52D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector<T> Equals<T>(Vector<T> left, Vector<T> right) where T : struct
		{
			return Vector<T>.Equals(left, right);
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060034B9 RID: 13497 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public static bool IsHardwareAccelerated
		{
			[Intrinsic]
			get
			{
				return false;
			}
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x000C70DF File Offset: 0x000C52DF
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector<ulong> AsVectorUInt64<T>(Vector<T> value) where T : struct
		{
			return (Vector<ulong>)value;
		}
	}
}
