using System;

namespace System.ComponentModel
{
	/// <summary>Defines identifiers that indicate the type of a refresh of the Properties window.</summary>
	// Token: 0x02000358 RID: 856
	public enum RefreshProperties
	{
		/// <summary>No refresh is necessary.</summary>
		// Token: 0x04000C97 RID: 3223
		None,
		/// <summary>The properties should be requeried and the view should be refreshed.</summary>
		// Token: 0x04000C98 RID: 3224
		All,
		/// <summary>The view should be refreshed.</summary>
		// Token: 0x04000C99 RID: 3225
		Repaint
	}
}
