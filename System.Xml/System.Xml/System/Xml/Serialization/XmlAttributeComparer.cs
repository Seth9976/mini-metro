using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x0200012A RID: 298
	internal class XmlAttributeComparer : IComparer
	{
		// Token: 0x06000EF1 RID: 3825 RVA: 0x0004130C File Offset: 0x0003F50C
		public int Compare(object o1, object o2)
		{
			XmlAttribute xmlAttribute = (XmlAttribute)o1;
			XmlAttribute xmlAttribute2 = (XmlAttribute)o2;
			int num = string.Compare(xmlAttribute.NamespaceURI, xmlAttribute2.NamespaceURI, StringComparison.Ordinal);
			if (num == 0)
			{
				return string.Compare(xmlAttribute.Name, xmlAttribute2.Name, StringComparison.Ordinal);
			}
			return num;
		}
	}
}
