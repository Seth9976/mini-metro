using System;

namespace System.Security.Permissions
{
	/// <summary>Specifies the type of clipboard access that is allowed to the calling code.</summary>
	// Token: 0x02000344 RID: 836
	public enum UIPermissionClipboard
	{
		/// <summary>Clipboard can be used without restriction.</summary>
		// Token: 0x04000E3F RID: 3647
		AllClipboard = 2,
		/// <summary>Clipboard cannot be used.</summary>
		// Token: 0x04000E40 RID: 3648
		NoClipboard = 0,
		/// <summary>The ability to put data on the clipboard (Copy, Cut) is unrestricted. Intrinsic controls that accept Paste, such as text box, can accept the clipboard data, but user controls that must programmatically read the clipboard cannot.</summary>
		// Token: 0x04000E41 RID: 3649
		OwnClipboard
	}
}
