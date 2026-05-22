using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200047F RID: 1151
	[Serializable]
	internal class CallContextRemotingData : ICloneable
	{
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06002575 RID: 9589 RVA: 0x00096824 File Offset: 0x00094A24
		// (set) Token: 0x06002576 RID: 9590 RVA: 0x0009682C File Offset: 0x00094A2C
		internal string LogicalCallID
		{
			get
			{
				return this._logicalCallID;
			}
			set
			{
				this._logicalCallID = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06002577 RID: 9591 RVA: 0x00096835 File Offset: 0x00094A35
		internal bool HasInfo
		{
			get
			{
				return this._logicalCallID != null;
			}
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00096840 File Offset: 0x00094A40
		public object Clone()
		{
			return new CallContextRemotingData
			{
				LogicalCallID = this.LogicalCallID
			};
		}

		// Token: 0x040012B4 RID: 4788
		private string _logicalCallID;
	}
}
