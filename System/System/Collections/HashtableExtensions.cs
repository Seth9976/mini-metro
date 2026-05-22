using System;

namespace System.Collections
{
	// Token: 0x0200036C RID: 876
	internal static class HashtableExtensions
	{
		// Token: 0x0600163C RID: 5692 RVA: 0x0005C0A3 File Offset: 0x0005A2A3
		public static bool TryGetValue<T>(this Hashtable table, object key, out T value)
		{
			if (table.ContainsKey(key))
			{
				value = (T)((object)table[key]);
				return true;
			}
			value = default(T);
			return false;
		}
	}
}
