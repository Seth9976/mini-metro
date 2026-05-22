using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the element element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is the base class for all particle types and is used to describe an element in an XML document.</summary>
	// Token: 0x02000270 RID: 624
	public class XmlSchemaElement : XmlSchemaParticle
	{
		/// <summary>Gets or sets information to indicate if the element can be used in an instance document.</summary>
		/// <returns>If true, the element cannot appear in the instance document. The default is false.Optional.</returns>
		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x000A603C File Offset: 0x000A423C
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x000A6044 File Offset: 0x000A4244
		[DefaultValue(false)]
		[XmlAttribute("abstract")]
		public bool IsAbstract
		{
			get
			{
				return this.isAbstract;
			}
			set
			{
				this.isAbstract = value;
				this.hasAbstractAttribute = true;
			}
		}

		/// <summary>Gets or sets a Block derivation.</summary>
		/// <returns>The attribute used to block a type derivation. Default value is XmlSchemaDerivationMethod.None.Optional.</returns>
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x000A6054 File Offset: 0x000A4254
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x000A605C File Offset: 0x000A425C
		[XmlAttribute("block")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod Block
		{
			get
			{
				return this.block;
			}
			set
			{
				this.block = value;
			}
		}

		/// <summary>Gets or sets the default value of the element if its content is a simple type or content of the element is textOnly.</summary>
		/// <returns>The default value for the element. The default is a null reference.Optional.</returns>
		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x000A6065 File Offset: 0x000A4265
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x000A606D File Offset: 0x000A426D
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

		/// <summary>Gets or sets the Final property to indicate that no further derivations are allowed.</summary>
		/// <returns>The Final property. The default is XmlSchemaDerivationMethod.None.Optional.</returns>
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x000A6076 File Offset: 0x000A4276
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x000A607E File Offset: 0x000A427E
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		[XmlAttribute("final")]
		public XmlSchemaDerivationMethod Final
		{
			get
			{
				return this.final;
			}
			set
			{
				this.final = value;
			}
		}

		/// <summary>Gets or sets the fixed value.</summary>
		/// <returns>The fixed value that is predetermined and unchangeable. The default is a null reference.Optional.</returns>
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000A6087 File Offset: 0x000A4287
		// (set) Token: 0x06001D59 RID: 7513 RVA: 0x000A608F File Offset: 0x000A428F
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

		/// <summary>Gets or sets the form for the element.</summary>
		/// <returns>The form for the element. The default is the <see cref="P:System.Xml.Schema.XmlSchema.ElementFormDefault" /> value.Optional.</returns>
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x000A6098 File Offset: 0x000A4298
		// (set) Token: 0x06001D5B RID: 7515 RVA: 0x000A60A0 File Offset: 0x000A42A0
		[XmlAttribute("form")]
		[DefaultValue(XmlSchemaForm.None)]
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

		/// <summary>Gets or sets the name of the element.</summary>
		/// <returns>The name of the element. The default is String.Empty.</returns>
		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000A60A9 File Offset: 0x000A42A9
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x000A60B1 File Offset: 0x000A42B1
		[XmlAttribute("name")]
		[DefaultValue("")]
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

		/// <summary>Gets or sets information that indicates if xsi:nil can occur in the instance data. Indicates if an explicit nil value can be assigned to the element.</summary>
		/// <returns>If nillable is true, this enables an instance of the element to have the nil attribute set to true. The nil attribute is defined as part of the XML Schema namespace for instances. The default is false.Optional.</returns>
		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000A60BA File Offset: 0x000A42BA
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x000A60C2 File Offset: 0x000A42C2
		[XmlAttribute("nillable")]
		[DefaultValue(false)]
		public bool IsNillable
		{
			get
			{
				return this.isNillable;
			}
			set
			{
				this.isNillable = value;
				this.hasNillableAttribute = true;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000A60D2 File Offset: 0x000A42D2
		[XmlIgnore]
		internal bool HasNillableAttribute
		{
			get
			{
				return this.hasNillableAttribute;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x000A60DA File Offset: 0x000A42DA
		[XmlIgnore]
		internal bool HasAbstractAttribute
		{
			get
			{
				return this.hasAbstractAttribute;
			}
		}

		/// <summary>Gets or sets the reference name of an element declared in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The reference name of the element.</returns>
		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x000A60E2 File Offset: 0x000A42E2
		// (set) Token: 0x06001D63 RID: 7523 RVA: 0x000A60EA File Offset: 0x000A42EA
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

		/// <summary>Gets or sets the name of an element that is being substituted by this element.</summary>
		/// <returns>The qualified name of an element that is being substituted by this element.Optional.</returns>
		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000A6103 File Offset: 0x000A4303
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x000A610B File Offset: 0x000A430B
		[XmlAttribute("substitutionGroup")]
		public XmlQualifiedName SubstitutionGroup
		{
			get
			{
				return this.substitutionGroup;
			}
			set
			{
				this.substitutionGroup = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		/// <summary>Gets or sets the name of a built-in data type defined in this schema or another schema indicated by the specified namespace.</summary>
		/// <returns>The name of the built-in data type.</returns>
		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x000A6124 File Offset: 0x000A4324
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x000A612C File Offset: 0x000A432C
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

		/// <summary>Gets or sets the type of the element. This can either be a complex type or a simple type.</summary>
		/// <returns>The type of the element.</returns>
		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x000A6145 File Offset: 0x000A4345
		// (set) Token: 0x06001D69 RID: 7529 RVA: 0x000A614D File Offset: 0x000A434D
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaType SchemaType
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

		/// <summary>Gets the collection of constraints on the element.</summary>
		/// <returns>The collection of constraints.</returns>
		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x000A6156 File Offset: 0x000A4356
		[XmlElement("unique", typeof(XmlSchemaUnique))]
		[XmlElement("key", typeof(XmlSchemaKey))]
		[XmlElement("keyref", typeof(XmlSchemaKeyref))]
		public XmlSchemaObjectCollection Constraints
		{
			get
			{
				if (this.constraints == null)
				{
					this.constraints = new XmlSchemaObjectCollection();
				}
				return this.constraints;
			}
		}

		/// <summary>Gets the actual qualified name for the given element. </summary>
		/// <returns>The qualified name of the element. The post-compilation value of the QualifiedName property.</returns>
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x000A6171 File Offset: 0x000A4371
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qualifiedName;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchemaType" /> object representing the type of the element based on the <see cref="P:System.Xml.Schema.XmlSchemaElement.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaElement.SchemaTypeName" /> values of the element.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object.</returns>
		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x000A6179 File Offset: 0x000A4379
		[XmlIgnore]
		public XmlSchemaType ElementSchemaType
		{
			get
			{
				return this.elementType;
			}
		}

		/// <summary>Gets the post-compilation value of the Block property.</summary>
		/// <returns>The post-compilation value of the Block property. The default is the BlockDefault value on the schema element.</returns>
		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x000A6181 File Offset: 0x000A4381
		[XmlIgnore]
		public XmlSchemaDerivationMethod BlockResolved
		{
			get
			{
				return this.blockResolved;
			}
		}

		/// <summary>Gets the post-compilation value of the Final property.</summary>
		/// <returns>The post-compilation value of the Final property. Default value is the FinalDefault value on the schema element.</returns>
		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x000A6189 File Offset: 0x000A4389
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			get
			{
				return this.finalResolved;
			}
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000A6191 File Offset: 0x000A4391
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qualifiedName = value;
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x000A619A File Offset: 0x000A439A
		internal void SetElementType(XmlSchemaType value)
		{
			this.elementType = value;
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000A61A3 File Offset: 0x000A43A3
		internal void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
			this.blockResolved = value;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000A61AC File Offset: 0x000A43AC
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
			this.finalResolved = value;
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x000A61B5 File Offset: 0x000A43B5
		[XmlIgnore]
		internal bool HasDefault
		{
			get
			{
				return this.defaultValue != null && this.defaultValue.Length > 0;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x000A61CF File Offset: 0x000A43CF
		internal bool HasConstraints
		{
			get
			{
				return this.constraints != null && this.constraints.Count > 0;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x000A61E9 File Offset: 0x000A43E9
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x000A61F1 File Offset: 0x000A43F1
		internal bool IsLocalTypeDerivationChecked
		{
			get
			{
				return this.isLocalTypeDerivationChecked;
			}
			set
			{
				this.isLocalTypeDerivationChecked = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x000A61FA File Offset: 0x000A43FA
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x000A6202 File Offset: 0x000A4402
		internal SchemaElementDecl ElementDecl
		{
			get
			{
				return this.elementDecl;
			}
			set
			{
				this.elementDecl = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x000A620B File Offset: 0x000A440B
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x000A6213 File Offset: 0x000A4413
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

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x000A621C File Offset: 0x000A441C
		[XmlIgnore]
		internal override string NameString
		{
			get
			{
				return this.qualifiedName.ToString();
			}
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x000A6229 File Offset: 0x000A4429
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x000A6234 File Offset: 0x000A4434
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)base.MemberwiseClone();
			xmlSchemaElement.refName = this.refName.Clone();
			xmlSchemaElement.substitutionGroup = this.substitutionGroup.Clone();
			xmlSchemaElement.typeName = this.typeName.Clone();
			xmlSchemaElement.qualifiedName = this.qualifiedName.Clone();
			XmlSchemaComplexType xmlSchemaComplexType = this.type as XmlSchemaComplexType;
			if (xmlSchemaComplexType != null && xmlSchemaComplexType.QualifiedName.IsEmpty)
			{
				xmlSchemaElement.type = (XmlSchemaType)xmlSchemaComplexType.Clone(parentSchema);
			}
			xmlSchemaElement.constraints = null;
			return xmlSchemaElement;
		}

		// Token: 0x04000CD1 RID: 3281
		private bool isAbstract;

		// Token: 0x04000CD2 RID: 3282
		private bool hasAbstractAttribute;

		// Token: 0x04000CD3 RID: 3283
		private bool isNillable;

		// Token: 0x04000CD4 RID: 3284
		private bool hasNillableAttribute;

		// Token: 0x04000CD5 RID: 3285
		private bool isLocalTypeDerivationChecked;

		// Token: 0x04000CD6 RID: 3286
		private XmlSchemaDerivationMethod block = XmlSchemaDerivationMethod.None;

		// Token: 0x04000CD7 RID: 3287
		private XmlSchemaDerivationMethod final = XmlSchemaDerivationMethod.None;

		// Token: 0x04000CD8 RID: 3288
		private XmlSchemaForm form;

		// Token: 0x04000CD9 RID: 3289
		private string defaultValue;

		// Token: 0x04000CDA RID: 3290
		private string fixedValue;

		// Token: 0x04000CDB RID: 3291
		private string name;

		// Token: 0x04000CDC RID: 3292
		private XmlQualifiedName refName = XmlQualifiedName.Empty;

		// Token: 0x04000CDD RID: 3293
		private XmlQualifiedName substitutionGroup = XmlQualifiedName.Empty;

		// Token: 0x04000CDE RID: 3294
		private XmlQualifiedName typeName = XmlQualifiedName.Empty;

		// Token: 0x04000CDF RID: 3295
		private XmlSchemaType type;

		// Token: 0x04000CE0 RID: 3296
		private XmlQualifiedName qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x04000CE1 RID: 3297
		private XmlSchemaType elementType;

		// Token: 0x04000CE2 RID: 3298
		private XmlSchemaDerivationMethod blockResolved;

		// Token: 0x04000CE3 RID: 3299
		private XmlSchemaDerivationMethod finalResolved;

		// Token: 0x04000CE4 RID: 3300
		private XmlSchemaObjectCollection constraints;

		// Token: 0x04000CE5 RID: 3301
		private SchemaElementDecl elementDecl;
	}
}
