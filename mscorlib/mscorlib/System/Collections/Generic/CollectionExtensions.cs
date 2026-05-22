using System;

namespace System.Collections.Generic
{
	// Token: 0x0200074F RID: 1871
	public static class CollectionExtensions
	{
		// Token: 0x06003C9A RID: 15514 RVA: 0x000E76A0 File Offset: 0x000E58A0
		public static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key)
		{
			return dictionary.GetValueOrDefault(key, default(TValue));
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x000E76C0 File Offset: 0x000E58C0
		public static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			TValue tvalue;
			if (!dictionary.TryGetValue(key, out tvalue))
			{
				return defaultValue;
			}
			return tvalue;
		}
	}
}
