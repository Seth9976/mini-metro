using System;

namespace System.IO
{
	/// <summary>Defines constants for read, write, or read/write access to a file.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200077D RID: 1917
	[Flags]
	public enum FileAccess
	{
		/// <summary>Read access to the file. Data can be read from the file. Combine with Write for read/write access.</summary>
		// Token: 0x0400208D RID: 8333
		Read = 1,
		/// <summary>Write access to the file. Data can be written to the file. Combine with Read for read/write access.</summary>
		// Token: 0x0400208E RID: 8334
		Write = 2,
		/// <summary>Read and write access to the file. Data can be written to and read from the file.</summary>
		// Token: 0x0400208F RID: 8335
		ReadWrite = 3
	}
}
