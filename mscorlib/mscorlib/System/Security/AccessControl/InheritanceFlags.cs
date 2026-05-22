using System;

namespace System.Security.AccessControl
{
	/// <summary>Inheritance flags specify the semantics of inheritance for access control entries (ACEs).</summary>
	// Token: 0x02000400 RID: 1024
	[Flags]
	public enum InheritanceFlags
	{
		/// <summary>The ACE is not inherited by child objects.</summary>
		// Token: 0x0400118F RID: 4495
		None = 0,
		/// <summary>The ACE is inherited by child container objects.</summary>
		// Token: 0x04001190 RID: 4496
		ContainerInherit = 1,
		/// <summary>The ACE is inherited by child leaf objects.</summary>
		// Token: 0x04001191 RID: 4497
		ObjectInherit = 2
	}
}
