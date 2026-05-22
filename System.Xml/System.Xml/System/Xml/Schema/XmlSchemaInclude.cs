using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the include element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is used to include declarations and definitions from an external schema. The included declarations and definitions are then available for processing in the containing schema.</summary>
	// Token: 0x0200028C RID: 652
	public class XmlSchemaInclude : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInclude" /> class.</summary>
		// Token: 0x06001DED RID: 7661 RVA: 0x000A6A50 File Offset: 0x000A4C50
		public XmlSchemaInclude()
		{
			base.Compositor = Compositor.Include;
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x000A6A5F File Offset: 0x000A4C5F
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x04000D1A RID: 3354
		private XmlSchemaAnnotation annotation;
	}
}
