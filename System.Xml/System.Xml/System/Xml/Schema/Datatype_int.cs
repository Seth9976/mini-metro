using System;

namespace System.Xml.Schema
{
	// Token: 0x0200020A RID: 522
	internal class Datatype_int : Datatype_long
	{
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x0008901D File Offset: 0x0008721D
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_int.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x00089024 File Offset: 0x00087224
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Int;
			}
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00089028 File Offset: 0x00087228
		internal override int Compare(object value1, object value2)
		{
			return ((int)value1).CompareTo(value2);
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x00089044 File Offset: 0x00087244
		public override Type ValueType
		{
			get
			{
				return Datatype_int.atomicValueType;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x0008904B File Offset: 0x0008724B
		internal override Type ListValueType
		{
			get
			{
				return Datatype_int.listValueType;
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00089054 File Offset: 0x00087254
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_int.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				int num;
				ex = XmlConvert.TryToInt32(s, out num);
				if (ex == null)
				{
					ex = Datatype_int.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009DB RID: 2523
		private static readonly Type atomicValueType = typeof(int);

		// Token: 0x040009DC RID: 2524
		private static readonly Type listValueType = typeof(int[]);

		// Token: 0x040009DD RID: 2525
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(-2147483648m, 2147483647m);
	}
}
