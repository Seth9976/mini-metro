using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004CA RID: 1226
	internal class ObjectHolderListEnumerator
	{
		// Token: 0x06002766 RID: 10086 RVA: 0x0009CA4A File Offset: 0x0009AC4A
		internal ObjectHolderListEnumerator(ObjectHolderList list, bool isFixupEnumerator)
		{
			this.m_list = list;
			this.m_startingVersion = this.m_list.Version;
			this.m_currPos = -1;
			this.m_isFixupEnumerator = isFixupEnumerator;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0009CA78 File Offset: 0x0009AC78
		internal bool MoveNext()
		{
			if (this.m_isFixupEnumerator)
			{
				int num;
				do
				{
					num = this.m_currPos + 1;
					this.m_currPos = num;
				}
				while (num < this.m_list.Count && this.m_list.m_values[this.m_currPos].CompletelyFixed);
				return this.m_currPos != this.m_list.Count;
			}
			this.m_currPos++;
			return this.m_currPos != this.m_list.Count;
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0009CAFF File Offset: 0x0009ACFF
		internal ObjectHolder Current
		{
			get
			{
				return this.m_list.m_values[this.m_currPos];
			}
		}

		// Token: 0x04001380 RID: 4992
		private bool m_isFixupEnumerator;

		// Token: 0x04001381 RID: 4993
		private ObjectHolderList m_list;

		// Token: 0x04001382 RID: 4994
		private int m_startingVersion;

		// Token: 0x04001383 RID: 4995
		private int m_currPos;
	}
}
