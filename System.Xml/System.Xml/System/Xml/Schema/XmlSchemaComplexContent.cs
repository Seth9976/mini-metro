using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the complexContent element from XML Schema as specified by the World Wide Web Consortium (W3C). This class represents the complex content model for complex types. It contains extensions or restrictions on a complex type that has either only elements or mixed content.</summary>
	// Token: 0x02000265 RID: 613
	public class XmlSchemaComplexContent : XmlSchemaContentModel
	{
		/// <summary>Gets or sets information that determines if the type has a mixed content model.</summary>
		/// <returns>If this property is true, character data is allowed to appear between the child elements of the complex type (mixed content model). The default is false.Optional.</returns>
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x000A50AE File Offset: 0x000A32AE
		// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x000A50B6 File Offset: 0x000A32B6
		[XmlAttribute("mixed")]
		public bool IsMixed
		{
			get
			{
				return this.isMixed;
			}
			set
			{
				this.isMixed = value;
				this.hasMixedAttribute = true;
			}
		}

		/// <summary>Gets or sets the content.</summary>
		/// <returns>One of either the <see cref="T:System.Xml.Schema.XmlSchemaComplexContentRestriction" /> or <see cref="T:System.Xml.Schema.XmlSchemaComplexContentExtension" /> classes.</returns>
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000A50C6 File Offset: 0x000A32C6
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x000A50CE File Offset: 0x000A32CE
		[XmlElement("restriction", typeof(XmlSchemaComplexContentRestriction))]
		[XmlElement("extension", typeof(XmlSchemaComplexContentExtension))]
		public override XmlSchemaContent Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.content = value;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x000A50D7 File Offset: 0x000A32D7
		[XmlIgnore]
		internal bool HasMixedAttribute
		{
			get
			{
				return this.hasMixedAttribute;
			}
		}

		// Token: 0x04000CA1 RID: 3233
		private XmlSchemaContent content;

		// Token: 0x04000CA2 RID: 3234
		private bool isMixed;

		// Token: 0x04000CA3 RID: 3235
		private bool hasMixedAttribute;
	}
}
