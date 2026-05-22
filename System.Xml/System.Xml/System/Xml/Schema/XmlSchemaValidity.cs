using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the validity of an XML item validated by the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> class.</summary>
	// Token: 0x020002B0 RID: 688
	public enum XmlSchemaValidity
	{
		/// <summary>The validity of the XML item is not known.</summary>
		// Token: 0x04000DCC RID: 3532
		NotKnown,
		/// <summary>The XML item is valid.</summary>
		// Token: 0x04000DCD RID: 3533
		Valid,
		/// <summary>The XML item is invalid.</summary>
		// Token: 0x04000DCE RID: 3534
		Invalid
	}
}
