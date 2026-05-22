using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the attributeGroup element from the XML Schema as specified by the World Wide Web Consortium (W3C). AttributesGroups provides a mechanism to group a set of attribute declarations so that they can be incorporated as a group into complex type definitions.</summary>
	// Token: 0x0200025E RID: 606
	public class XmlSchemaAttributeGroup : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the attribute group.</summary>
		/// <returns>The name of the attribute group.</returns>
		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x000A4BC6 File Offset: 0x000A2DC6
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x000A4BCE File Offset: 0x000A2DCE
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

		/// <summary>Gets the collection of attributes for the attribute group. Contains XmlSchemaAttribute and XmlSchemaAttributeGroupRef elements.</summary>
		/// <returns>The collection of attributes for the attribute group.</returns>
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x000A4BD7 File Offset: 0x000A2DD7
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the attribute group.</summary>
		/// <returns>The World Wide Web Consortium (W3C) anyAttribute element.</returns>
		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001CAE RID: 7342 RVA: 0x000A4BDF File Offset: 0x000A2DDF
		// (set) Token: 0x06001CAF RID: 7343 RVA: 0x000A4BE7 File Offset: 0x000A2DE7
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

		/// <summary>Gets the qualified name of the attribute group.</summary>
		/// <returns>The qualified name of the attribute group.</returns>
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x000A4BF0 File Offset: 0x000A2DF0
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x000A4BF8 File Offset: 0x000A2DF8
		[XmlIgnore]
		internal XmlSchemaObjectTable AttributeUses
		{
			get
			{
				if (this.attributeUses == null)
				{
					this.attributeUses = new XmlSchemaObjectTable();
				}
				return this.attributeUses;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x000A4C13 File Offset: 0x000A2E13
		// (set) Token: 0x06001CB3 RID: 7347 RVA: 0x000A4C1B File Offset: 0x000A2E1B
		[XmlIgnore]
		internal XmlSchemaAnyAttribute AttributeWildcard
		{
			get
			{
				return this.attributeWildcard;
			}
			set
			{
				this.attributeWildcard = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x000A4C24 File Offset: 0x000A2E24
		// (set) Token: 0x06001CB5 RID: 7349 RVA: 0x000A4C2C File Offset: 0x000A2E2C
		[XmlIgnore]
		internal XmlSchemaAttributeGroup Redefined
		{
			get
			{
				return this.redefined;
			}
			set
			{
				this.redefined = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x000A4C35 File Offset: 0x000A2E35
		// (set) Token: 0x06001CB7 RID: 7351 RVA: 0x000A4C3D File Offset: 0x000A2E3D
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			get
			{
				return this.selfReferenceCount;
			}
			set
			{
				this.selfReferenceCount = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x000A4C46 File Offset: 0x000A2E46
		// (set) Token: 0x06001CB9 RID: 7353 RVA: 0x000A4C4E File Offset: 0x000A2E4E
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

		// Token: 0x06001CBA RID: 7354 RVA: 0x000A4C57 File Offset: 0x000A2E57
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qname = value;
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x000A4C60 File Offset: 0x000A2E60
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaAttributeGroup xmlSchemaAttributeGroup = (XmlSchemaAttributeGroup)base.MemberwiseClone();
			if (XmlSchemaComplexType.HasAttributeQNameRef(this.attributes))
			{
				xmlSchemaAttributeGroup.attributes = XmlSchemaComplexType.CloneAttributes(this.attributes);
				xmlSchemaAttributeGroup.attributeUses = null;
			}
			return xmlSchemaAttributeGroup;
		}

		// Token: 0x04000C8A RID: 3210
		private string name;

		// Token: 0x04000C8B RID: 3211
		private XmlSchemaObjectCollection attributes = new XmlSchemaObjectCollection();

		// Token: 0x04000C8C RID: 3212
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000C8D RID: 3213
		private XmlQualifiedName qname = XmlQualifiedName.Empty;

		// Token: 0x04000C8E RID: 3214
		private XmlSchemaAttributeGroup redefined;

		// Token: 0x04000C8F RID: 3215
		private XmlSchemaObjectTable attributeUses;

		// Token: 0x04000C90 RID: 3216
		private XmlSchemaAnyAttribute attributeWildcard;

		// Token: 0x04000C91 RID: 3217
		private int selfReferenceCount;
	}
}
