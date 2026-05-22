using System;
using System.Diagnostics;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200003B RID: 59
	[DebuggerDisplay("Item count = {m_Count}")]
	internal struct TextProcessingStack<T>
	{
		// Token: 0x06000185 RID: 389 RVA: 0x0002080F File Offset: 0x0001EA0F
		public TextProcessingStack(T[] stack)
		{
			this.itemStack = stack;
			this.m_Capacity = stack.Length;
			this.index = 0;
			this.m_RolloverSize = 0;
			this.m_DefaultItem = default(T);
			this.m_Count = 0;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00020843 File Offset: 0x0001EA43
		public TextProcessingStack(int capacity)
		{
			this.itemStack = new T[capacity];
			this.m_Capacity = capacity;
			this.index = 0;
			this.m_RolloverSize = 0;
			this.m_DefaultItem = default(T);
			this.m_Count = 0;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0002087A File Offset: 0x0001EA7A
		public TextProcessingStack(int capacity, int rolloverSize)
		{
			this.itemStack = new T[capacity];
			this.m_Capacity = capacity;
			this.index = 0;
			this.m_RolloverSize = rolloverSize;
			this.m_DefaultItem = default(T);
			this.m_Count = 0;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000208B4 File Offset: 0x0001EAB4
		public int Count
		{
			get
			{
				return this.m_Count;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000208CC File Offset: 0x0001EACC
		public T current
		{
			get
			{
				bool flag = this.index > 0;
				T t;
				if (flag)
				{
					t = this.itemStack[this.index - 1];
				}
				else
				{
					t = this.itemStack[0];
				}
				return t;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00020910 File Offset: 0x0001EB10
		internal static void SetDefault(TextProcessingStack<T>[] stack, T item)
		{
			for (int i = 0; i < stack.Length; i++)
			{
				stack[i].SetDefault(item);
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0002093E File Offset: 0x0001EB3E
		public void Clear()
		{
			this.index = 0;
			this.m_Count = 0;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00020950 File Offset: 0x0001EB50
		public void SetDefault(T item)
		{
			bool flag = this.itemStack == null;
			if (flag)
			{
				this.m_Capacity = 4;
				this.itemStack = new T[this.m_Capacity];
				this.m_DefaultItem = default(T);
			}
			this.itemStack[0] = item;
			this.index = 1;
			this.m_Count = 1;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000209AC File Offset: 0x0001EBAC
		public void Add(T item)
		{
			bool flag = this.index < this.itemStack.Length;
			if (flag)
			{
				this.itemStack[this.index] = item;
				this.index++;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000209F0 File Offset: 0x0001EBF0
		public T Remove()
		{
			this.index--;
			this.m_Count--;
			bool flag = this.index <= 0;
			T t;
			if (flag)
			{
				this.m_Count = 0;
				this.index = 1;
				t = this.itemStack[0];
			}
			else
			{
				t = this.itemStack[this.index - 1];
			}
			return t;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00020A60 File Offset: 0x0001EC60
		public void Push(T item)
		{
			bool flag = this.index == this.m_Capacity;
			if (flag)
			{
				this.m_Capacity *= 2;
				bool flag2 = this.m_Capacity == 0;
				if (flag2)
				{
					this.m_Capacity = 4;
				}
				Array.Resize<T>(ref this.itemStack, this.m_Capacity);
			}
			this.itemStack[this.index] = item;
			bool flag3 = this.m_RolloverSize == 0;
			if (flag3)
			{
				this.index++;
				this.m_Count++;
			}
			else
			{
				this.index = (this.index + 1) % this.m_RolloverSize;
				this.m_Count = ((this.m_Count < this.m_RolloverSize) ? (this.m_Count + 1) : this.m_RolloverSize);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00020B30 File Offset: 0x0001ED30
		public T Pop()
		{
			bool flag = this.index == 0 && this.m_RolloverSize == 0;
			T t;
			if (flag)
			{
				t = default(T);
			}
			else
			{
				bool flag2 = this.m_RolloverSize == 0;
				if (flag2)
				{
					this.index--;
				}
				else
				{
					this.index = (this.index - 1) % this.m_RolloverSize;
					this.index = ((this.index < 0) ? (this.index + this.m_RolloverSize) : this.index);
				}
				T t2 = this.itemStack[this.index];
				this.itemStack[this.index] = this.m_DefaultItem;
				this.m_Count = ((this.m_Count > 0) ? (this.m_Count - 1) : 0);
				t = t2;
			}
			return t;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00020C08 File Offset: 0x0001EE08
		public T Peek()
		{
			bool flag = this.index == 0;
			T t;
			if (flag)
			{
				t = this.m_DefaultItem;
			}
			else
			{
				t = this.itemStack[this.index - 1];
			}
			return t;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00020C44 File Offset: 0x0001EE44
		public T CurrentItem()
		{
			bool flag = this.index > 0;
			T t;
			if (flag)
			{
				t = this.itemStack[this.index - 1];
			}
			else
			{
				t = this.itemStack[0];
			}
			return t;
		}

		// Token: 0x0400031D RID: 797
		public T[] itemStack;

		// Token: 0x0400031E RID: 798
		public int index;

		// Token: 0x0400031F RID: 799
		private T m_DefaultItem;

		// Token: 0x04000320 RID: 800
		private int m_Capacity;

		// Token: 0x04000321 RID: 801
		private int m_RolloverSize;

		// Token: 0x04000322 RID: 802
		private int m_Count;
	}
}
