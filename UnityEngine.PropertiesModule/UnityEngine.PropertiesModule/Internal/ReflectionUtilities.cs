using System;
using System.Reflection;

namespace Unity.Properties.Internal
{
	// Token: 0x02000069 RID: 105
	internal static class ReflectionUtilities
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00004B28 File Offset: 0x00002D28
		public static string SanitizeMemberName(MemberInfo info)
		{
			return info.Name.Replace(".", "_").Replace("<", "_").Replace(">", "_")
				.Replace("+", "_");
		}
	}
}
