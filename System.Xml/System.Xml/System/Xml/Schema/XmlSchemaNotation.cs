using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the notation element from XML Schema as specified by the World Wide Web Consortium (W3C). An XML Schema notation declaration is a reconstruction of XML 1.0 NOTATION declarations. The purpose of notations is to describe the format of non-XML data within an XML document.</summary>
	// Token: 0x0200028E RID: 654
	public class XmlSchemaNotation : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the notation.</summary>
		/// <returns>The name of the notation.</returns>
		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x000A6BD5 File Offset: 0x000A4DD5
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x000A6BDD File Offset: 0x000A4DDD
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets the public identifier.</summary>
		/// <returns>The public identifier. The value must be a valid Uniform Resource Identifier (URI).</returns>
		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000A6BE6 File Offset: 0x000A4DE6
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x000A6BEE File Offset: 0x000A4DEE
		[XmlAttribute("public")]
		public string Public
		{
			get
			{
				return this.publicId;
			}
			set
			{
				this.publicId = value;
			}
		}

		/// <summary>Gets or sets the system identifier.</summary>
		/// <returns>The system identifier. The value must be a valid URI.</returns>
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000A6BF7 File Offset: 0x000A4DF7
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x000A6BFF File Offset: 0x000A4DFF
		[XmlAttribute("system")]
		public string System
		{
			get
			{
				return this.systemId;
			}
			set
			{
				this.systemId = value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000A6C08 File Offset: 0x000A4E08
		// (set) Token: 0x06001E0B RID: 7691 RVA: 0x000A6C10 File Offset: 0x000A4E10
		[XmlIgnore]
		internal XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
			set
			{
				this.qname = value;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x000A6C19 File Offset: 0x000A4E19
		// (set) Token: 0x06001E0D RID: 7693 RVA: 0x000A6C21 File Offset: 0x000A4E21
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x04000D23 RID: 3363
		private string name;

		// Token: 0x04000D24 RID: 3364
		private string publicId;

		// Token: 0x04000D25 RID: 3365
		private string systemId;

		// Token: 0x04000D26 RID: 3366
		private XmlQualifiedName qname = XmlQualifiedName.Empty;
	}
}
