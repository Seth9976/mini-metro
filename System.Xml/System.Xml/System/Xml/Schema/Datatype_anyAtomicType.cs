using System;

namespace System.Xml.Schema
{
	// Token: 0x020001DF RID: 479
	internal class Datatype_anyAtomicType : Datatype_anySimpleType
	{
		// Token: 0x0600180C RID: 6156 RVA: 0x0008838D File Offset: 0x0008658D
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlAnyConverter.AnyAtomic;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x00027C45 File Offset: 0x00025E45
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}
	}
}
