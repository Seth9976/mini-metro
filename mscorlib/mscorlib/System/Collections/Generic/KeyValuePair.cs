using System;
using System.Text;

namespace System.Collections.Generic
{
	// Token: 0x02000743 RID: 1859
	public static class KeyValuePair
	{
		// Token: 0x06003C28 RID: 15400 RVA: 0x000E5FE0 File Offset: 0x000E41E0
		internal static string PairToString(object key, object value)
		{
			StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
			stringBuilder.Append('[');
			if (key != null)
			{
				stringBuilder.Append(key);
			}
			stringBuilder.Append(", ");
			if (value != null)
			{
				stringBuilder.Append(value);
			}
			stringBuilder.Append(']');
			return StringBuilderCache.GetStringAndRelease(stringBuilder);
		}
	}
}
