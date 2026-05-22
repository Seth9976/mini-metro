using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000009 RID: 9
	internal class ConfigurationXmlDocument : XmlDocument
	{
		// Token: 0x0600001E RID: 30 RVA: 0x000021B8 File Offset: 0x000003B8
		public override XmlElement CreateElement(string prefix, string localName, string namespaceURI)
		{
			if (namespaceURI == "http://schemas.microsoft.com/.NetConfiguration/v2.0")
			{
				return base.CreateElement(string.Empty, localName, string.Empty);
			}
			return base.CreateElement(prefix, localName, namespaceURI);
		}
	}
}
