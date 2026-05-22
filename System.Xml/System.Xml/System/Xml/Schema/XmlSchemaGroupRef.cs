using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the group element with ref attribute from the XML Schema as specified by the World Wide Web Consortium (W3C). This class is used within complex types that reference a group defined at the schema level.</summary>
	// Token: 0x02000285 RID: 645
	public class XmlSchemaGroupRef : XmlSchemaParticle
	{
		/// <summary>Gets or sets the name of a group defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of a group defined in this schema.</returns>
		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x000A6911 File Offset: 0x000A4B11
		// (set) Token: 0x06001DD0 RID: 7632 RVA: 0x000A6919 File Offset: 0x000A4B19
		[XmlAttribute("ref")]
		public XmlQualifiedName RefName
		{
			get
			{
				return this.refName;
			}
			set
			{
				this.refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x000A6932 File Offset: 0x000A4B32
		internal void SetParticle(XmlSchemaGroupBase value)
		{
			this.particle = value;
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x000A693B File Offset: 0x000A4B3B
		// (set) Token: 0x06001DD3 RID: 7635 RVA: 0x000A6943 File Offset: 0x000A4B43
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			get
			{
				return this.refined;
			}
			set
			{
				this.refined = value;
			}
		}

		// Token: 0x04000D0E RID: 3342
		private XmlQualifiedName refName = XmlQualifiedName.Empty;

		// Token: 0x04000D0F RID: 3343
		private XmlSchemaGroupBase particle;

		// Token: 0x04000D10 RID: 3344
		private XmlSchemaGroup refined;
	}
}
