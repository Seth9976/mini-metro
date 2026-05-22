using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002C RID: 44
	internal struct TextBackingContainer
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0001C594 File Offset: 0x0001A794
		public int Capacity
		{
			get
			{
				return this.m_Array.Length;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0001C5B0 File Offset: 0x0001A7B0
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0001C5C8 File Offset: 0x0001A7C8
		public int Count
		{
			get
			{
				return this.m_Count;
			}
			set
			{
				this.m_Count = value;
			}
		}

		// Token: 0x17000034 RID: 52
		public uint this[int index]
		{
			get
			{
				return this.m_Array[index];
			}
			set
			{
				bool flag = index >= this.m_Array.Length;
				if (flag)
				{
					this.Resize(index);
				}
				this.m_Array[index] = value;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0001C621 File Offset: 0x0001A821
		public TextBackingContainer(int size)
		{
			this.m_Array = new uint[size];
			this.m_Count = 0;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0001C637 File Offset: 0x0001A837
		public void Resize(int size)
		{
			size = Mathf.NextPowerOfTwo(size + 1);
			Array.Resize<uint>(ref this.m_Array, size);
		}

		// Token: 0x04000209 RID: 521
		private uint[] m_Array;

		// Token: 0x0400020A RID: 522
		private int m_Count;
	}
}
