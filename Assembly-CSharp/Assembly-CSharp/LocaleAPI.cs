using System;

// Token: 0x020002D4 RID: 724
public class LocaleAPI
{
	// Token: 0x06001E9D RID: 7837 RVA: 0x0000F230 File Offset: 0x0000D430
	public static int GetLocaleCount()
	{
		return 1;
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x000CC715 File Offset: 0x000CA915
	public static string GetLocale(int localeIndex)
	{
		return "en_US";
	}
}
