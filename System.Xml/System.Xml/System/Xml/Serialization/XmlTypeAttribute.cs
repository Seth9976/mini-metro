using System;

namespace System.Xml.Serialization
{
	/// <summary>Controls the XML schema that is generated when the attribute target is serialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	// Token: 0x0200018E RID: 398
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	public class XmlTypeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> class.</summary>
		// Token: 0x060015C8 RID: 5576 RVA: 0x000802CE File Offset: 0x0007E4CE
		public XmlTypeAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlTypeAttribute" /> class and specifies the name of the XML type.</summary>
		/// <param name="typeName">The name of the XML type that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates when it serializes the class instance (and recognizes when it deserializes the class instance). </param>
		// Token: 0x060015C9 RID: 5577 RVA: 0x000802DD File Offset: 0x0007E4DD
		public XmlTypeAttribute(string typeName)
		{
			this.typeName = typeName;
		}

		/// <summary>Gets or sets a value that determines whether the resulting schema type is an XSD anonymous type.</summary>
		/// <returns>true, if the resulting schema type is an XSD anonymous type; otherwise, false.</returns>
		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x000802F3 File Offset: 0x0007E4F3
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x000802FB File Offset: 0x0007E4FB
		public bool AnonymousType
		{
			get
			{
				return this.anonymousType;
			}
			set
			{
				this.anonymousType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to include the type in XML schema documents.</summary>
		/// <returns>true to include the type in XML schema documents; otherwise, false.</returns>
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00080304 File Offset: 0x0007E504
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x0008030C File Offset: 0x0007E50C
		public bool IncludeInSchema
		{
			get
			{
				return this.includeInSchema;
			}
			set
			{
				this.includeInSchema = value;
			}
		}

		/// <summary>Gets or sets the name of the XML type.</summary>
		/// <returns>The name of the XML type.</returns>
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x00080315 File Offset: 0x0007E515
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x0008032B File Offset: 0x0007E52B
		public string TypeName
		{
			get
			{
				if (this.typeName != null)
				{
					return this.typeName;
				}
				return string.Empty;
			}
			set
			{
				this.typeName = value;
			}
		}

		/// <summary>Gets or sets the namespace of the XML type.</summary>
		/// <returns>The namespace of the XML type.</returns>
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x00080334 File Offset: 0x0007E534
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x0008033C File Offset: 0x0007E53C
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x04000843 RID: 2115
		private bool includeInSchema = true;

		// Token: 0x04000844 RID: 2116
		private bool anonymousType;

		// Token: 0x04000845 RID: 2117
		private string ns;

		// Token: 0x04000846 RID: 2118
		private string typeName;
	}
}
