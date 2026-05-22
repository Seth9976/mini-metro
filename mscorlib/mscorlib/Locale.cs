using System;

// Token: 0x0200002A RID: 42
internal sealed class Locale
{
	// Token: 0x0600004A RID: 74 RVA: 0x000025B1 File Offset: 0x000007B1
	public static string GetText(string msg)
	{
		return msg;
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000025B4 File Offset: 0x000007B4
	public static string GetText(string fmt, params object[] args)
	{
		return string.Format(fmt, args);
	}
}
