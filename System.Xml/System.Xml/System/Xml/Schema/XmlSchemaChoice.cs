using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the choice element (compositor) from the XML Schema as specified by the World Wide Web Consortium (W3C). The choice allows only one of its children to appear in an instance. </summary>
	// Token: 0x02000260 RID: 608
	public class XmlSchemaChoice : XmlSchemaGroupBase
	{
		/// <summary>Gets the collection of the elements contained with the compositor (choice): XmlSchemaElement, XmlSchemaGroupRef, XmlSchemaChoice, XmlSchemaSequence, or XmlSchemaAny.</summary>
		/// <returns>The collection of elements contained within XmlSchemaChoice.</returns>
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001CC0 RID: 7360 RVA: 0x000A4CF1 File Offset: 0x000A2EF1
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("group", typeof(XmlSchemaGroupRef))]
		[XmlElement("any", typeof(XmlSchemaAny))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		[XmlElement("element", typeof(XmlSchemaElement))]
		public override XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x000A4CF9 File Offset: 0x000A2EF9
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty;
			}
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x000A4D01 File Offset: 0x000A2F01
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this.items = newItems;
		}

		// Token: 0x04000C93 RID: 3219
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();
	}
}
