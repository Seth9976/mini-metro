using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>Identifies the operating system, or platform, supported by an assembly.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001CB RID: 459
	[ComVisible(true)]
	[Serializable]
	public enum PlatformID
	{
		/// <summary>The operating system is Win32s. Win32s is a layer that runs on 16-bit versions of Windows to provide access to 32-bit applications.</summary>
		// Token: 0x0400078D RID: 1933
		Win32S,
		/// <summary>The operating system is Windows 95 or Windows 98.</summary>
		// Token: 0x0400078E RID: 1934
		Win32Windows,
		/// <summary>The operating system is Windows NT or later.</summary>
		// Token: 0x0400078F RID: 1935
		Win32NT,
		/// <summary>The operating system is Windows CE.</summary>
		// Token: 0x04000790 RID: 1936
		WinCE,
		/// <summary>The operating system is Unix.</summary>
		// Token: 0x04000791 RID: 1937
		Unix,
		/// <summary>The development platform is Xbox 360.</summary>
		// Token: 0x04000792 RID: 1938
		Xbox,
		/// <summary>The operating system is Macintosh.</summary>
		// Token: 0x04000793 RID: 1939
		MacOSX
	}
}
