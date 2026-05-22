using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the minInclusive element from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to specify a restriction on the minimum value of a simpleType element. The element value must be greater than or equal to the value of the minInclusive element.</summary>
	// Token: 0x0200027C RID: 636
	public class XmlSchemaMinInclusiveFacet : XmlSchemaFacet
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaMinInclusiveFacet" /> class.</summary>
		// Token: 0x06001DB5 RID: 7605 RVA: 0x000A67D4 File Offset: 0x000A49D4
		public XmlSchemaMinInclusiveFacet()
		{
			base.FacetType = FacetType.MinInclusive;
		}
	}
}
