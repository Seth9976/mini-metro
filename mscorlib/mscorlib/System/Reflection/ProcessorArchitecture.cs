using System;

namespace System.Reflection
{
	/// <summary>Identifies the processor and bits-per-word of the platform targeted by an executable.</summary>
	// Token: 0x0200060D RID: 1549
	public enum ProcessorArchitecture
	{
		/// <summary>An unknown or unspecified combination of processor and bits-per-word.</summary>
		// Token: 0x04001843 RID: 6211
		None,
		/// <summary>Neutral with respect to processor and bits-per-word.</summary>
		// Token: 0x04001844 RID: 6212
		MSIL,
		/// <summary>A 32-bit Intel processor, either native or in the Windows on Windows environment on a 64-bit platform (WOW64).</summary>
		// Token: 0x04001845 RID: 6213
		X86,
		/// <summary>A 64-bit Intel processor only.</summary>
		// Token: 0x04001846 RID: 6214
		IA64,
		/// <summary>A 64-bit AMD processor only.</summary>
		// Token: 0x04001847 RID: 6215
		Amd64,
		/// <summary>An ARM processor.</summary>
		// Token: 0x04001848 RID: 6216
		Arm
	}
}
