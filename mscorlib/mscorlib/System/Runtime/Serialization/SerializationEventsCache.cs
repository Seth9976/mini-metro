using System;
using System.Collections.Concurrent;

namespace System.Runtime.Serialization
{
	// Token: 0x020004BB RID: 1211
	internal static class SerializationEventsCache
	{
		// Token: 0x060026DB RID: 9947 RVA: 0x0009A4B8 File Offset: 0x000986B8
		internal static SerializationEvents GetSerializationEventsForType(Type t)
		{
			return SerializationEventsCache.s_cache.GetOrAdd(t, (Type type) => new SerializationEvents(type));
		}

		// Token: 0x0400134A RID: 4938
		private static readonly ConcurrentDictionary<Type, SerializationEvents> s_cache = new ConcurrentDictionary<Type, SerializationEvents>();
	}
}
