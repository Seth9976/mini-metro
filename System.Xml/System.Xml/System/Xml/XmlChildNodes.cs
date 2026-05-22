using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200008C RID: 140
	internal class XmlChildNodes : XmlNodeList
	{
		// Token: 0x06000823 RID: 2083 RVA: 0x000263AB File Offset: 0x000245AB
		public XmlChildNodes(XmlNode container)
		{
			this.container = container;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x000263BC File Offset: 0x000245BC
		public override XmlNode Item(int i)
		{
			if (i < 0)
			{
				return null;
			}
			XmlNode xmlNode = this.container.FirstChild;
			while (xmlNode != null)
			{
				if (i == 0)
				{
					return xmlNode;
				}
				xmlNode = xmlNode.NextSibling;
				i--;
			}
			return null;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x000263F4 File Offset: 0x000245F4
		public override int Count
		{
			get
			{
				int num = 0;
				for (XmlNode xmlNode = this.container.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00026420 File Offset: 0x00024620
		public override IEnumerator GetEnumerator()
		{
			if (this.container.FirstChild == null)
			{
				return XmlDocument.EmptyEnumerator;
			}
			return new XmlChildEnumerator(this.container);
		}

		// Token: 0x040003A9 RID: 937
		private XmlNode container;
	}
}
