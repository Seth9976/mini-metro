using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Specifies the order and structure of the child elements of a type.</summary>
	// Token: 0x0200026A RID: 618
	public abstract class XmlSchemaContentModel : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the content of the type.</summary>
		/// <returns>Provides the content of the type.</returns>
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001D27 RID: 7463
		// (set) Token: 0x06001D28 RID: 7464
		[XmlIgnore]
		public abstract XmlSchemaContent Content { get; set; }
	}
}
