using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>An abstract class for <see cref="T:System.Xml.Schema.XmlSchemaAll" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" />.</summary>
	// Token: 0x02000284 RID: 644
	public abstract class XmlSchemaGroupBase : XmlSchemaParticle
	{
		/// <summary>This collection is used to add new elements to the compositor.</summary>
		/// <returns>An XmlSchemaObjectCollection.</returns>
		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001DCC RID: 7628
		[XmlIgnore]
		public abstract XmlSchemaObjectCollection Items { get; }

		// Token: 0x06001DCD RID: 7629
		internal abstract void SetItems(XmlSchemaObjectCollection newItems);
	}
}
