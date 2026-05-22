using System;
using System.Net.Mime;

namespace System.Net.Mail
{
	// Token: 0x020005E6 RID: 1510
	internal static class QuotedPairReader
	{
		// Token: 0x0600285F RID: 10335 RVA: 0x0009F88C File Offset: 0x0009DA8C
		internal static int CountQuotedChars(string data, int index, bool permitUnicodeEscaping)
		{
			if (index <= 0 || data[index - 1] != MailBnfHelper.Backslash)
			{
				return 0;
			}
			int num = QuotedPairReader.CountBackslashes(data, index - 1);
			if (num % 2 == 0)
			{
				return 0;
			}
			if (!permitUnicodeEscaping && (int)data[index] > MailBnfHelper.Ascii7bitMaxValue)
			{
				throw new FormatException(SR.Format("An invalid character was found in the mail header: '{0}'.", data[index]));
			}
			return num + 1;
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x0009F8F0 File Offset: 0x0009DAF0
		private static int CountBackslashes(string data, int index)
		{
			int num = 0;
			do
			{
				num++;
				index--;
			}
			while (index >= 0 && data[index] == MailBnfHelper.Backslash);
			return num;
		}
	}
}
