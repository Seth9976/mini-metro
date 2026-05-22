using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004C8 RID: 1224
	[Serializable]
	internal class LongList
	{
		// Token: 0x06002756 RID: 10070 RVA: 0x0009C7FE File Offset: 0x0009A9FE
		internal LongList()
			: this(2)
		{
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x0009C807 File Offset: 0x0009AA07
		internal LongList(int startingSize)
		{
			this.m_count = 0;
			this.m_totalItems = 0;
			this.m_values = new long[startingSize];
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x0009C82C File Offset: 0x0009AA2C
		internal void Add(long value)
		{
			if (this.m_totalItems == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			long[] values = this.m_values;
			int totalItems = this.m_totalItems;
			this.m_totalItems = totalItems + 1;
			values[totalItems] = value;
			this.m_count++;
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x0009C876 File Offset: 0x0009AA76
		internal int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x0009C87E File Offset: 0x0009AA7E
		internal void StartEnumeration()
		{
			this.m_currentItem = -1;
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x0009C888 File Offset: 0x0009AA88
		internal bool MoveNext()
		{
			int num;
			do
			{
				num = this.m_currentItem + 1;
				this.m_currentItem = num;
			}
			while (num < this.m_totalItems && this.m_values[this.m_currentItem] == -1L);
			return this.m_currentItem != this.m_totalItems;
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x0009C8D0 File Offset: 0x0009AAD0
		internal long Current
		{
			get
			{
				return this.m_values[this.m_currentItem];
			}
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x0009C8E0 File Offset: 0x0009AAE0
		internal bool RemoveElement(long value)
		{
			int num = 0;
			while (num < this.m_totalItems && this.m_values[num] != value)
			{
				num++;
			}
			if (num == this.m_totalItems)
			{
				return false;
			}
			this.m_values[num] = -1L;
			return true;
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x0009C920 File Offset: 0x0009AB20
		private void EnlargeArray()
		{
			int num = this.m_values.Length * 2;
			if (num < 0)
			{
				if (num == 2147483647)
				{
					throw new SerializationException(Environment.GetResourceString("The internal array cannot expand to greater than Int32.MaxValue elements."));
				}
				num = int.MaxValue;
			}
			long[] array = new long[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x0400137A RID: 4986
		private long[] m_values;

		// Token: 0x0400137B RID: 4987
		private int m_count;

		// Token: 0x0400137C RID: 4988
		private int m_totalItems;

		// Token: 0x0400137D RID: 4989
		private int m_currentItem;
	}
}
