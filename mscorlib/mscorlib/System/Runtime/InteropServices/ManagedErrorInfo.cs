using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000549 RID: 1353
	internal class ManagedErrorInfo : IErrorInfo
	{
		// Token: 0x060029FC RID: 10748 RVA: 0x000A83DB File Offset: 0x000A65DB
		public ManagedErrorInfo(Exception e)
		{
			this.m_Exception = e;
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060029FD RID: 10749 RVA: 0x000A83EA File Offset: 0x000A65EA
		public Exception Exception
		{
			get
			{
				return this.m_Exception;
			}
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000A83F2 File Offset: 0x000A65F2
		public int GetGUID(out Guid guid)
		{
			guid = Guid.Empty;
			return 0;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000A8400 File Offset: 0x000A6600
		public int GetSource(out string source)
		{
			source = this.m_Exception.Source;
			return 0;
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000A8410 File Offset: 0x000A6610
		public int GetDescription(out string description)
		{
			description = this.m_Exception.Message;
			return 0;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000A8420 File Offset: 0x000A6620
		public int GetHelpFile(out string helpFile)
		{
			helpFile = this.m_Exception.HelpLink;
			return 0;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000A8430 File Offset: 0x000A6630
		public int GetHelpContext(out uint helpContext)
		{
			helpContext = 0U;
			return 0;
		}

		// Token: 0x04001675 RID: 5749
		private Exception m_Exception;
	}
}
