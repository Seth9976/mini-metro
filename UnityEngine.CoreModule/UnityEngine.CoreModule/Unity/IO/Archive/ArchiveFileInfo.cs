using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.Archive
{
	// Token: 0x02000035 RID: 53
	[NativeHeader("Runtime/VirtualFileSystem/ArchiveFileSystem/ArchiveFileHandle.h")]
	[RequiredByNativeCode]
	public struct ArchiveFileInfo
	{
		// Token: 0x040000AD RID: 173
		public string Filename;

		// Token: 0x040000AE RID: 174
		public ulong FileSize;
	}
}
