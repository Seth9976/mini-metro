using System;

namespace System.Xml.Serialization
{
	/// <summary>Represents certain attributes of a XSD &lt;part&gt; element in a WSDL document for generating classes from the document. </summary>
	// Token: 0x0200013B RID: 315
	public class SoapSchemaMember
	{
		/// <summary>Gets or sets a value that corresponds to the type attribute of the WSDL part element.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> that corresponds to the XML type.</returns>
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00047EDD File Offset: 0x000460DD
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x00047EE5 File Offset: 0x000460E5
		public XmlQualifiedName MemberType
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

		/// <summary>Gets or sets a value that corresponds to the name attribute of the WSDL part element. </summary>
		/// <returns>The element name.</returns>
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x00047EEE File Offset: 0x000460EE
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x00047F04 File Offset: 0x00046104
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

		// Token: 0x0400067D RID: 1661
		private string memberName;

		// Token: 0x0400067E RID: 1662
		private XmlQualifiedName type = XmlQualifiedName.Empty;
	}
}
