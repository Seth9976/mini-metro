using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) appinfo element.</summary>
	// Token: 0x0200025C RID: 604
	public class XmlSchemaAppInfo : XmlSchemaObject
	{
		/// <summary>Gets or sets the source of the application information.</summary>
		/// <returns>A Uniform Resource Identifier (URI) reference. The default is String.Empty.Optional.</returns>
		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x000A4A2D File Offset: 0x000A2C2D
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x000A4A35 File Offset: 0x000A2C35
		[XmlAttribute("source", DataType = "anyURI")]
		public string Source
		{
			get
			{
				return this.source;
			}
			set
			{
				this.source = value;
			}
		}

		/// <summary>Gets or sets an array of <see cref="T:System.Xml.XmlNode" /> objects that represents the appinfo child nodes.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XmlNode" /> objects that represents the appinfo child nodes.</returns>
		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x000A4A3E File Offset: 0x000A2C3E
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x000A4A46 File Offset: 0x000A2C46
		[XmlText]
		[XmlAnyElement]
		public XmlNode[] Markup
		{
			get
			{
				return this.markup;
			}
			set
			{
				this.markup = value;
			}
		}

		// Token: 0x04000C7D RID: 3197
		private string source;

		// Token: 0x04000C7E RID: 3198
		private XmlNode[] markup;
	}
}
