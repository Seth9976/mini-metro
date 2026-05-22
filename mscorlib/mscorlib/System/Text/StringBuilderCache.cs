using System;

namespace System.Text
{
	// Token: 0x020002E5 RID: 741
	internal static class StringBuilderCache
	{
		// Token: 0x06001A1C RID: 6684 RVA: 0x00063914 File Offset: 0x00061B14
		public static StringBuilder Acquire(int capacity = 16)
		{
			if (capacity <= 360)
			{
				StringBuilder stringBuilder = StringBuilderCache.t_cachedInstance;
				if (stringBuilder != null && capacity <= stringBuilder.Capacity)
				{
					StringBuilderCache.t_cachedInstance = null;
					stringBuilder.Clear();
					return stringBuilder;
				}
			}
			return new StringBuilder(capacity);
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x00063950 File Offset: 0x00061B50
		public static void Release(StringBuilder sb)
		{
			if (sb.Capacity <= 360)
			{
				StringBuilderCache.t_cachedInstance = sb;
			}
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x00063965 File Offset: 0x00061B65
		public static string GetStringAndRelease(StringBuilder sb)
		{
			string text = sb.ToString();
			StringBuilderCache.Release(sb);
			return text;
		}

		// Token: 0x04000CC7 RID: 3271
		[ThreadStatic]
		private static StringBuilder t_cachedInstance;
	}
}
