using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000241 RID: 577
	internal class ObjectPool<T> where T : new()
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x000398F4 File Offset: 0x00037AF4
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x0003990C File Offset: 0x00037B0C
		public int maxSize
		{
			get
			{
				return this.m_MaxSize;
			}
			set
			{
				this.m_MaxSize = Math.Max(0, value);
				while (this.Size() > this.m_MaxSize)
				{
					this.Get();
				}
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00039944 File Offset: 0x00037B44
		public ObjectPool(Func<T> CreateFunc, int maxSize = 100)
		{
			this.maxSize = maxSize;
			bool flag = CreateFunc == null;
			if (flag)
			{
				this.CreateFunc = () => new T();
			}
			else
			{
				this.CreateFunc = CreateFunc;
			}
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000399A8 File Offset: 0x00037BA8
		public int Size()
		{
			return this.m_Stack.Count;
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x000399C8 File Offset: 0x00037BC8
		public T Get()
		{
			return (this.m_Stack.Count == 0) ? this.CreateFunc() : this.m_Stack.Pop();
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00039A04 File Offset: 0x00037C04
		public void Release(T element)
		{
			bool flag = this.m_Stack.Count > 0 && this.m_Stack.Peek() == element;
			if (flag)
			{
				Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
			}
			bool flag2 = this.m_Stack.Count < this.maxSize;
			if (flag2)
			{
				this.m_Stack.Push(element);
			}
		}

		// Token: 0x04000741 RID: 1857
		private readonly Stack<T> m_Stack = new Stack<T>();

		// Token: 0x04000742 RID: 1858
		private int m_MaxSize;

		// Token: 0x04000743 RID: 1859
		internal Func<T> CreateFunc;
	}
}
