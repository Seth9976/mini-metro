using System;

namespace System.ComponentModel
{
	/// <summary>Defines identifiers for types of inheritance levels.</summary>
	// Token: 0x020002C1 RID: 705
	public enum InheritanceLevel
	{
		/// <summary>The object is inherited.</summary>
		// Token: 0x04000B1B RID: 2843
		Inherited = 1,
		/// <summary>The object is inherited, but has read-only access.</summary>
		// Token: 0x04000B1C RID: 2844
		InheritedReadOnly,
		/// <summary>The object is not inherited.</summary>
		// Token: 0x04000B1D RID: 2845
		NotInherited
	}
}
