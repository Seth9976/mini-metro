using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>This class represents the keyref element from XMLSchema as specified by the World Wide Web Consortium (W3C).</summary>
	// Token: 0x0200028A RID: 650
	public class XmlSchemaKeyref : XmlSchemaIdentityConstraint
	{
		/// <summary>Gets or sets the name of the key that this constraint refers to in another simple or complex type.</summary>
		/// <returns>The QName of the key that this constraint refers to.</returns>
		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000A69F3 File Offset: 0x000A4BF3
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x000A69FB File Offset: 0x000A4BFB
		[XmlAttribute("refer")]
		public XmlQualifiedName Refer
		{
			get
			{
				return this.refer;
			}
			set
			{
				this.refer = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x04000D17 RID: 3351
		private XmlQualifiedName refer = XmlQualifiedName.Empty;
	}
}
