using System;

namespace Microsoft.Win32
{
	/// <summary>Specifies which registry view to target on a 64-bit operating system.</summary>
	// Token: 0x02000083 RID: 131
	public enum RegistryView
	{
		/// <summary>The default view.</summary>
		// Token: 0x04000258 RID: 600
		Default,
		/// <summary>The 64-bit view.</summary>
		// Token: 0x04000259 RID: 601
		Registry64 = 256,
		/// <summary>The 32-bit view.</summary>
		// Token: 0x0400025A RID: 602
		Registry32 = 512
	}
}
