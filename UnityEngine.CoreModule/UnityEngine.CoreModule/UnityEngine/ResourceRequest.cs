using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000F6 RID: 246
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class ResourceRequest : AsyncOperation
	{
		// Token: 0x0400048F RID: 1167
		internal string m_Path;

		// Token: 0x04000490 RID: 1168
		internal Type m_Type;
	}
}
