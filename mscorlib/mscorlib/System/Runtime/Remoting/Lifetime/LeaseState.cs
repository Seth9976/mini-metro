using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Lifetime
{
	/// <summary>Indicates the possible lease states of a lifetime lease.</summary>
	// Token: 0x02000444 RID: 1092
	[ComVisible(true)]
	[Serializable]
	public enum LeaseState
	{
		/// <summary>The lease is not initialized.</summary>
		// Token: 0x0400124F RID: 4687
		Null,
		/// <summary>The lease has been created, but is not yet active.</summary>
		// Token: 0x04001250 RID: 4688
		Initial,
		/// <summary>The lease is active and has not expired.</summary>
		// Token: 0x04001251 RID: 4689
		Active,
		/// <summary>The lease has expired and is seeking sponsorship.</summary>
		// Token: 0x04001252 RID: 4690
		Renewing,
		/// <summary>The lease has expired and cannot be renewed.</summary>
		// Token: 0x04001253 RID: 4691
		Expired
	}
}
