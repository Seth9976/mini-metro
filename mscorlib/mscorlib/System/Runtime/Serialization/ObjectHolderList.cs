using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004C9 RID: 1225
	internal class ObjectHolderList
	{
		// Token: 0x0600275F RID: 10079 RVA: 0x0009C97A File Offset: 0x0009AB7A
		internal ObjectHolderList()
			: this(8)
		{
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x0009C983 File Offset: 0x0009AB83
		internal ObjectHolderList(int startingSize)
		{
			this.m_count = 0;
			this.m_values = new ObjectHolder[startingSize];
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x0009C9A0 File Offset: 0x0009ABA0
		internal virtual void Add(ObjectHolder value)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			ObjectHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count] = value;
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0009C9DC File Offset: 0x0009ABDC
		internal ObjectHolderListEnumerator GetFixupEnumerator()
		{
			return new ObjectHolderListEnumerator(this, true);
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x0009C9E8 File Offset: 0x0009ABE8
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
			ObjectHolder[] array = new ObjectHolder[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x0009CA42 File Offset: 0x0009AC42
		internal int Version
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0009CA42 File Offset: 0x0009AC42
		internal int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0400137E RID: 4990
		internal ObjectHolder[] m_values;

		// Token: 0x0400137F RID: 4991
		internal int m_count;
	}
}
