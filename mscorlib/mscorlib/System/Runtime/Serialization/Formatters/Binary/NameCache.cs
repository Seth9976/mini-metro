using System;
using System.Collections.Concurrent;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000511 RID: 1297
	internal sealed class NameCache
	{
		// Token: 0x06002945 RID: 10565 RVA: 0x000A6D7C File Offset: 0x000A4F7C
		internal object GetCachedValue(string name)
		{
			this.name = name;
			object obj;
			if (!NameCache.ht.TryGetValue(name, out obj))
			{
				return null;
			}
			return obj;
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000A6DA2 File Offset: 0x000A4FA2
		internal void SetCachedValue(object value)
		{
			NameCache.ht[this.name] = value;
		}

		// Token: 0x04001596 RID: 5526
		private static ConcurrentDictionary<string, object> ht = new ConcurrentDictionary<string, object>();

		// Token: 0x04001597 RID: 5527
		private string name;
	}
}
