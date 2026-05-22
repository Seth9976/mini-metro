using System;

namespace System.Xml.Schema
{
	// Token: 0x020001DE RID: 478
	internal class Datatype_anySimpleType : DatatypeImplementation
	{
		// Token: 0x06001800 RID: 6144 RVA: 0x00088330 File Offset: 0x00086530
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x00087876 File Offset: 0x00085A76
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x00088337 File Offset: 0x00086537
		public override Type ValueType
		{
			get
			{
				return Datatype_anySimpleType.atomicValueType;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x00027C45 File Offset: 0x00025E45
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0008833E File Offset: 0x0008653E
		internal override Type ListValueType
		{
			get
			{
				return Datatype_anySimpleType.listValueType;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x00002E04 File Offset: 0x00001004
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.None;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x00088345 File Offset: 0x00086545
		internal override int Compare(object value1, object value2)
		{
			return string.Compare(value1.ToString(), value2.ToString(), StringComparison.Ordinal);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x00088359 File Offset: 0x00086559
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = XmlComplianceUtil.NonCDataNormalize(s);
			return null;
		}

		// Token: 0x040009BC RID: 2492
		private static readonly Type atomicValueType = typeof(string);

		// Token: 0x040009BD RID: 2493
		private static readonly Type listValueType = typeof(string[]);
	}
}
