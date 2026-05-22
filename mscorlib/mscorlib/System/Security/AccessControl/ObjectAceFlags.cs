using System;

namespace System.Security.AccessControl
{
	/// <summary>Specifies the presence of object types for Access Control Entries (ACEs).</summary>
	// Token: 0x0200040B RID: 1035
	[Flags]
	public enum ObjectAceFlags
	{
		/// <summary>No object types are present.</summary>
		// Token: 0x040011A6 RID: 4518
		None = 0,
		/// <summary>The type of object that is associated with the ACE is present.</summary>
		// Token: 0x040011A7 RID: 4519
		ObjectAceTypePresent = 1,
		/// <summary>The type of object that can inherit the ACE.</summary>
		// Token: 0x040011A8 RID: 4520
		InheritedObjectAceTypePresent = 2
	}
}
