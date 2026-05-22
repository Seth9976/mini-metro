using System;
using System.Globalization;

// Token: 0x0200002B RID: 43
internal static class SR
{
	// Token: 0x0600004C RID: 76 RVA: 0x000025BD File Offset: 0x000007BD
	internal static string GetString(string name, params object[] args)
	{
		return SR.GetString(CultureInfo.InvariantCulture, name, args);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000025CB File Offset: 0x000007CB
	internal static string GetString(CultureInfo culture, string name, params object[] args)
	{
		return string.Format(culture, name, args);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000025B1 File Offset: 0x000007B1
	internal static string GetString(string name)
	{
		return name;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000025D5 File Offset: 0x000007D5
	internal static string Format(string resourceFormat, params object[] args)
	{
		if (args != null)
		{
			return string.Format(CultureInfo.InvariantCulture, resourceFormat, args);
		}
		return resourceFormat;
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000025E8 File Offset: 0x000007E8
	internal static string Format(string resourceFormat, object p1)
	{
		return string.Format(CultureInfo.InvariantCulture, resourceFormat, p1);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000025F6 File Offset: 0x000007F6
	internal static string Format(string resourceFormat, object p1, object p2)
	{
		return string.Format(CultureInfo.InvariantCulture, resourceFormat, p1, p2);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00002605 File Offset: 0x00000805
	internal static string Format(string resourceFormat, object p1, object p2, object p3)
	{
		return string.Format(CultureInfo.InvariantCulture, resourceFormat, p1, p2, p3);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000025B1 File Offset: 0x000007B1
	internal static string GetResourceString(string str)
	{
		return str;
	}
}
