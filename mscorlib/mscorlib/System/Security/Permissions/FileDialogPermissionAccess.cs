using System;

namespace System.Security.Permissions
{
	/// <summary>Specifies the type of access to files allowed through the File dialog boxes.</summary>
	// Token: 0x0200033E RID: 830
	[Flags]
	public enum FileDialogPermissionAccess
	{
		/// <summary>No access to files through the File dialog boxes.</summary>
		// Token: 0x04000E1D RID: 3613
		None = 0,
		/// <summary>Ability to open files through the File dialog boxes.</summary>
		// Token: 0x04000E1E RID: 3614
		Open = 1,
		/// <summary>Ability to open and save files through the File dialog boxes.</summary>
		// Token: 0x04000E1F RID: 3615
		OpenSave = 3,
		/// <summary>Ability to save files through the File dialog boxes.</summary>
		// Token: 0x04000E20 RID: 3616
		Save = 2
	}
}
