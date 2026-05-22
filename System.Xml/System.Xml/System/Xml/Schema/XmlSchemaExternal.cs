using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>An abstract class. Provides information about the included schema.</summary>
	// Token: 0x02000272 RID: 626
	public abstract class XmlSchemaExternal : XmlSchemaObject
	{
		/// <summary>Gets or sets the Uniform Resource Identifier (URI) location for the schema, which tells the schema processor where the schema physically resides.</summary>
		/// <returns>The URI location for the schema.Optional for imported schemas.</returns>
		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x000A66C0 File Offset: 0x000A48C0
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x000A66C8 File Offset: 0x000A48C8
		[XmlAttribute("schemaLocation", DataType = "anyURI")]
		public string SchemaLocation
		{
			get
			{
				return this.location;
			}
			set
			{
				this.location = value;
			}
		}

		/// <summary>Gets or sets the XmlSchema for the referenced schema.</summary>
		/// <returns>The XmlSchema for the referenced schema.</returns>
		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x000A66D1 File Offset: 0x000A48D1
		// (set) Token: 0x06001D9C RID: 7580 RVA: 0x000A66D9 File Offset: 0x000A48D9
		[XmlIgnore]
		public XmlSchema Schema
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

		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is String.Empty.Optional.</returns>
		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x000A66E2 File Offset: 0x000A48E2
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x000A66EA File Offset: 0x000A48EA
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x000A66F3 File Offset: 0x000A48F3
		// (set) Token: 0x06001DA0 RID: 7584 RVA: 0x000A66FB File Offset: 0x000A48FB
		[XmlIgnore]
		internal Uri BaseUri
		{
			get
			{
				return this.baseUri;
			}
			set
			{
				this.baseUri = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x000A6704 File Offset: 0x000A4904
		// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x000A670C File Offset: 0x000A490C
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x000A6715 File Offset: 0x000A4915
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x000A671E File Offset: 0x000A491E
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x000A6726 File Offset: 0x000A4926
		internal Compositor Compositor
		{
			get
			{
				return this.compositor;
			}
			set
			{
				this.compositor = value;
			}
		}

		// Token: 0x04000CED RID: 3309
		private string location;

		// Token: 0x04000CEE RID: 3310
		private Uri baseUri;

		// Token: 0x04000CEF RID: 3311
		private XmlSchema schema;

		// Token: 0x04000CF0 RID: 3312
		private string id;

		// Token: 0x04000CF1 RID: 3313
		private XmlAttribute[] moreAttributes;

		// Token: 0x04000CF2 RID: 3314
		private Compositor compositor;
	}
}
