using System;
using System.Globalization;

namespace System.Net
{
	// Token: 0x0200047C RID: 1148
	internal class HttpProtocolUtils
	{
		// Token: 0x06001D7E RID: 7550 RVA: 0x000027B1 File Offset: 0x000009B1
		private HttpProtocolUtils()
		{
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x000759BC File Offset: 0x00073BBC
		internal static DateTime string2date(string S)
		{
			DateTime dateTime;
			if (HttpDateParse.ParseHttpDate(S, out dateTime))
			{
				return dateTime;
			}
			throw new ProtocolViolationException(SR.GetString("The value of the date string in the header is invalid."));
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x000759E4 File Offset: 0x00073BE4
		internal static string date2string(DateTime D)
		{
			DateTimeFormatInfo dateTimeFormatInfo = new DateTimeFormatInfo();
			return D.ToUniversalTime().ToString("R", dateTimeFormatInfo);
		}
	}
}
