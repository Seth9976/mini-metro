using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	/// <summary>Specifies the type of key container access allowed.</summary>
	// Token: 0x02000353 RID: 851
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum KeyContainerPermissionFlags
	{
		/// <summary>No access to a key container.</summary>
		// Token: 0x04000E6A RID: 3690
		NoFlags = 0,
		/// <summary>Create a key container.</summary>
		// Token: 0x04000E6B RID: 3691
		Create = 1,
		/// <summary>Open a key container and use the public key.</summary>
		// Token: 0x04000E6C RID: 3692
		Open = 2,
		/// <summary>Delete a key container.</summary>
		// Token: 0x04000E6D RID: 3693
		Delete = 4,
		/// <summary>Import a key into a key container.</summary>
		// Token: 0x04000E6E RID: 3694
		Import = 16,
		/// <summary>Export a key from a key container.</summary>
		// Token: 0x04000E6F RID: 3695
		Export = 32,
		/// <summary>Sign a file using a key.</summary>
		// Token: 0x04000E70 RID: 3696
		Sign = 256,
		/// <summary>Decrypt a key container.</summary>
		// Token: 0x04000E71 RID: 3697
		Decrypt = 512,
		/// <summary>View the access control list (ACL) for a key container.</summary>
		// Token: 0x04000E72 RID: 3698
		ViewAcl = 4096,
		/// <summary>Change the access control list (ACL) for a key container. </summary>
		// Token: 0x04000E73 RID: 3699
		ChangeAcl = 8192,
		/// <summary>Create, decrypt, delete, and open a key container; export and import a key; sign files using a key; and view and change the access control list for a key container.</summary>
		// Token: 0x04000E74 RID: 3700
		AllFlags = 13111
	}
}
