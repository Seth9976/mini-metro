using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the attributeGroup element with the ref attribute from the XML Schema as specified by the World Wide Web Consortium (W3C). AttributesGroupRef is the reference for an attributeGroup, name property contains the attribute group being referenced. </summary>
	// Token: 0x0200025F RID: 607
	public class XmlSchemaAttributeGroupRef : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the referenced attributeGroup element.</summary>
		/// <returns>The name of the referenced attribute group. The value must be a QName.</returns>
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x000A4CBD File Offset: 0x000A2EBD
		// (set) Token: 0x06001CBE RID: 7358 RVA: 0x000A4CC5 File Offset: 0x000A2EC5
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

		// Token: 0x04000C92 RID: 3218
		private XmlQualifiedName refName = XmlQualifiedName.Empty;
	}
}
