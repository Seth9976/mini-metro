using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C7 RID: 967
	internal class LinkedPool<T> where T : LinkedPoolItem<T>
	{
		// Token: 0x0600199F RID: 6559 RVA: 0x0006E0FB File Offset: 0x0006C2FB
		public LinkedPool(Func<T> createFunc, Action<T> resetAction, int limit = 10000)
		{
			Debug.Assert(createFunc != null);
			this.m_CreateFunc = createFunc;
			Debug.Assert(resetAction != null);
			this.m_ResetAction = resetAction;
			Debug.Assert(limit > 0);
			this.m_Limit = limit;
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x0006E138 File Offset: 0x0006C338
		// (set) Token: 0x060019A1 RID: 6561 RVA: 0x0006E140 File Offset: 0x0006C340
		public int Count { get; private set; }

		// Token: 0x060019A2 RID: 6562 RVA: 0x0006E149 File Offset: 0x0006C349
		public void Clear()
		{
			this.m_PoolFirst = default(T);
			this.Count = 0;
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x0006E160 File Offset: 0x0006C360
		public T Get()
		{
			T t = this.m_PoolFirst;
			bool flag = this.m_PoolFirst != null;
			if (flag)
			{
				int num = this.Count - 1;
				this.Count = num;
				this.m_PoolFirst = t.poolNext;
				this.m_ResetAction(t);
			}
			else
			{
				t = this.m_CreateFunc();
			}
			return t;
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x0006E1CC File Offset: 0x0006C3CC
		public void Return(T item)
		{
			bool flag = this.Count < this.m_Limit;
			if (flag)
			{
				item.poolNext = this.m_PoolFirst;
				this.m_PoolFirst = item;
				int num = this.Count + 1;
				this.Count = num;
			}
		}

		// Token: 0x04000D90 RID: 3472
		private readonly Func<T> m_CreateFunc;

		// Token: 0x04000D91 RID: 3473
		private readonly Action<T> m_ResetAction;

		// Token: 0x04000D92 RID: 3474
		private readonly int m_Limit;

		// Token: 0x04000D93 RID: 3475
		private T m_PoolFirst;
	}
}
