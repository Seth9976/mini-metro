using System;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200045C RID: 1116
	[Serializable]
	internal class CrossAppDomainData
	{
		// Token: 0x060024F7 RID: 9463 RVA: 0x00095638 File Offset: 0x00093838
		internal CrossAppDomainData(int domainId)
		{
			this._ContextID = 0;
			this._DomainID = domainId;
			this._processGuid = RemotingConfiguration.ProcessId;
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x0009565E File Offset: 0x0009385E
		internal int DomainID
		{
			get
			{
				return this._DomainID;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x00095666 File Offset: 0x00093866
		internal string ProcessID
		{
			get
			{
				return this._processGuid;
			}
		}

		// Token: 0x04001280 RID: 4736
		private object _ContextID;

		// Token: 0x04001281 RID: 4737
		private int _DomainID;

		// Token: 0x04001282 RID: 4738
		private string _processGuid;
	}
}
