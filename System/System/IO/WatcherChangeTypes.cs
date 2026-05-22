using System;

namespace System.IO
{
	/// <summary>Changes that might occur to a file or directory.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003C4 RID: 964
	[Flags]
	public enum WatcherChangeTypes
	{
		/// <summary>The creation, deletion, change, or renaming of a file or folder.</summary>
		// Token: 0x04000E25 RID: 3621
		All = 15,
		/// <summary>The change of a file or folder. The types of changes include: changes to size, attributes, security settings, last write, and last access time.</summary>
		// Token: 0x04000E26 RID: 3622
		Changed = 4,
		/// <summary>The creation of a file or folder.</summary>
		// Token: 0x04000E27 RID: 3623
		Created = 1,
		/// <summary>The deletion of a file or folder.</summary>
		// Token: 0x04000E28 RID: 3624
		Deleted = 2,
		/// <summary>The renaming of a file or folder.</summary>
		// Token: 0x04000E29 RID: 3625
		Renamed = 8
	}
}
