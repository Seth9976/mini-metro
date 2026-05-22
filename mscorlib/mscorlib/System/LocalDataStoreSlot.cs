using System;
using System.Runtime.InteropServices;
using Unity;

namespace System
{
	/// <summary>Encapsulates a memory slot to store local data. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000180 RID: 384
	[ComVisible(true)]
	public sealed class LocalDataStoreSlot
	{
		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003B004 File Offset: 0x00039204
		internal LocalDataStoreSlot(LocalDataStoreMgr mgr, int slot, long cookie)
		{
			this.m_mgr = mgr;
			this.m_slot = slot;
			this.m_cookie = cookie;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0003B021 File Offset: 0x00039221
		internal LocalDataStoreMgr Manager
		{
			get
			{
				return this.m_mgr;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0003B029 File Offset: 0x00039229
		internal int Slot
		{
			get
			{
				return this.m_slot;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0003B031 File Offset: 0x00039231
		internal long Cookie
		{
			get
			{
				return this.m_cookie;
			}
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0003B03C File Offset: 0x0003923C
		protected override void Finalize()
		{
			try
			{
				LocalDataStoreMgr mgr = this.m_mgr;
				if (mgr != null)
				{
					int slot = this.m_slot;
					this.m_slot = -1;
					mgr.FreeDataSlot(slot, this.m_cookie);
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal LocalDataStoreSlot()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040005DD RID: 1501
		private LocalDataStoreMgr m_mgr;

		// Token: 0x040005DE RID: 1502
		private int m_slot;

		// Token: 0x040005DF RID: 1503
		private long m_cookie;
	}
}
