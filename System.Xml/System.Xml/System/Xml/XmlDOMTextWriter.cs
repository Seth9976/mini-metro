using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000092 RID: 146
	internal class XmlDOMTextWriter : XmlTextWriter
	{
		// Token: 0x060008BE RID: 2238 RVA: 0x00027CF7 File Offset: 0x00025EF7
		public XmlDOMTextWriter(TextWriter w)
			: base(w)
		{
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00027D00 File Offset: 0x00025F00
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00027D22 File Offset: 0x00025F22
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}
	}
}
