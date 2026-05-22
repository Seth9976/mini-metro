using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) all element (compositor).</summary>
	// Token: 0x02000257 RID: 599
	public class XmlSchemaAll : XmlSchemaGroupBase
	{
		/// <summary>Gets the collection of XmlSchemaElement elements contained within the all compositor.</summary>
		/// <returns>The collection of elements contained in XmlSchemaAll.</returns>
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x000A466C File Offset: 0x000A286C
		[XmlElement("element", typeof(XmlSchemaElement))]
		public override XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x000A4674 File Offset: 0x000A2874
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty || this.items.Count == 0;
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000A468E File Offset: 0x000A288E
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this.items = newItems;
		}

		// Token: 0x04000C70 RID: 3184
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();
	}
}
