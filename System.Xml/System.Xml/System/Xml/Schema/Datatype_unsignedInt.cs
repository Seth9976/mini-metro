using System;

namespace System.Xml.Schema
{
	// Token: 0x0200020F RID: 527
	internal class Datatype_unsignedInt : Datatype_unsignedLong
	{
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x00089359 File Offset: 0x00087559
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedInt.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x00089360 File Offset: 0x00087560
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedInt;
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00089364 File Offset: 0x00087564
		internal override int Compare(object value1, object value2)
		{
			return ((uint)value1).CompareTo(value2);
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x00089380 File Offset: 0x00087580
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedInt.atomicValueType;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x00089387 File Offset: 0x00087587
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedInt.listValueType;
			}
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x00089390 File Offset: 0x00087590
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedInt.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				uint num;
				ex = XmlConvert.TryToUInt32(s, out num);
				if (ex == null)
				{
					ex = Datatype_unsignedInt.numeric10FacetsChecker.CheckValueFacets((long)((ulong)num), this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009E8 RID: 2536
		private static readonly Type atomicValueType = typeof(uint);

		// Token: 0x040009E9 RID: 2537
		private static readonly Type listValueType = typeof(uint[]);

		// Token: 0x040009EA RID: 2538
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 4294967295m);
	}
}
