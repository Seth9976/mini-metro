using System;

namespace System.IO.MemoryMappedFiles
{
	/// <summary>Provides memory allocation options for memory-mapped files.</summary>
	// Token: 0x0200002D RID: 45
	[Flags]
	[Serializable]
	public enum MemoryMappedFileOptions
	{
		/// <summary>No memory allocation options are applied.</summary>
		// Token: 0x0400006C RID: 108
		None = 0,
		/// <summary>Memory allocation is delayed until a view is created with either the <see cref="M:System.IO.MemoryMappedFiles.MemoryMappedFile.CreateViewAccessor" /> or <see cref="M:System.IO.MemoryMappedFiles.MemoryMappedFile.CreateViewStream" /> method.</summary>
		// Token: 0x0400006D RID: 109
		DelayAllocatePages = 67108864
	}
}
