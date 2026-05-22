using System;

namespace System.Security.AccessControl
{
	/// <summary>Specifies the function of an access control entry (ACE).</summary>
	// Token: 0x020003F0 RID: 1008
	public enum AceQualifier
	{
		/// <summary>Allow access.</summary>
		// Token: 0x04001148 RID: 4424
		AccessAllowed,
		/// <summary>Deny access.</summary>
		// Token: 0x04001149 RID: 4425
		AccessDenied,
		/// <summary>Cause a system audit.</summary>
		// Token: 0x0400114A RID: 4426
		SystemAudit,
		/// <summary>Cause a system alarm.</summary>
		// Token: 0x0400114B RID: 4427
		SystemAlarm
	}
}
