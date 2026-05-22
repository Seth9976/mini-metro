using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) annotation element.</summary>
	// Token: 0x02000259 RID: 601
	public class XmlSchemaAnnotation : XmlSchemaObject
	{
		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is String.Empty.Optional.</returns>
		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x000A46F6 File Offset: 0x000A28F6
		// (set) Token: 0x06001C6B RID: 7275 RVA: 0x000A46FE File Offset: 0x000A28FE
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		/// <summary>Gets the Items collection that is used to store the appinfo and documentation child elements.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of appinfo and documentation child elements.</returns>
		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x000A4707 File Offset: 0x000A2907
		[XmlElement("documentation", typeof(XmlSchemaDocumentation))]
		[XmlElement("appinfo", typeof(XmlSchemaAppInfo))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		/// <summary>Gets or sets the qualified attributes that do not belong to the schema's target namespace.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XmlAttribute" /> objects that do not belong to the schema's target namespace.</returns>
		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x000A470F File Offset: 0x000A290F
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			get
			{
				return this.moreAttributes;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x000A4717 File Offset: 0x000A2917
		// (set) Token: 0x06001C6F RID: 7279 RVA: 0x000A471F File Offset: 0x000A291F
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000A4728 File Offset: 0x000A2928
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x04000C74 RID: 3188
		private string id;

		// Token: 0x04000C75 RID: 3189
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();

		// Token: 0x04000C76 RID: 3190
		private XmlAttribute[] moreAttributes;
	}
}
