using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>The base class for any element that can contain annotation elements.</summary>
	// Token: 0x02000258 RID: 600
	public class XmlSchemaAnnotated : XmlSchemaObject
	{
		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is String.Empty.Optional.</returns>
		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001C5F RID: 7263 RVA: 0x000A46AA File Offset: 0x000A28AA
		// (set) Token: 0x06001C60 RID: 7264 RVA: 0x000A46B2 File Offset: 0x000A28B2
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

		/// <summary>Gets or sets the annotation property.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaAnnotation" /> representing the annotation property.</returns>
		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x000A46BB File Offset: 0x000A28BB
		// (set) Token: 0x06001C62 RID: 7266 RVA: 0x000A46C3 File Offset: 0x000A28C3
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		public XmlSchemaAnnotation Annotation
		{
			get
			{
				return this.annotation;
			}
			set
			{
				this.annotation = value;
			}
		}

		/// <summary>Gets or sets the qualified attributes that do not belong to the current schema's target namespace.</summary>
		/// <returns>An array of qualified <see cref="T:System.Xml.XmlAttribute" /> objects that do not belong to the schema's target namespace.</returns>
		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x000A46CC File Offset: 0x000A28CC
		// (set) Token: 0x06001C64 RID: 7268 RVA: 0x000A46D4 File Offset: 0x000A28D4
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			get
			{
				return this.moreAttributes;
			}
			set
			{
				this.moreAttributes = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x000A46DD File Offset: 0x000A28DD
		// (set) Token: 0x06001C66 RID: 7270 RVA: 0x000A46E5 File Offset: 0x000A28E5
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

		// Token: 0x06001C67 RID: 7271 RVA: 0x000A46D4 File Offset: 0x000A28D4
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000A46C3 File Offset: 0x000A28C3
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x04000C71 RID: 3185
		private string id;

		// Token: 0x04000C72 RID: 3186
		private XmlSchemaAnnotation annotation;

		// Token: 0x04000C73 RID: 3187
		private XmlAttribute[] moreAttributes;
	}
}
