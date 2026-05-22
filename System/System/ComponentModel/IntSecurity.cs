using System;
using System.IO;

namespace System.ComponentModel
{
	// Token: 0x02000339 RID: 825
	internal static class IntSecurity
	{
		// Token: 0x0600146E RID: 5230 RVA: 0x0004E5F9 File Offset: 0x0004C7F9
		public static string UnsafeGetFullPath(string fileName)
		{
			return Path.GetFullPath(fileName);
		}
	}
}
