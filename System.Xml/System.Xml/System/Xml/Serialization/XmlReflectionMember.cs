using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides mappings between code entities in .NET Framework Web service methods and the content of Web Services Description Language (WSDL) messages that are defined for SOAP Web services. </summary>
	// Token: 0x02000164 RID: 356
	public class XmlReflectionMember
	{
		/// <summary>Gets or sets the type of the Web service method member code entity that is represented by this mapping. </summary>
		/// <returns>The <see cref="T:System.Type" /> of the Web service method member code entity that is represented by this mapping.</returns>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x0005318E File Offset: 0x0005138E
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00053196 File Offset: 0x00051396
		public Type MemberType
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

		/// <summary>Gets or sets an <see cref="T:System.Xml.Serialization.XmlAttributes" /> with the collection of <see cref="T:System.Xml.Serialization.XmlSerializer" />-related attributes that have been applied to the member code entity. </summary>
		/// <returns>An <see cref="T:System.XML.Serialization.XmlAttributes" /> that represents XML attributes that have been applied to the member code.</returns>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x0005319F File Offset: 0x0005139F
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x000531A7 File Offset: 0x000513A7
		public XmlAttributes XmlAttributes
		{
			get
			{
				return this.xmlAttributes;
			}
			set
			{
				this.xmlAttributes = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Xml.Serialization.SoapAttributes" /> with the collection of SOAP-related attributes that have been applied to the member code entity. </summary>
		/// <returns>A <see cref="T:System.Xml.Serialization.SoapAttributes" /> that contains the objects that represent SOAP attributes applied to the member.</returns>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x000531B0 File Offset: 0x000513B0
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x000531B8 File Offset: 0x000513B8
		public SoapAttributes SoapAttributes
		{
			get
			{
				return this.soapAttributes;
			}
			set
			{
				this.soapAttributes = value;
			}
		}

		/// <summary>Gets or sets the name of the Web service method member for this mapping. </summary>
		/// <returns>The name of the Web service method.</returns>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x000531C1 File Offset: 0x000513C1
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x000531D7 File Offset: 0x000513D7
		public string MemberName
		{
			get
			{
				if (this.memberName != null)
				{
					return this.memberName;
				}
				return string.Empty;
			}
			set
			{
				this.memberName = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlReflectionMember" /> represents a Web service method return value, as opposed to an output parameter. </summary>
		/// <returns>true, if the member represents a Web service return value; otherwise, false.</returns>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x000531E0 File Offset: 0x000513E0
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x000531E8 File Offset: 0x000513E8
		public bool IsReturnValue
		{
			get
			{
				return this.isReturnValue;
			}
			set
			{
				this.isReturnValue = value;
			}
		}

		/// <summary>Gets or sets a value that indicates that the value of the corresponding XML element definition's isNullable attribute is false.</summary>
		/// <returns>True to override the <see cref="P:System.Xml.Serialization.XmlElementAttribute.IsNullable" /> property; otherwise, false.</returns>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x000531F1 File Offset: 0x000513F1
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x000531F9 File Offset: 0x000513F9
		public bool OverrideIsNullable
		{
			get
			{
				return this.overrideIsNullable;
			}
			set
			{
				this.overrideIsNullable = value;
			}
		}

		// Token: 0x04000739 RID: 1849
		private string memberName;

		// Token: 0x0400073A RID: 1850
		private Type type;

		// Token: 0x0400073B RID: 1851
		private XmlAttributes xmlAttributes = new XmlAttributes();

		// Token: 0x0400073C RID: 1852
		private SoapAttributes soapAttributes = new SoapAttributes();

		// Token: 0x0400073D RID: 1853
		private bool isReturnValue;

		// Token: 0x0400073E RID: 1854
		private bool overrideIsNullable;
	}
}
