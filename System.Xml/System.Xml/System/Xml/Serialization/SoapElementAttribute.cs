using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the public member value be serialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> as an encoded SOAP XML element.</summary>
	// Token: 0x02000134 RID: 308
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class SoapElementAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.SoapElementAttribute" /> class.</summary>
		// Token: 0x06000F5B RID: 3931 RVA: 0x00043937 File Offset: 0x00041B37
		public SoapElementAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.SoapElementAttribute" /> class and specifies the name of the XML element.</summary>
		/// <param name="elementName">The XML element name of the serialized member. </param>
		// Token: 0x06000F5C RID: 3932 RVA: 0x000443D9 File Offset: 0x000425D9
		public SoapElementAttribute(string elementName)
		{
			this.elementName = elementName;
		}

		/// <summary>Gets or sets the name of the generated XML element.</summary>
		/// <returns>The name of the generated XML element. The default is the member identifier.</returns>
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x000443E8 File Offset: 0x000425E8
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x000443FE File Offset: 0x000425FE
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

		/// <summary>Gets or sets the XML Schema definition language (XSD) data type of the generated XML element.</summary>
		/// <returns>One of the XML Schema data types.</returns>
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00044407 File Offset: 0x00042607
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0004441D File Offset: 0x0004261D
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

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member that has the xsi:null attribute set to "1".</summary>
		/// <returns>true if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the xsi:null attribute; otherwise, false.</returns>
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00044426 File Offset: 0x00042626
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0004442E File Offset: 0x0004262E
		public bool IsNullable
		{
			get
			{
				return this.nullable;
			}
			set
			{
				this.nullable = value;
			}
		}

		// Token: 0x04000669 RID: 1641
		private string elementName;

		// Token: 0x0400066A RID: 1642
		private string dataType;

		// Token: 0x0400066B RID: 1643
		private bool nullable;
	}
}
