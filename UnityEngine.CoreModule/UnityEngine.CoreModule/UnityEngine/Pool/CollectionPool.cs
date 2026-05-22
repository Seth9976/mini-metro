using System;
using System.Collections.Generic;

namespace UnityEngine.Pool
{
	// Token: 0x02000239 RID: 569
	public class CollectionPool<TCollection, TItem> where TCollection : class, ICollection<TItem>, new()
	{
		// Token: 0x0600088A RID: 2186 RVA: 0x00013EF3 File Offset: 0x000120F3
		public static TCollection Get()
		{
			return CollectionPool<TCollection, TItem>.s_Pool.Get();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00013EFF File Offset: 0x000120FF
		public static PooledObject<TCollection> Get(out TCollection value)
		{
			return CollectionPool<TCollection, TItem>.s_Pool.Get(out value);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00013F0C File Offset: 0x0001210C
		public static void Release(TCollection toRelease)
		{
			CollectionPool<TCollection, TItem>.s_Pool.Release(toRelease);
		}

		// Token: 0x040005F2 RID: 1522
		internal static readonly ObjectPool<TCollection> s_Pool = new ObjectPool<TCollection>(() => new TCollection(), null, delegate(TCollection l)
		{
			l.Clear();
		}, null, true, 10, 10000);
	}
}
