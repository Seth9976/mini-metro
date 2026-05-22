using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the extension element for simple content from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to derive simple types by extension. Such derivations are used to extend the simple type content of the element by adding attributes.</summary>
	// Token: 0x0200029F RID: 671
	public class XmlSchemaSimpleContentExtension : XmlSchemaContent
	{
		/// <summary>Gets or sets the name of a built-in data type or simple type from which this type is extended.</summary>
		/// <returns>The base type name.</returns>
		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x000A9356 File Offset: 0x000A7556
		// (set) Token: 0x06001EA6 RID: 7846 RVA: 0x000A935E File Offset: 0x000A755E
		[XmlAttribute("base")]
		public XmlQualifiedName BaseTypeName
		{
			get
			{
				return this.baseTypeName;
			}
			set
			{
				this.baseTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" />.</summary>
		/// <returns>The collection of attributes for the simpleType element.</returns>
		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x000A9377 File Offset: 0x000A7577
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		/// <summary>Gets or sets the XmlSchemaAnyAttribute to be used for the attribute value.</summary>
		/// <returns>The XmlSchemaAnyAttribute.Optional.</returns>
		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x000A937F File Offset: 0x000A757F
		// (set) Token: 0x06001EA9 RID: 7849 RVA: 0x000A9387 File Offset: 0x000A7587
		[XmlElement("anyAttribute")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			get
			{
				return this.anyAttribute;
			}
			set
			{
				this.anyAttribute = value;
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000A9390 File Offset: 0x000A7590
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this.attributes = newAttributes;
		}

		// Token: 0x04000D61 RID: 3425
		private XmlSchemaObjectCollection attributes = new XmlSchemaObjectCollection();

		// Token: 0x04000D62 RID: 3426
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000D63 RID: 3427
		private XmlQualifiedName baseTypeName = XmlQualifiedName.Empty;
	}
}
