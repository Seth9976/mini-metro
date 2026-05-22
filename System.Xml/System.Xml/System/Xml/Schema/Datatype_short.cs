using System;

namespace System.Xml.Schema
{
	// Token: 0x0200020B RID: 523
	internal class Datatype_short : Datatype_int
	{
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x000890E4 File Offset: 0x000872E4
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_short.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x000890EB File Offset: 0x000872EB
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Short;
			}
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000890F0 File Offset: 0x000872F0
		internal override int Compare(object value1, object value2)
		{
			return ((short)value1).CompareTo(value2);
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x0008910C File Offset: 0x0008730C
		public override Type ValueType
		{
			get
			{
				return Datatype_short.atomicValueType;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x00089113 File Offset: 0x00087313
		internal override Type ListValueType
		{
			get
			{
				return Datatype_short.listValueType;
			}
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x0008911C File Offset: 0x0008731C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_short.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				short num;
				ex = XmlConvert.TryToInt16(s, out num);
				if (ex == null)
				{
					ex = Datatype_short.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009DE RID: 2526
		private static readonly Type atomicValueType = typeof(short);

		// Token: 0x040009DF RID: 2527
		private static readonly Type listValueType = typeof(short[]);

		// Token: 0x040009E0 RID: 2528
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(-32768m, 32767m);
	}
}
