using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000190 RID: 400
	internal readonly struct RegexPrefix
	{
		// Token: 0x06000960 RID: 2400 RVA: 0x0002EEE0 File Offset: 0x0002D0E0
		internal RegexPrefix(string prefix, bool ci)
		{
			this.Prefix = prefix;
			this.CaseInsensitive = ci;
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0002EEF0 File Offset: 0x0002D0F0
		internal bool CaseInsensitive { get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0002EEF8 File Offset: 0x0002D0F8
		internal static RegexPrefix Empty { get; } = new RegexPrefix(string.Empty, false);

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0002EEFF File Offset: 0x0002D0FF
		internal string Prefix { get; }
	}
}
