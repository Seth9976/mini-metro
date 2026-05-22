using System;
using System.Globalization;

namespace System.Xml.XmlConfiguration
{
	// Token: 0x020001A8 RID: 424
	internal static class XmlConfigurationString
	{
		// Token: 0x0400089B RID: 2203
		internal static string XmlReaderSectionPath = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", "system.xml", "xmlReader");

		// Token: 0x0400089C RID: 2204
		internal static string XsltSectionPath = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", "system.xml", "xslt");
	}
}
