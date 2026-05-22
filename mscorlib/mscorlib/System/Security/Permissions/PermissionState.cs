using System;

namespace System.Security.Permissions
{
	/// <summary>Specifies whether a permission should have all or no access to resources at creation.</summary>
	// Token: 0x02000341 RID: 833
	public enum PermissionState
	{
		/// <summary>No access to the resource protected by the permission.</summary>
		// Token: 0x04000E2F RID: 3631
		None,
		/// <summary>Full access to the resource protected by the permission.</summary>
		// Token: 0x04000E30 RID: 3632
		Unrestricted
	}
}
