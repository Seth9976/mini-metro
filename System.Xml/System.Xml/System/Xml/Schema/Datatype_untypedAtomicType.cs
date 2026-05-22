using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E0 RID: 480
	internal class Datatype_untypedAtomicType : Datatype_anyAtomicType
	{
		// Token: 0x06001810 RID: 6160 RVA: 0x00088330 File Offset: 0x00086530
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x00027A77 File Offset: 0x00025C77
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UntypedAtomic;
			}
		}
	}
}
