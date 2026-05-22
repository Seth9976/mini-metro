using System;
using System.Collections.Generic;

namespace UnityEngine.Pool
{
	// Token: 0x0200023D RID: 573
	public class ObjectPool<T> : IDisposable, IPool, IObjectPool<T> where T : class
	{
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00013F71 File Offset: 0x00012171
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00013F79 File Offset: 0x00012179
		public int CountAll { get; private set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00013F84 File Offset: 0x00012184
		public int CountInactive
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00013FA4 File Offset: 0x000121A4
		public ObjectPool(Func<T> createFunc, Action<T> actionOnGet = null, Action<T> actionOnRelease = null, Action<T> actionOnDestroy = null, bool collectionCheck = true, int defaultCapacity = 10, int maxSize = 10000)
		{
			bool flag = createFunc == null;
			if (flag)
			{
				throw new ArgumentNullException("createFunc");
			}
			bool flag2 = maxSize <= 0;
			if (flag2)
			{
				throw new ArgumentException("Max Size must be greater than 0", "maxSize");
			}
			this.m_List = new List<T>(defaultCapacity);
			this.m_CreateFunc = createFunc;
			this.m_MaxSize = maxSize;
			this.m_ActionOnGet = actionOnGet;
			this.m_ActionOnRelease = actionOnRelease;
			this.m_ActionOnDestroy = actionOnDestroy;
			this.m_CollectionCheck = collectionCheck;
			PoolManager.Register(this);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0001402C File Offset: 0x0001222C
		public T Get()
		{
			bool flag = this.m_List.Count == 0;
			T t;
			if (flag)
			{
				t = this.m_CreateFunc();
				int countAll = this.CountAll;
				this.CountAll = countAll + 1;
			}
			else
			{
				int num = this.m_List.Count - 1;
				t = this.m_List[num];
				this.m_List.RemoveAt(num);
			}
			Action<T> actionOnGet = this.m_ActionOnGet;
			if (actionOnGet != null)
			{
				actionOnGet(t);
			}
			return t;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000140B4 File Offset: 0x000122B4
		public PooledObject<T> Get(out T v)
		{
			return new PooledObject<T>(v = this.Get(), this);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000140D8 File Offset: 0x000122D8
		public void Release(T element)
		{
			Action<T> actionOnRelease = this.m_ActionOnRelease;
			if (actionOnRelease != null)
			{
				actionOnRelease(element);
			}
			bool flag = this.CountInactive < this.m_MaxSize;
			if (flag)
			{
				this.m_List.Add(element);
			}
			else
			{
				int countAll = this.CountAll;
				this.CountAll = countAll - 1;
				Action<T> actionOnDestroy = this.m_ActionOnDestroy;
				if (actionOnDestroy != null)
				{
					actionOnDestroy(element);
				}
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00014144 File Offset: 0x00012344
		public void Clear()
		{
			bool flag = this.m_ActionOnDestroy != null;
			if (flag)
			{
				foreach (T t in this.m_List)
				{
					this.m_ActionOnDestroy(t);
				}
			}
			this.m_List.Clear();
			this.CountAll = 0;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000141C8 File Offset: 0x000123C8
		public void Dispose()
		{
			this.Clear();
		}

		// Token: 0x040005F4 RID: 1524
		internal readonly List<T> m_List;

		// Token: 0x040005F5 RID: 1525
		private readonly Func<T> m_CreateFunc;

		// Token: 0x040005F6 RID: 1526
		private readonly Action<T> m_ActionOnGet;

		// Token: 0x040005F7 RID: 1527
		private readonly Action<T> m_ActionOnRelease;

		// Token: 0x040005F8 RID: 1528
		private readonly Action<T> m_ActionOnDestroy;

		// Token: 0x040005F9 RID: 1529
		private readonly int m_MaxSize;

		// Token: 0x040005FA RID: 1530
		internal bool m_CollectionCheck;
	}
}
