using System;

namespace System
{
	// Token: 0x0200017D RID: 381
	internal sealed class LocalDataStoreHolder
	{
		// Token: 0x06000DEB RID: 3563 RVA: 0x0003AD9D File Offset: 0x00038F9D
		public LocalDataStoreHolder(LocalDataStore store)
		{
			this.m_Store = store;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0003ADAC File Offset: 0x00038FAC
		protected override void Finalize()
		{
			try
			{
				LocalDataStore store = this.m_Store;
				if (store != null)
				{
					store.Dispose();
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0003ADE4 File Offset: 0x00038FE4
		public LocalDataStore Store
		{
			get
			{
				return this.m_Store;
			}
		}

		// Token: 0x040005D8 RID: 1496
		private LocalDataStore m_Store;
	}
}
