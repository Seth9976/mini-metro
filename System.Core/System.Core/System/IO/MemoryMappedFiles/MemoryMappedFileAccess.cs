using System;

namespace System.IO.MemoryMappedFiles
{
	/// <summary>Specifies access capabilities and restrictions for a memory-mapped file or view. </summary>
	// Token: 0x0200002C RID: 44
	[Serializable]
	public enum MemoryMappedFileAccess
	{
		/// <summary>Read and write access to the file.</summary>
		// Token: 0x04000065 RID: 101
		ReadWrite,
		/// <summary>Read-only access to the file.</summary>
		// Token: 0x04000066 RID: 102
		Read,
		/// <summary>Write-only access to file.</summary>
		// Token: 0x04000067 RID: 103
		Write,
		/// <summary>Read and write access to the file, with the restriction that any write operations will not be seen by other processes. </summary>
		// Token: 0x04000068 RID: 104
		CopyOnWrite,
		/// <summary>Read access to the file that can store and run executable code.</summary>
		// Token: 0x04000069 RID: 105
		ReadExecute,
		/// <summary>Read and write access to the file that can can store and run executable code.</summary>
		// Token: 0x0400006A RID: 106
		ReadWriteExecute
	}
}
