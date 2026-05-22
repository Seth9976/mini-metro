using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E5 RID: 485
	internal class Datatype_decimal : Datatype_anySimpleType
	{
		// Token: 0x0600183D RID: 6205 RVA: 0x000885C6 File Offset: 0x000867C6
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlNumeric10Converter.Create(schemaType);
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x000885CE File Offset: 0x000867CE
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_decimal.numeric10FacetsChecker;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x0002D86D File Offset: 0x0002BA6D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Decimal;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x000885D5 File Offset: 0x000867D5
		public override Type ValueType
		{
			get
			{
				return Datatype_decimal.atomicValueType;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x000885DC File Offset: 0x000867DC
		internal override Type ListValueType
		{
			get
			{
				return Datatype_decimal.listValueType;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x000885E3 File Offset: 0x000867E3
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive | RestrictionFlags.TotalDigits | RestrictionFlags.FractionDigits;
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x000885EC File Offset: 0x000867EC
		internal override int Compare(object value1, object value2)
		{
			return ((decimal)value1).CompareTo(value2);
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x00088608 File Offset: 0x00086808
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_decimal.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				decimal num;
				ex = XmlConvert.TryToDecimal(s, out num);
				if (ex == null)
				{
					ex = Datatype_decimal.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009C4 RID: 2500
		private static readonly Type atomicValueType = typeof(decimal);

		// Token: 0x040009C5 RID: 2501
		private static readonly Type listValueType = typeof(decimal[]);

		// Token: 0x040009C6 RID: 2502
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, decimal.MaxValue);
	}
}
