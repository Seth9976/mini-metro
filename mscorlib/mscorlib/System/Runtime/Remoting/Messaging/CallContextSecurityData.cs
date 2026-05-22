using System;
using System.Security.Principal;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200047E RID: 1150
	[Serializable]
	internal class CallContextSecurityData : ICloneable
	{
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06002570 RID: 9584 RVA: 0x000967F5 File Offset: 0x000949F5
		// (set) Token: 0x06002571 RID: 9585 RVA: 0x000967FD File Offset: 0x000949FD
		internal IPrincipal Principal
		{
			get
			{
				return this._principal;
			}
			set
			{
				this._principal = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x00096806 File Offset: 0x00094A06
		internal bool HasInfo
		{
			get
			{
				return this._principal != null;
			}
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x00096811 File Offset: 0x00094A11
		public object Clone()
		{
			return new CallContextSecurityData
			{
				_principal = this._principal
			};
		}

		// Token: 0x040012B3 RID: 4787
		private IPrincipal _principal;
	}
}
