using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x0200012C RID: 300
	internal class QNameComparer : IComparer
	{
		// Token: 0x06000EF5 RID: 3829 RVA: 0x000413AC File Offset: 0x0003F5AC
		public int Compare(object o1, object o2)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)o1;
			XmlQualifiedName xmlQualifiedName2 = (XmlQualifiedName)o2;
			int num = string.Compare(xmlQualifiedName.Namespace, xmlQualifiedName2.Namespace, StringComparison.Ordinal);
			if (num == 0)
			{
				return string.Compare(xmlQualifiedName.Name, xmlQualifiedName2.Name, StringComparison.Ordinal);
			}
			return num;
		}
	}
}
