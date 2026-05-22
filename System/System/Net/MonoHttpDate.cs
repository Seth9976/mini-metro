using System;
using System.Globalization;

namespace System.Net
{
	// Token: 0x0200052C RID: 1324
	internal class MonoHttpDate
	{
		// Token: 0x06002385 RID: 9093 RVA: 0x0008E378 File Offset: 0x0008C578
		internal static DateTime Parse(string dateStr)
		{
			return DateTime.ParseExact(dateStr, MonoHttpDate.formats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces).ToLocalTime();
		}

		// Token: 0x04001667 RID: 5735
		private static readonly string rfc1123_date = "r";

		// Token: 0x04001668 RID: 5736
		private static readonly string rfc850_date = "dddd, dd-MMM-yy HH:mm:ss G\\MT";

		// Token: 0x04001669 RID: 5737
		private static readonly string asctime_date = "ddd MMM d HH:mm:ss yyyy";

		// Token: 0x0400166A RID: 5738
		private static readonly string[] formats = new string[]
		{
			MonoHttpDate.rfc1123_date,
			MonoHttpDate.rfc850_date,
			MonoHttpDate.asctime_date
		};
	}
}
