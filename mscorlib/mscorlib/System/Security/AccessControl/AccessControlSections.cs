using System;

namespace System.Security.AccessControl
{
	/// <summary>Specifies which sections of a security descriptor to save or load.</summary>
	// Token: 0x020003EC RID: 1004
	[Flags]
	public enum AccessControlSections
	{
		/// <summary>No sections.</summary>
		// Token: 0x04001131 RID: 4401
		None = 0,
		/// <summary>The system access control list (SACL).</summary>
		// Token: 0x04001132 RID: 4402
		Audit = 1,
		/// <summary>The discretionary access control list (DACL).</summary>
		// Token: 0x04001133 RID: 4403
		Access = 2,
		/// <summary>The owner.</summary>
		// Token: 0x04001134 RID: 4404
		Owner = 4,
		/// <summary>The primary group.</summary>
		// Token: 0x04001135 RID: 4405
		Group = 8,
		/// <summary>The entire security descriptor.</summary>
		// Token: 0x04001136 RID: 4406
		All = 15
	}
}
