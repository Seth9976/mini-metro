using System;

namespace System.Security.AccessControl
{
	/// <summary>These flags affect the security descriptor behavior.</summary>
	// Token: 0x020003F8 RID: 1016
	[Flags]
	public enum ControlFlags
	{
		/// <summary>No control flags.</summary>
		// Token: 0x04001170 RID: 4464
		None = 0,
		/// <summary>Specifies that the owner <see cref="T:System.Security.Principal.SecurityIdentifier" /> was obtained by a defaulting mechanism. Set by resource managers only; should not be set by callers.  </summary>
		// Token: 0x04001171 RID: 4465
		OwnerDefaulted = 1,
		/// <summary>Specifies that the group <see cref="T:System.Security.Principal.SecurityIdentifier" /> was obtained by a defaulting mechanism. Set by resource managers only; should not be set by callers.</summary>
		// Token: 0x04001172 RID: 4466
		GroupDefaulted = 2,
		/// <summary>Specifies that the DACL is not null. Set by resource managers or users.  </summary>
		// Token: 0x04001173 RID: 4467
		DiscretionaryAclPresent = 4,
		/// <summary>Specifies that the DACL was obtained by a defaulting mechanism. Set by resource managers only.</summary>
		// Token: 0x04001174 RID: 4468
		DiscretionaryAclDefaulted = 8,
		/// <summary>Specifies that the SACL is not null. Set by resource managers or users.</summary>
		// Token: 0x04001175 RID: 4469
		SystemAclPresent = 16,
		/// <summary>Specifies that the SACL was obtained by a defaulting mechanism. Set by resource managers only.</summary>
		// Token: 0x04001176 RID: 4470
		SystemAclDefaulted = 32,
		/// <summary>Ignored.</summary>
		// Token: 0x04001177 RID: 4471
		DiscretionaryAclUntrusted = 64,
		/// <summary>Ignored.</summary>
		// Token: 0x04001178 RID: 4472
		ServerSecurity = 128,
		/// <summary>Ignored.</summary>
		// Token: 0x04001179 RID: 4473
		DiscretionaryAclAutoInheritRequired = 256,
		/// <summary>Ignored.</summary>
		// Token: 0x0400117A RID: 4474
		SystemAclAutoInheritRequired = 512,
		/// <summary>Specifies that the Discretionary Access Control List (DACL) has been automatically inherited from the parent. Set by resource managers only.</summary>
		// Token: 0x0400117B RID: 4475
		DiscretionaryAclAutoInherited = 1024,
		/// <summary>Specifies that the System Access Control List (SACL) has been automatically inherited from the parent. Set by resource managers only.</summary>
		// Token: 0x0400117C RID: 4476
		SystemAclAutoInherited = 2048,
		/// <summary>Specifies that the resource manager prevents auto-inheritance. Set by resource managers or users.  </summary>
		// Token: 0x0400117D RID: 4477
		DiscretionaryAclProtected = 4096,
		/// <summary>Specifies that the resource manager prevents auto-inheritance. Set by resource managers or users.</summary>
		// Token: 0x0400117E RID: 4478
		SystemAclProtected = 8192,
		/// <summary>Specifies that the contents of the Reserved field are valid.</summary>
		// Token: 0x0400117F RID: 4479
		RMControlValid = 16384,
		/// <summary>Specifies that the security descriptor binary representation is in the self-relative format.  This flag is always set.</summary>
		// Token: 0x04001180 RID: 4480
		SelfRelative = 32768
	}
}
