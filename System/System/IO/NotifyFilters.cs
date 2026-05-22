using System;

namespace System.IO
{
	/// <summary>Specifies changes to watch for in a file or folder.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003BF RID: 959
	[Flags]
	public enum NotifyFilters
	{
		/// <summary>The attributes of the file or folder.</summary>
		// Token: 0x04000E0C RID: 3596
		Attributes = 4,
		/// <summary>The time the file or folder was created.</summary>
		// Token: 0x04000E0D RID: 3597
		CreationTime = 64,
		/// <summary>The name of the directory.</summary>
		// Token: 0x04000E0E RID: 3598
		DirectoryName = 2,
		/// <summary>The name of the file.</summary>
		// Token: 0x04000E0F RID: 3599
		FileName = 1,
		/// <summary>The date the file or folder was last opened.</summary>
		// Token: 0x04000E10 RID: 3600
		LastAccess = 32,
		/// <summary>The date the file or folder last had anything written to it.</summary>
		// Token: 0x04000E11 RID: 3601
		LastWrite = 16,
		/// <summary>The security settings of the file or folder.</summary>
		// Token: 0x04000E12 RID: 3602
		Security = 256,
		/// <summary>The size of the file or folder.</summary>
		// Token: 0x04000E13 RID: 3603
		Size = 8
	}
}
