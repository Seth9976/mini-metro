using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the sequence element (compositor) from the XML Schema as specified by the World Wide Web Consortium (W3C). The sequence requires the elements in the group to appear in the specified sequence within the containing element.</summary>
	// Token: 0x0200029C RID: 668
	public class XmlSchemaSequence : XmlSchemaGroupBase
	{
		/// <summary>The elements contained within the compositor. Collection of <see cref="T:System.Xml.Schema.XmlSchemaElement" />, <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaSequence" />, or <see cref="T:System.Xml.Schema.XmlSchemaAny" />.</summary>
		/// <returns>The elements contained within the compositor.</returns>
		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x000A7641 File Offset: 0x000A5841
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("element", typeof(XmlSchemaElement))]
		[XmlElement("group", typeof(XmlSchemaGroupRef))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		[XmlElement("any", typeof(XmlSchemaAny))]
		public override XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001E6B RID: 7787 RVA: 0x000A7649 File Offset: 0x000A5849
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty || this.items.Count == 0;
			}
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000A7663 File Offset: 0x000A5863
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this.items = newItems;
		}

		// Token: 0x04000D4B RID: 3403
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();
	}
}
