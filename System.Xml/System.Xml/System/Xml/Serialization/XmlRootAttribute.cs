using System;

namespace System.Xml.Serialization
{
	/// <summary>Controls XML serialization of the attribute target as an XML root element.</summary>
	// Token: 0x02000165 RID: 357
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.ReturnValue)]
	public class XmlRootAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> class.</summary>
		// Token: 0x06001204 RID: 4612 RVA: 0x00053220 File Offset: 0x00051420
		public XmlRootAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> class and specifies the name of the XML root element.</summary>
		/// <param name="elementName">The name of the XML root element. </param>
		// Token: 0x06001205 RID: 4613 RVA: 0x0005322F File Offset: 0x0005142F
		public XmlRootAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		/// <summary>Gets or sets the name of the XML element that is generated and recognized by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class's <see cref="M:System.Xml.Serialization.XmlSerializer.Serialize(System.IO.TextWriter,System.Object)" /> and <see cref="M:System.Xml.Serialization.XmlSerializer.Deserialize(System.IO.Stream)" /> methods, respectively.</summary>
		/// <returns>The name of the XML root element that is generated and recognized in an XML-document instance. The default is the name of the serialized class.</returns>
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x00053245 File Offset: 0x00051445
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x0005325B File Offset: 0x0005145B
		public string ElementName
		{
			get
			{
				if (this.elementName != null)
				{
					return this.elementName;
				}
				return string.Empty;
			}
			set
			{
				this.elementName = value;
			}
		}

		/// <summary>Gets or sets the namespace for the XML root element.</summary>
		/// <returns>The namespace for the XML element.</returns>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x00053264 File Offset: 0x00051464
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x0005326C File Offset: 0x0005146C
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

		/// <summary>Gets or sets the XSD data type of the XML root element.</summary>
		/// <returns>An XSD (XML Schema Document) data type, as defined by the World Wide Web Consortium (www.w3.org) document named "XML Schema: DataTypes".</returns>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x00053275 File Offset: 0x00051475
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0005328B File Offset: 0x0005148B
		public string DataType
		{
			get
			{
				if (this.dataType != null)
				{
					return this.dataType;
				}
				return string.Empty;
			}
			set
			{
				this.dataType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member that is set to null into the xsi:nil attribute set to true.</summary>
		/// <returns>true if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the xsi:nil attribute; otherwise, false.</returns>
		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x00053294 File Offset: 0x00051494
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x0005329C File Offset: 0x0005149C
		public bool IsNullable
		{
			get
			{
				return this.nullable;
			}
			set
			{
				this.nullable = value;
				this.nullableSpecified = true;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x000532AC File Offset: 0x000514AC
		internal bool IsNullableSpecified
		{
			get
			{
				return this.nullableSpecified;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x000532B4 File Offset: 0x000514B4
		internal string Key
		{
			get
			{
				return string.Concat(new string[]
				{
					(this.ns == null) ? string.Empty : this.ns,
					":",
					this.ElementName,
					":",
					this.nullable.ToString()
				});
			}
		}

		// Token: 0x0400073F RID: 1855
		private string elementName;

		// Token: 0x04000740 RID: 1856
		private string ns;

		// Token: 0x04000741 RID: 1857
		private string dataType;

		// Token: 0x04000742 RID: 1858
		private bool nullable = true;

		// Token: 0x04000743 RID: 1859
		private bool nullableSpecified;
	}
}
