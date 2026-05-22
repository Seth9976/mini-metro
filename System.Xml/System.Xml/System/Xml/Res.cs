using System;

namespace System.Xml
{
	// Token: 0x020000E1 RID: 225
	internal static class Res
	{
		// Token: 0x06000C39 RID: 3129 RVA: 0x00022DBB File Offset: 0x00020FBB
		public static string GetString(string name)
		{
			return name;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00037482 File Offset: 0x00035682
		public static string GetString(string name, params object[] args)
		{
			if (args == null)
			{
				return name;
			}
			return SR.GetString(name, args);
		}
	}
}
