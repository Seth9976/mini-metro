using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x0200074E RID: 1870
	internal sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
	{
		// Token: 0x06003C96 RID: 15510 RVA: 0x00003C4D File Offset: 0x00001E4D
		private ReferenceEqualityComparer()
		{
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x000E7674 File Offset: 0x000E5874
		public bool Equals(T x, T y)
		{
			return x == y;
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x000E7684 File Offset: 0x000E5884
		public int GetHashCode(T obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}

		// Token: 0x0400204F RID: 8271
		internal static readonly ReferenceEqualityComparer<T> Instance = new ReferenceEqualityComparer<T>();
	}
}
