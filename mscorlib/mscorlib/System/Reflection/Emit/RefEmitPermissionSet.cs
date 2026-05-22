using System;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x0200064A RID: 1610
	internal struct RefEmitPermissionSet
	{
		// Token: 0x0600311D RID: 12573 RVA: 0x000B730A File Offset: 0x000B550A
		public RefEmitPermissionSet(SecurityAction action, string pset)
		{
			this.action = action;
			this.pset = pset;
		}

		// Token: 0x040019AF RID: 6575
		public SecurityAction action;

		// Token: 0x040019B0 RID: 6576
		public string pset;
	}
}
