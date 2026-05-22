using System;

namespace System.Xml.Schema
{
	// Token: 0x02000262 RID: 610
	internal sealed class XmlSchemaCollectionNode
	{
		// Token: 0x1700074C RID: 1868
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x000A4FF9 File Offset: 0x000A31F9
		internal string NamespaceURI
		{
			set
			{
				this.namespaceUri = value;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000A5002 File Offset: 0x000A3202
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x000A500A File Offset: 0x000A320A
		internal SchemaInfo SchemaInfo
		{
			get
			{
				return this.schemaInfo;
			}
			set
			{
				this.schemaInfo = value;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x000A5013 File Offset: 0x000A3213
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x000A501B File Offset: 0x000A321B
		internal XmlSchema Schema
		{
			get
			{
				return this.schema;
			}
			set
			{
				this.schema = value;
			}
		}

		// Token: 0x04000C9C RID: 3228
		private string namespaceUri;

		// Token: 0x04000C9D RID: 3229
		private SchemaInfo schemaInfo;

		// Token: 0x04000C9E RID: 3230
		private XmlSchema schema;
	}
}
