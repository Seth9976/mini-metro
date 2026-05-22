using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Specifies the type of the portable executable (PE) file.</summary>
	// Token: 0x02000672 RID: 1650
	[ComVisible(true)]
	[Serializable]
	public enum PEFileKinds
	{
		/// <summary>The portable executable (PE) file is a DLL.</summary>
		// Token: 0x04001BA9 RID: 7081
		Dll = 1,
		/// <summary>The application is a console (not a Windows-based) application.</summary>
		// Token: 0x04001BAA RID: 7082
		ConsoleApplication,
		/// <summary>The application is a Windows-based application.</summary>
		// Token: 0x04001BAB RID: 7083
		WindowApplication
	}
}
