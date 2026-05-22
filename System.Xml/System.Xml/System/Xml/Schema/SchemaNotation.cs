using System;

namespace System.Xml.Schema
{
	// Token: 0x02000240 RID: 576
	internal sealed class SchemaNotation
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x0009AFCC File Offset: 0x000991CC
		internal SchemaNotation(XmlQualifiedName name)
		{
			this.name = name;
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x0009AFDB File Offset: 0x000991DB
		internal XmlQualifiedName Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x0009AFE3 File Offset: 0x000991E3
		// (set) Token: 0x06001B32 RID: 6962 RVA: 0x0009AFEB File Offset: 0x000991EB
		internal string SystemLiteral
		{
			get
			{
				return this.systemLiteral;
			}
			set
			{
				this.systemLiteral = value;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x0009AFF4 File Offset: 0x000991F4
		// (set) Token: 0x06001B34 RID: 6964 RVA: 0x0009AFFC File Offset: 0x000991FC
		internal string Pubid
		{
			get
			{
				return this.pubid;
			}
			set
			{
				this.pubid = value;
			}
		}

		// Token: 0x04000BB6 RID: 2998
		private XmlQualifiedName name;

		// Token: 0x04000BB7 RID: 2999
		private string systemLiteral;

		// Token: 0x04000BB8 RID: 3000
		private string pubid;
	}
}
