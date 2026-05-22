using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the attribute element from the XML Schema as specified by the World Wide Web Consortium (W3C). Attributes provide additional information for other document elements. The attribute tag is nested between the tags of a document's element for the schema. The XML document displays attributes as named items in the opening tag of an element.</summary>
	// Token: 0x0200025D RID: 605
	public class XmlSchemaAttribute : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the default value for the attribute.</summary>
		/// <returns>The default value for the attribute. The default is a null reference.Optional.</returns>
		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x000A4A4F File Offset: 0x000A2C4F
		// (set) Token: 0x06001C90 RID: 7312 RVA: 0x000A4A57 File Offset: 0x000A2C57
		[DefaultValue(null)]
		[XmlAttribute("default")]
		public string DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
			set
			{
				this.defaultValue = value;
			}
		}

		/// <summary>Gets or sets the fixed value for the attribute.</summary>
		/// <returns>The fixed value for the attribute. The default is null.Optional.</returns>
		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x000A4A60 File Offset: 0x000A2C60
		// (set) Token: 0x06001C92 RID: 7314 RVA: 0x000A4A68 File Offset: 0x000A2C68
		[XmlAttribute("fixed")]
		[DefaultValue(null)]
		public string FixedValue
		{
			get
			{
				return this.fixedValue;
			}
			set
			{
				this.fixedValue = value;
			}
		}

		/// <summary>Gets or sets the form for the attribute.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaForm" /> values. The default is the value of the <see cref="P:System.Xml.Schema.XmlSchema.AttributeFormDefault" /> of the schema element containing the attribute.Optional.</returns>
		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001C93 RID: 7315 RVA: 0x000A4A71 File Offset: 0x000A2C71
		// (set) Token: 0x06001C94 RID: 7316 RVA: 0x000A4A79 File Offset: 0x000A2C79
		[DefaultValue(XmlSchemaForm.None)]
		[XmlAttribute("form")]
		public XmlSchemaForm Form
		{
			get
			{
				return this.form;
			}
			set
			{
				this.form = value;
			}
		}

		/// <summary>Gets or sets the name of the attribute.</summary>
		/// <returns>The name of the attribute.</returns>
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001C95 RID: 7317 RVA: 0x000A4A82 File Offset: 0x000A2C82
		// (set) Token: 0x06001C96 RID: 7318 RVA: 0x000A4A8A File Offset: 0x000A2C8A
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

		/// <summary>Gets or sets the name of an attribute declared in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of the attribute declared.</returns>
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001C97 RID: 7319 RVA: 0x000A4A93 File Offset: 0x000A2C93
		// (set) Token: 0x06001C98 RID: 7320 RVA: 0x000A4A9B File Offset: 0x000A2C9B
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

		/// <summary>Gets or sets the name of the simple type defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of the simple type.</returns>
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x000A4AB4 File Offset: 0x000A2CB4
		// (set) Token: 0x06001C9A RID: 7322 RVA: 0x000A4ABC File Offset: 0x000A2CBC
		[XmlAttribute("type")]
		public XmlQualifiedName SchemaTypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets or sets the attribute type to a simple type.</summary>
		/// <returns>The simple type defined in this schema.</returns>
		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001C9B RID: 7323 RVA: 0x000A4AD5 File Offset: 0x000A2CD5
		// (set) Token: 0x06001C9C RID: 7324 RVA: 0x000A4ADD File Offset: 0x000A2CDD
		[XmlElement("simpleType")]
		public XmlSchemaSimpleType SchemaType
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets information about how the attribute is used.</summary>
		/// <returns>One of the following values: None, Prohibited, Optional, or Required. The default is Optional.Optional.</returns>
		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001C9D RID: 7325 RVA: 0x000A4AE6 File Offset: 0x000A2CE6
		// (set) Token: 0x06001C9E RID: 7326 RVA: 0x000A4AEE File Offset: 0x000A2CEE
		[DefaultValue(XmlSchemaUse.None)]
		[XmlAttribute("use")]
		public XmlSchemaUse Use
		{
			get
			{
				return this.use;
			}
			set
			{
				this.use = value;
			}
		}

		/// <summary>Gets the qualified name for the attribute.</summary>
		/// <returns>The post-compilation value of the QualifiedName property.</returns>
		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x000A4AF7 File Offset: 0x000A2CF7
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qualifiedName;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object representing the type of the attribute based on the <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaTypeName" /> of the attribute.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object.</returns>
		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x000A4AFF File Offset: 0x000A2CFF
		[XmlIgnore]
		public XmlSchemaSimpleType AttributeSchemaType
		{
			get
			{
				return this.attributeType;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x000A4B07 File Offset: 0x000A2D07
		[XmlIgnore]
		internal XmlSchemaDatatype Datatype
		{
			get
			{
				if (this.attributeType != null)
				{
					return this.attributeType.Datatype;
				}
				return null;
			}
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000A4B1E File Offset: 0x000A2D1E
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qualifiedName = value;
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x000A4B27 File Offset: 0x000A2D27
		internal void SetAttributeType(XmlSchemaSimpleType value)
		{
			this.attributeType = value;
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x000A4B30 File Offset: 0x000A2D30
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x000A4B38 File Offset: 0x000A2D38
		internal SchemaAttDef AttDef
		{
			get
			{
				return this.attDef;
			}
			set
			{
				this.attDef = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x000A4B41 File Offset: 0x000A2D41
		internal bool HasDefault
		{
			get
			{
				return this.defaultValue != null;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x000A4B4C File Offset: 0x000A2D4C
		// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x000A4B54 File Offset: 0x000A2D54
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

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000A4B5D File Offset: 0x000A2D5D
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)base.MemberwiseClone();
			xmlSchemaAttribute.refName = this.refName.Clone();
			xmlSchemaAttribute.typeName = this.typeName.Clone();
			xmlSchemaAttribute.qualifiedName = this.qualifiedName.Clone();
			return xmlSchemaAttribute;
		}

		// Token: 0x04000C7F RID: 3199
		private string defaultValue;

		// Token: 0x04000C80 RID: 3200
		private string fixedValue;

		// Token: 0x04000C81 RID: 3201
		private string name;

		// Token: 0x04000C82 RID: 3202
		private XmlSchemaForm form;

		// Token: 0x04000C83 RID: 3203
		private XmlSchemaUse use;

		// Token: 0x04000C84 RID: 3204
		private XmlQualifiedName refName = XmlQualifiedName.Empty;

		// Token: 0x04000C85 RID: 3205
		private XmlQualifiedName typeName = XmlQualifiedName.Empty;

		// Token: 0x04000C86 RID: 3206
		private XmlQualifiedName qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x04000C87 RID: 3207
		private XmlSchemaSimpleType type;

		// Token: 0x04000C88 RID: 3208
		private XmlSchemaSimpleType attributeType;

		// Token: 0x04000C89 RID: 3209
		private SchemaAttDef attDef;
	}
}
