using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004C7 RID: 1223
	[Serializable]
	internal class FixupHolderList
	{
		// Token: 0x06002752 RID: 10066 RVA: 0x0009C743 File Offset: 0x0009A943
		internal FixupHolderList()
			: this(2)
		{
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x0009C74C File Offset: 0x0009A94C
		internal FixupHolderList(int startingSize)
		{
			this.m_count = 0;
			this.m_values = new FixupHolder[startingSize];
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x0009C768 File Offset: 0x0009A968
		internal virtual void Add(FixupHolder fixup)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			FixupHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count] = fixup;
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0009C7A4 File Offset: 0x0009A9A4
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
			FixupHolder[] array = new FixupHolder[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x04001378 RID: 4984
		internal FixupHolder[] m_values;

		// Token: 0x04001379 RID: 4985
		internal int m_count;
	}
}
