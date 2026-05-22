using System;

namespace System.Security.AccessControl
{
	/// <summary>Specifies the section of a security descriptor to be queried or set.</summary>
	// Token: 0x02000412 RID: 1042
	[Flags]
	public enum SecurityInfos
	{
		/// <summary>Specifies the owner identifier.</summary>
		// Token: 0x040011C8 RID: 4552
		Owner = 1,
		/// <summary>Specifies the primary group identifier.</summary>
		// Token: 0x040011C9 RID: 4553
		Group = 2,
		/// <summary>Specifies the discretionary access control list (DACL).</summary>
		// Token: 0x040011CA RID: 4554
		DiscretionaryAcl = 4,
		/// <summary>Specifies the system access control list (SACL).</summary>
		// Token: 0x040011CB RID: 4555
		SystemAcl = 8
	}
}
