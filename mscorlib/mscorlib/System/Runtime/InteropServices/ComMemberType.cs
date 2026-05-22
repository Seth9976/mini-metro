using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Describes the type of a COM member.</summary>
	// Token: 0x02000523 RID: 1315
	public enum ComMemberType
	{
		/// <summary>The member is a normal method.</summary>
		// Token: 0x040015E7 RID: 5607
		Method,
		/// <summary>The member gets properties.</summary>
		// Token: 0x040015E8 RID: 5608
		PropGet,
		/// <summary>The member sets properties.</summary>
		// Token: 0x040015E9 RID: 5609
		PropSet
	}
}
