using System;

namespace System.Security.AccessControl
{
	/// <summary>Specifies the conditions for auditing attempts to access a securable object.</summary>
	// Token: 0x020003F2 RID: 1010
	[Flags]
	public enum AuditFlags
	{
		/// <summary>No access attempts are to be audited.</summary>
		// Token: 0x04001160 RID: 4448
		None = 0,
		/// <summary>Successful access attempts are to be audited.</summary>
		// Token: 0x04001161 RID: 4449
		Success = 1,
		/// <summary>Failed access attempts are to be audited.</summary>
		// Token: 0x04001162 RID: 4450
		Failure = 2
	}
}
