using System;

namespace System
{
	// Token: 0x0200017E RID: 382
	internal sealed class LocalDataStoreElement
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x0003ADEC File Offset: 0x00038FEC
		public LocalDataStoreElement(long cookie)
		{
			this.m_cookie = cookie;
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0003ADFB File Offset: 0x00038FFB
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x0003AE03 File Offset: 0x00039003
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0003AE0C File Offset: 0x0003900C
		public long Cookie
		{
			get
			{
				return this.m_cookie;
			}
		}

		// Token: 0x040005D9 RID: 1497
		private object m_value;

		// Token: 0x040005DA RID: 1498
		private long m_cookie;
	}
}
