using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>The base class for all simple types and complex types.</summary>
	// Token: 0x020002A8 RID: 680
	public class XmlSchemaType : XmlSchemaAnnotated
	{
		/// <summary>Returns an <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> that represents the built-in simple type of the specified simple type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> that represents the built-in simple type.</returns>
		/// <param name="typeCode">One of the <see cref="T:System.Xml.Schema.XmlTypeCode" /> values representing the simple type.</param>
		// Token: 0x06001ED8 RID: 7896 RVA: 0x000A969E File Offset: 0x000A789E
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode)
		{
			return DatatypeImplementation.GetSimpleTypeFromTypeCode(typeCode);
		}

		/// <summary>Returns an <see cref="T:System.Xml.Schema.XmlSchemaComplexType" /> that represents the built-in complex type of the complex type specified by qualified name.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaComplexType" /> that represents the built-in complex type.</returns>
		/// <param name="qualifiedName">The <see cref="T:System.Xml.XmlQualifiedName" /> of the complex type.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.XmlQualifiedName" /> parameter is null.</exception>
		// Token: 0x06001ED9 RID: 7897 RVA: 0x000A96A8 File Offset: 0x000A78A8
		public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName)
		{
			if (qualifiedName == null)
			{
				throw new ArgumentNullException("qualifiedName");
			}
			if (qualifiedName.Equals(XmlSchemaComplexType.AnyType.QualifiedName))
			{
				return XmlSchemaComplexType.AnyType;
			}
			if (qualifiedName.Equals(XmlSchemaComplexType.UntypedAnyType.QualifiedName))
			{
				return XmlSchemaComplexType.UntypedAnyType;
			}
			return null;
		}

		/// <summary>Gets or sets the name of the type.</summary>
		/// <returns>The name of the type.</returns>
		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001EDA RID: 7898 RVA: 0x000A96FA File Offset: 0x000A78FA
		// (set) Token: 0x06001EDB RID: 7899 RVA: 0x000A9702 File Offset: 0x000A7902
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

		/// <summary>Gets or sets the final attribute of the type derivation that indicates if further derivations are allowed.</summary>
		/// <returns>One of the valid <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> values. The default is <see cref="F:System.Xml.Schema.XmlSchemaDerivationMethod.None" />.</returns>
		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001EDC RID: 7900 RVA: 0x000A970B File Offset: 0x000A790B
		// (set) Token: 0x06001EDD RID: 7901 RVA: 0x000A9713 File Offset: 0x000A7913
		[XmlAttribute("final")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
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

		/// <summary>Gets the qualified name for the type built from the Name attribute of this type. This is a post-schema-compilation property.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlQualifiedName" /> for the type built from the Name attribute of this type.</returns>
		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001EDE RID: 7902 RVA: 0x000A971C File Offset: 0x000A791C
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
		}

		/// <summary>Gets the post-compilation value of the <see cref="P:System.Xml.Schema.XmlSchemaType.Final" /> property.</summary>
		/// <returns>The post-compilation value of the <see cref="P:System.Xml.Schema.XmlSchemaType.Final" /> property. The default is the finalDefault attribute value of the schema element.</returns>
		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x000A9726 File Offset: 0x000A7926
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			get
			{
				return this.finalResolved;
			}
		}

		/// <summary>Gets the post-compilation value for the base type of this schema type.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object representing the base type of this schema type.</returns>
		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x000A972E File Offset: 0x000A792E
		[XmlIgnore]
		public XmlSchemaType BaseXmlSchemaType
		{
			get
			{
				return this.baseSchemaType;
			}
		}

		/// <summary>Gets the post-compilation information on how this element was derived from its base type.</summary>
		/// <returns>One of the valid <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> values.</returns>
		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x000A9736 File Offset: 0x000A7936
		[XmlIgnore]
		public XmlSchemaDerivationMethod DerivedBy
		{
			get
			{
				return this.derivedBy;
			}
		}

		/// <summary>Gets the post-compilation value for the data type of the complex type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaDatatype" /> post-schema-compilation value.</returns>
		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x000A973E File Offset: 0x000A793E
		[XmlIgnore]
		public XmlSchemaDatatype Datatype
		{
			get
			{
				return this.datatype;
			}
		}

		/// <summary>Gets or sets a value indicating if this type has a mixed content model. This property is only valid in a complex type.</summary>
		/// <returns>true if the type has a mixed content model; otherwise, false. The default is false.</returns>
		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x00004CFD File Offset: 0x00002EFD
		// (set) Token: 0x06001EE4 RID: 7908 RVA: 0x00003060 File Offset: 0x00001260
		[XmlIgnore]
		public virtual bool IsMixed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlTypeCode" /> of the type.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlTypeCode" /> values.</returns>
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x000A9746 File Offset: 0x000A7946
		[XmlIgnore]
		public XmlTypeCode TypeCode
		{
			get
			{
				if (this == XmlSchemaComplexType.AnyType)
				{
					return XmlTypeCode.Item;
				}
				if (this.datatype == null)
				{
					return XmlTypeCode.None;
				}
				return this.datatype.TypeCode;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x000A9767 File Offset: 0x000A7967
		[XmlIgnore]
		internal XmlValueConverter ValueConverter
		{
			get
			{
				if (this.datatype == null)
				{
					return XmlUntypedConverter.Untyped;
				}
				return this.datatype.ValueConverter;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x000A9782 File Offset: 0x000A7982
		internal XmlSchemaContentType SchemaContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000A978A File Offset: 0x000A798A
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qname = value;
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x000A9795 File Offset: 0x000A7995
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
			this.finalResolved = value;
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x000A979E File Offset: 0x000A799E
		internal void SetBaseSchemaType(XmlSchemaType value)
		{
			this.baseSchemaType = value;
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x000A97A7 File Offset: 0x000A79A7
		internal void SetDerivedBy(XmlSchemaDerivationMethod value)
		{
			this.derivedBy = value;
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x000A97B0 File Offset: 0x000A79B0
		internal void SetDatatype(XmlSchemaDatatype value)
		{
			this.datatype = value;
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x000A97B9 File Offset: 0x000A79B9
		// (set) Token: 0x06001EEE RID: 7918 RVA: 0x000A97C3 File Offset: 0x000A79C3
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

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x000A97CE File Offset: 0x000A79CE
		// (set) Token: 0x06001EF0 RID: 7920 RVA: 0x000A97D6 File Offset: 0x000A79D6
		[XmlIgnore]
		internal XmlSchemaType Redefined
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

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x000A97DF File Offset: 0x000A79DF
		internal virtual XmlQualifiedName DerivedFrom
		{
			get
			{
				return XmlQualifiedName.Empty;
			}
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000A97E6 File Offset: 0x000A79E6
		internal void SetContentType(XmlSchemaContentType value)
		{
			this.contentType = value;
		}

		/// <summary>Returns a value indicating if the derived schema type specified is derived from the base schema type specified</summary>
		/// <returns>true if the derived type is derived from the base type; otherwise, false.</returns>
		/// <param name="derivedType">The derived <see cref="T:System.Xml.Schema.XmlSchemaType" /> to test.</param>
		/// <param name="baseType">The base <see cref="T:System.Xml.Schema.XmlSchemaType" /> to test the derived <see cref="T:System.Xml.Schema.XmlSchemaType" /> against.</param>
		/// <param name="except">One of the <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> values representing a type derivation method to exclude from testing.</param>
		// Token: 0x06001EF3 RID: 7923 RVA: 0x000A97F0 File Offset: 0x000A79F0
		public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except)
		{
			if (derivedType == null || baseType == null)
			{
				return false;
			}
			if (derivedType == baseType)
			{
				return true;
			}
			if (baseType == XmlSchemaComplexType.AnyType)
			{
				return true;
			}
			XmlSchemaSimpleType xmlSchemaSimpleType;
			XmlSchemaSimpleType xmlSchemaSimpleType2;
			for (;;)
			{
				xmlSchemaSimpleType = derivedType as XmlSchemaSimpleType;
				xmlSchemaSimpleType2 = baseType as XmlSchemaSimpleType;
				if (xmlSchemaSimpleType2 != null && xmlSchemaSimpleType != null)
				{
					break;
				}
				if ((except & derivedType.DerivedBy) != XmlSchemaDerivationMethod.Empty)
				{
					return false;
				}
				derivedType = derivedType.BaseXmlSchemaType;
				if (derivedType == baseType)
				{
					return true;
				}
				if (derivedType == null)
				{
					return false;
				}
			}
			return xmlSchemaSimpleType2 == DatatypeImplementation.AnySimpleType || ((except & derivedType.DerivedBy) == XmlSchemaDerivationMethod.Empty && xmlSchemaSimpleType.Datatype.IsDerivedFrom(xmlSchemaSimpleType2.Datatype));
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000A9872 File Offset: 0x000A7A72
		internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except)
		{
			return DatatypeImplementation.AnySimpleType.Datatype == baseDataType || derivedDataType.IsDerivedFrom(baseDataType);
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x000A988A File Offset: 0x000A7A8A
		// (set) Token: 0x06001EF6 RID: 7926 RVA: 0x000A9892 File Offset: 0x000A7A92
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

		// Token: 0x04000D76 RID: 3446
		private string name;

		// Token: 0x04000D77 RID: 3447
		private XmlSchemaDerivationMethod final = XmlSchemaDerivationMethod.None;

		// Token: 0x04000D78 RID: 3448
		private XmlSchemaDerivationMethod derivedBy;

		// Token: 0x04000D79 RID: 3449
		private XmlSchemaType baseSchemaType;

		// Token: 0x04000D7A RID: 3450
		private XmlSchemaDatatype datatype;

		// Token: 0x04000D7B RID: 3451
		private XmlSchemaDerivationMethod finalResolved;

		// Token: 0x04000D7C RID: 3452
		private volatile SchemaElementDecl elementDecl;

		// Token: 0x04000D7D RID: 3453
		private volatile XmlQualifiedName qname = XmlQualifiedName.Empty;

		// Token: 0x04000D7E RID: 3454
		private XmlSchemaType redefined;

		// Token: 0x04000D7F RID: 3455
		private XmlSchemaContentType contentType;
	}
}
