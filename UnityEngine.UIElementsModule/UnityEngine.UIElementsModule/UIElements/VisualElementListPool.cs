using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000375 RID: 885
	internal static class VisualElementListPool
	{
		// Token: 0x06001817 RID: 6167 RVA: 0x000660E0 File Offset: 0x000642E0
		public static List<VisualElement> Copy(List<VisualElement> elements)
		{
			List<VisualElement> list = VisualElementListPool.pool.Get();
			list.AddRange(elements);
			return list;
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x00066108 File Offset: 0x00064308
		public static List<VisualElement> Get(int initialCapacity = 0)
		{
			List<VisualElement> list = VisualElementListPool.pool.Get();
			bool flag = initialCapacity > 0 && list.Capacity < initialCapacity;
			if (flag)
			{
				list.Capacity = initialCapacity;
			}
			return list;
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x00066144 File Offset: 0x00064344
		public static void Release(List<VisualElement> elements)
		{
			elements.Clear();
			VisualElementListPool.pool.Release(elements);
		}

		// Token: 0x04000C0A RID: 3082
		private static ObjectPool<List<VisualElement>> pool = new ObjectPool<List<VisualElement>>(() => new List<VisualElement>(), 20);
	}
}
