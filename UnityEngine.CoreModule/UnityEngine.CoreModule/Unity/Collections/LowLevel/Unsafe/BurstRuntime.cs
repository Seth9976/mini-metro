using System;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x0200004F RID: 79
	internal static class BurstRuntime
	{
		// Token: 0x060000AC RID: 172 RVA: 0x00003304 File Offset: 0x00001504
		public static long GetHashCode64<T>()
		{
			return BurstRuntime.HashCode64<T>.Value;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000331C File Offset: 0x0000151C
		internal static long HashStringWithFNV1A64(string text)
		{
			ulong num = 14695981039346656037UL;
			foreach (char c in text)
			{
				num = 1099511628211UL * (num ^ (ulong)((byte)(c & 'ÿ')));
				num = 1099511628211UL * (num ^ (ulong)((byte)(c >> 8)));
			}
			return (long)num;
		}

		// Token: 0x02000050 RID: 80
		private struct HashCode64<T>
		{
			// Token: 0x040000CF RID: 207
			public static readonly long Value = BurstRuntime.HashStringWithFNV1A64(typeof(T).AssemblyQualifiedName);
		}
	}
}
