using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E2 RID: 482
	internal class Datatype_boolean : Datatype_anySimpleType
	{
		// Token: 0x0600181C RID: 6172 RVA: 0x000883ED File Offset: 0x000865ED
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlBooleanConverter.Create(schemaType);
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x00087876 File Offset: 0x00085A76
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x0002DAA6 File Offset: 0x0002BCA6
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Boolean;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x000883F5 File Offset: 0x000865F5
		public override Type ValueType
		{
			get
			{
				return Datatype_boolean.atomicValueType;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x000883FC File Offset: 0x000865FC
		internal override Type ListValueType
		{
			get
			{
				return Datatype_boolean.listValueType;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001822 RID: 6178 RVA: 0x00088403 File Offset: 0x00086603
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x00088408 File Offset: 0x00086608
		internal override int Compare(object value1, object value2)
		{
			return ((bool)value1).CompareTo(value2);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x00088424 File Offset: 0x00086624
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.miscFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				bool flag;
				ex = XmlConvert.TryToBoolean(s, out flag);
				if (ex == null)
				{
					typedValue = flag;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040009BE RID: 2494
		private static readonly Type atomicValueType = typeof(bool);

		// Token: 0x040009BF RID: 2495
		private static readonly Type listValueType = typeof(bool[]);
	}
}
