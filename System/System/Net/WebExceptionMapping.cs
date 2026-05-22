using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x0200048C RID: 1164
	internal static class WebExceptionMapping
	{
		// Token: 0x06001DC1 RID: 7617 RVA: 0x000763FC File Offset: 0x000745FC
		internal static string GetWebStatusString(WebExceptionStatus status)
		{
			int num = (int)status;
			if (num >= WebExceptionMapping.s_Mapping.Length || num < 0)
			{
				throw new InternalException();
			}
			string text = Volatile.Read<string>(ref WebExceptionMapping.s_Mapping[num]);
			if (text == null)
			{
				text = "net_webstatus_" + status.ToString();
				Volatile.Write<string>(ref WebExceptionMapping.s_Mapping[num], text);
			}
			return text;
		}

		// Token: 0x040012F5 RID: 4853
		private static readonly string[] s_Mapping = new string[21];
	}
}
