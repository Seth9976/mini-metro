using System;

namespace System.Xml.Schema
{
	// Token: 0x0200020E RID: 526
	internal class Datatype_unsignedLong : Datatype_nonNegativeInteger
	{
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x00089294 File Offset: 0x00087494
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedLong.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0008929B File Offset: 0x0008749B
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedLong;
			}
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x000892A0 File Offset: 0x000874A0
		internal override int Compare(object value1, object value2)
		{
			return ((ulong)value1).CompareTo(value2);
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x000892BC File Offset: 0x000874BC
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedLong.atomicValueType;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x000892C3 File Offset: 0x000874C3
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedLong.listValueType;
			}
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000892CC File Offset: 0x000874CC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedLong.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ulong num;
				ex = XmlConvert.TryToUInt64(s, out num);
				if (ex == null)
				{
					ex = Datatype_unsignedLong.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009E5 RID: 2533
		private static readonly Type atomicValueType = typeof(ulong);

		// Token: 0x040009E6 RID: 2534
		private static readonly Type listValueType = typeof(ulong[]);

		// Token: 0x040009E7 RID: 2535
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 18446744073709551615m);
	}
}
