using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000377 RID: 887
	internal class ObjectListPool<T>
	{
		// Token: 0x0600181E RID: 6174 RVA: 0x0006618C File Offset: 0x0006438C
		public static List<T> Get()
		{
			return ObjectListPool<T>.pool.Get();
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x000661A8 File Offset: 0x000643A8
		public static void Release(List<T> elements)
		{
			elements.Clear();
			ObjectListPool<T>.pool.Release(elements);
		}

		// Token: 0x04000C0C RID: 3084
		private static ObjectPool<List<T>> pool = new ObjectPool<List<T>>(() => new List<T>(), 20);
	}
}
