using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the post-schema-validation infoset of a validated XML node.</summary>
	// Token: 0x0200028D RID: 653
	public class XmlSchemaInfo : IXmlSchemaInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> class.</summary>
		// Token: 0x06001DEF RID: 7663 RVA: 0x000A6A68 File Offset: 0x000A4C68
		public XmlSchemaInfo()
		{
			this.Clear();
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x000A6A76 File Offset: 0x000A4C76
		internal XmlSchemaInfo(XmlSchemaValidity validity)
			: this()
		{
			this.validity = validity;
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaValidity" /> value of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaValidity" /> value.</returns>
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x000A6A85 File Offset: 0x000A4C85
		// (set) Token: 0x06001DF2 RID: 7666 RVA: 0x000A6A8D File Offset: 0x000A4C8D
		public XmlSchemaValidity Validity
		{
			get
			{
				return this.validity;
			}
			set
			{
				this.validity = value;
			}
		}

		/// <summary>Gets or sets a value indicating if this validated XML node was set as the result of a default being applied during XML Schema Definition Language (XSD) schema validation.</summary>
		/// <returns>A bool value.</returns>
		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x000A6A96 File Offset: 0x000A4C96
		// (set) Token: 0x06001DF4 RID: 7668 RVA: 0x000A6A9E File Offset: 0x000A4C9E
		public bool IsDefault
		{
			get
			{
				return this.isDefault;
			}
			set
			{
				this.isDefault = value;
			}
		}

		/// <summary>Gets or sets a value indicating if the value for this validated XML node is nil.</summary>
		/// <returns>A bool value.</returns>
		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x000A6AA7 File Offset: 0x000A4CA7
		// (set) Token: 0x06001DF6 RID: 7670 RVA: 0x000A6AAF File Offset: 0x000A4CAF
		public bool IsNil
		{
			get
			{
				return this.isNil;
			}
			set
			{
				this.isNil = value;
			}
		}

		/// <summary>Gets or sets the dynamic schema type for this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object.</returns>
		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x000A6AB8 File Offset: 0x000A4CB8
		// (set) Token: 0x06001DF8 RID: 7672 RVA: 0x000A6AC0 File Offset: 0x000A4CC0
		public XmlSchemaSimpleType MemberType
		{
			get
			{
				return this.memberType;
			}
			set
			{
				this.memberType = value;
			}
		}

		/// <summary>Gets or sets the static XML Schema Definition Language (XSD) schema type of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object.</returns>
		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x000A6AC9 File Offset: 0x000A4CC9
		// (set) Token: 0x06001DFA RID: 7674 RVA: 0x000A6AD1 File Offset: 0x000A4CD1
		public XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
			set
			{
				this.schemaType = value;
				if (this.schemaType != null)
				{
					this.contentType = this.schemaType.SchemaContentType;
					return;
				}
				this.contentType = XmlSchemaContentType.Empty;
			}
		}

		/// <summary>Gets or sets the compiled <see cref="T:System.Xml.Schema.XmlSchemaElement" /> object that corresponds to this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaElement" /> object.</returns>
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000A6AFB File Offset: 0x000A4CFB
		// (set) Token: 0x06001DFC RID: 7676 RVA: 0x000A6B03 File Offset: 0x000A4D03
		public XmlSchemaElement SchemaElement
		{
			get
			{
				return this.schemaElement;
			}
			set
			{
				this.schemaElement = value;
				if (value != null)
				{
					this.schemaAttribute = null;
				}
			}
		}

		/// <summary>Gets or sets the compiled <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> object that corresponds to this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> object.</returns>
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000A6B16 File Offset: 0x000A4D16
		// (set) Token: 0x06001DFE RID: 7678 RVA: 0x000A6B1E File Offset: 0x000A4D1E
		public XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this.schemaAttribute;
			}
			set
			{
				this.schemaAttribute = value;
				if (value != null)
				{
					this.schemaElement = null;
				}
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaContentType" /> object that corresponds to the content type of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaContentType" /> object.</returns>
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x000A6B31 File Offset: 0x000A4D31
		public XmlSchemaContentType ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x000A6B39 File Offset: 0x000A4D39
		internal XmlSchemaType XmlType
		{
			get
			{
				if (this.memberType != null)
				{
					return this.memberType;
				}
				return this.schemaType;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001E01 RID: 7681 RVA: 0x000A6B50 File Offset: 0x000A4D50
		internal bool HasDefaultValue
		{
			get
			{
				return this.schemaElement != null && this.schemaElement.ElementDecl.DefaultValueTyped != null;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x000A6B6F File Offset: 0x000A4D6F
		internal bool IsUnionType
		{
			get
			{
				return this.schemaType != null && this.schemaType.Datatype != null && this.schemaType.Datatype.Variety == XmlSchemaDatatypeVariety.Union;
			}
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x000A6B9B File Offset: 0x000A4D9B
		internal void Clear()
		{
			this.isNil = false;
			this.isDefault = false;
			this.schemaType = null;
			this.schemaElement = null;
			this.schemaAttribute = null;
			this.memberType = null;
			this.validity = XmlSchemaValidity.NotKnown;
			this.contentType = XmlSchemaContentType.Empty;
		}

		// Token: 0x04000D1B RID: 3355
		private bool isDefault;

		// Token: 0x04000D1C RID: 3356
		private bool isNil;

		// Token: 0x04000D1D RID: 3357
		private XmlSchemaElement schemaElement;

		// Token: 0x04000D1E RID: 3358
		private XmlSchemaAttribute schemaAttribute;

		// Token: 0x04000D1F RID: 3359
		private XmlSchemaType schemaType;

		// Token: 0x04000D20 RID: 3360
		private XmlSchemaSimpleType memberType;

		// Token: 0x04000D21 RID: 3361
		private XmlSchemaValidity validity;

		// Token: 0x04000D22 RID: 3362
		private XmlSchemaContentType contentType;
	}
}
