using System;

namespace System.IO
{
	/// <summary>Provides attributes for files and directories.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020007A0 RID: 1952
	[Flags]
	public enum FileAttributes
	{
		/// <summary>The file is read-only.</summary>
		// Token: 0x0400210F RID: 8463
		ReadOnly = 1,
		/// <summary>The file is hidden, and thus is not included in an ordinary directory listing.</summary>
		// Token: 0x04002110 RID: 8464
		Hidden = 2,
		/// <summary>The file is a system file. That is, the file is part of the operating system or is used exclusively by the operating system.</summary>
		// Token: 0x04002111 RID: 8465
		System = 4,
		/// <summary>The file is a directory.</summary>
		// Token: 0x04002112 RID: 8466
		Directory = 16,
		/// <summary>The file is a candidate for backup or removal. </summary>
		// Token: 0x04002113 RID: 8467
		Archive = 32,
		/// <summary>Reserved for future use.</summary>
		// Token: 0x04002114 RID: 8468
		Device = 64,
		/// <summary>The file is a standard file that has no special attributes. This attribute is valid only if it is used alone.</summary>
		// Token: 0x04002115 RID: 8469
		Normal = 128,
		/// <summary>The file is temporary. A temporary file contains data that is needed while an application is executing but is not needed after the application is finished. File systems try to keep all the data in memory for quicker access rather than flushing the data back to mass storage. A temporary file should be deleted by the application as soon as it is no longer needed.</summary>
		// Token: 0x04002116 RID: 8470
		Temporary = 256,
		/// <summary>The file is a sparse file. Sparse files are typically large files whose data consists of mostly zeros.</summary>
		// Token: 0x04002117 RID: 8471
		SparseFile = 512,
		/// <summary>The file contains a reparse point, which is a block of user-defined data associated with a file or a directory.</summary>
		// Token: 0x04002118 RID: 8472
		ReparsePoint = 1024,
		/// <summary>The file is compressed.</summary>
		// Token: 0x04002119 RID: 8473
		Compressed = 2048,
		/// <summary>The file is offline. The data of the file is not immediately available.</summary>
		// Token: 0x0400211A RID: 8474
		Offline = 4096,
		/// <summary>The file will not be indexed by the operating system's content indexing service.</summary>
		// Token: 0x0400211B RID: 8475
		NotContentIndexed = 8192,
		/// <summary>The file or directory is encrypted. For a file, this means that all data in the file is encrypted. For a directory, this means that encryption is the default for newly created files and directories.</summary>
		// Token: 0x0400211C RID: 8476
		Encrypted = 16384,
		/// <summary>The file or directory includes data integrity support. When this value is applied to a file, all data streams in the file have integrity support. When this value is applied to a directory, all new files and subdirectories within that directory, by default, include integrity support.</summary>
		// Token: 0x0400211D RID: 8477
		IntegrityStream = 32768,
		/// <summary>The file or directory is excluded from the data integrity scan. When this value is applied to a directory, by default, all new files and subdirectories within that directory are excluded from data integrity.</summary>
		// Token: 0x0400211E RID: 8478
		NoScrubData = 131072
	}
}
