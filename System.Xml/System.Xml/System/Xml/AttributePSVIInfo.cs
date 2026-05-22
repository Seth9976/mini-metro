using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000082 RID: 130
	internal class AttributePSVIInfo
	{
		// Token: 0x0600075B RID: 1883 RVA: 0x00022897 File Offset: 0x00020A97
		internal AttributePSVIInfo()
		{
			this.attributeSchemaInfo = new XmlSchemaInfo();
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000228AA File Offset: 0x00020AAA
		internal void Reset()
		{
			this.typedAttributeValue = null;
			this.localName = string.Empty;
			this.namespaceUri = string.Empty;
			this.attributeSchemaInfo.Clear();
		}

		// Token: 0x04000362 RID: 866
		internal string localName;

		// Token: 0x04000363 RID: 867
		internal string namespaceUri;

		// Token: 0x04000364 RID: 868
		internal object typedAttributeValue;

		// Token: 0x04000365 RID: 869
		internal XmlSchemaInfo attributeSchemaInfo;
	}
}
