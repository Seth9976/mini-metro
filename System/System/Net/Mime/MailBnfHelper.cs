using System;

namespace System.Net.Mime
{
	// Token: 0x020005DE RID: 1502
	internal static class MailBnfHelper
	{
		// Token: 0x06002839 RID: 10297 RVA: 0x0009EDFC File Offset: 0x0009CFFC
		private static bool[] CreateCharactersAllowedInAtoms()
		{
			bool[] array = new bool[128];
			for (int i = 48; i <= 57; i++)
			{
				array[i] = true;
			}
			for (int j = 65; j <= 90; j++)
			{
				array[j] = true;
			}
			for (int k = 97; k <= 122; k++)
			{
				array[k] = true;
			}
			array[33] = true;
			array[35] = true;
			array[36] = true;
			array[37] = true;
			array[38] = true;
			array[39] = true;
			array[42] = true;
			array[43] = true;
			array[45] = true;
			array[47] = true;
			array[61] = true;
			array[63] = true;
			array[94] = true;
			array[95] = true;
			array[96] = true;
			array[123] = true;
			array[124] = true;
			array[125] = true;
			array[126] = true;
			return array;
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x0009EEAC File Offset: 0x0009D0AC
		private static bool[] CreateCharactersAllowedInQuotedStrings()
		{
			bool[] array = new bool[128];
			for (int i = 1; i <= 9; i++)
			{
				array[i] = true;
			}
			array[11] = true;
			array[12] = true;
			for (int j = 14; j <= 33; j++)
			{
				array[j] = true;
			}
			for (int k = 35; k <= 91; k++)
			{
				array[k] = true;
			}
			for (int l = 93; l <= 127; l++)
			{
				array[l] = true;
			}
			return array;
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0009EF1C File Offset: 0x0009D11C
		private static bool[] CreateCharactersAllowedInDomainLiterals()
		{
			bool[] array = new bool[128];
			for (int i = 1; i <= 8; i++)
			{
				array[i] = true;
			}
			array[11] = true;
			array[12] = true;
			for (int j = 14; j <= 31; j++)
			{
				array[j] = true;
			}
			for (int k = 33; k <= 90; k++)
			{
				array[k] = true;
			}
			for (int l = 94; l <= 127; l++)
			{
				array[l] = true;
			}
			return array;
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x0009EF8C File Offset: 0x0009D18C
		private static bool[] CreateCharactersAllowedInHeaderNames()
		{
			bool[] array = new bool[128];
			for (int i = 33; i <= 57; i++)
			{
				array[i] = true;
			}
			for (int j = 59; j <= 126; j++)
			{
				array[j] = true;
			}
			return array;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x0009EFCC File Offset: 0x0009D1CC
		private static bool[] CreateCharactersAllowedInTokens()
		{
			bool[] array = new bool[128];
			for (int i = 33; i <= 126; i++)
			{
				array[i] = true;
			}
			array[40] = false;
			array[41] = false;
			array[60] = false;
			array[62] = false;
			array[64] = false;
			array[44] = false;
			array[59] = false;
			array[58] = false;
			array[92] = false;
			array[34] = false;
			array[47] = false;
			array[91] = false;
			array[93] = false;
			array[63] = false;
			array[61] = false;
			return array;
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x0009F044 File Offset: 0x0009D244
		private static bool[] CreateCharactersAllowedInComments()
		{
			bool[] array = new bool[128];
			for (int i = 1; i <= 8; i++)
			{
				array[i] = true;
			}
			array[11] = true;
			array[12] = true;
			for (int j = 14; j <= 31; j++)
			{
				array[j] = true;
			}
			for (int k = 33; k <= 39; k++)
			{
				array[k] = true;
			}
			for (int l = 42; l <= 91; l++)
			{
				array[l] = true;
			}
			for (int m = 93; m <= 127; m++)
			{
				array[m] = true;
			}
			return array;
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x0009F0C9 File Offset: 0x0009D2C9
		internal static bool IsAllowedWhiteSpace(char c)
		{
			return c == MailBnfHelper.Tab || c == MailBnfHelper.Space || c == MailBnfHelper.CR || c == MailBnfHelper.LF;
		}

		// Token: 0x04001AAC RID: 6828
		internal static readonly bool[] Atext = MailBnfHelper.CreateCharactersAllowedInAtoms();

		// Token: 0x04001AAD RID: 6829
		internal static readonly bool[] Qtext = MailBnfHelper.CreateCharactersAllowedInQuotedStrings();

		// Token: 0x04001AAE RID: 6830
		internal static readonly bool[] Dtext = MailBnfHelper.CreateCharactersAllowedInDomainLiterals();

		// Token: 0x04001AAF RID: 6831
		internal static readonly bool[] Ftext = MailBnfHelper.CreateCharactersAllowedInHeaderNames();

		// Token: 0x04001AB0 RID: 6832
		internal static readonly bool[] Ttext = MailBnfHelper.CreateCharactersAllowedInTokens();

		// Token: 0x04001AB1 RID: 6833
		internal static readonly bool[] Ctext = MailBnfHelper.CreateCharactersAllowedInComments();

		// Token: 0x04001AB2 RID: 6834
		internal static readonly int Ascii7bitMaxValue = 127;

		// Token: 0x04001AB3 RID: 6835
		internal static readonly char Quote = '"';

		// Token: 0x04001AB4 RID: 6836
		internal static readonly char Space = ' ';

		// Token: 0x04001AB5 RID: 6837
		internal static readonly char Tab = '\t';

		// Token: 0x04001AB6 RID: 6838
		internal static readonly char CR = '\r';

		// Token: 0x04001AB7 RID: 6839
		internal static readonly char LF = '\n';

		// Token: 0x04001AB8 RID: 6840
		internal static readonly char StartComment = '(';

		// Token: 0x04001AB9 RID: 6841
		internal static readonly char EndComment = ')';

		// Token: 0x04001ABA RID: 6842
		internal static readonly char Backslash = '\\';

		// Token: 0x04001ABB RID: 6843
		internal static readonly char At = '@';

		// Token: 0x04001ABC RID: 6844
		internal static readonly char EndAngleBracket = '>';

		// Token: 0x04001ABD RID: 6845
		internal static readonly char StartAngleBracket = '<';

		// Token: 0x04001ABE RID: 6846
		internal static readonly char StartSquareBracket = '[';

		// Token: 0x04001ABF RID: 6847
		internal static readonly char EndSquareBracket = ']';

		// Token: 0x04001AC0 RID: 6848
		internal static readonly char Comma = ',';

		// Token: 0x04001AC1 RID: 6849
		internal static readonly char Dot = '.';

		// Token: 0x04001AC2 RID: 6850
		private static readonly char[] s_colonSeparator = new char[] { ':' };

		// Token: 0x04001AC3 RID: 6851
		private static string[] s_months = new string[]
		{
			null, "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep",
			"Oct", "Nov", "Dec"
		};
	}
}
