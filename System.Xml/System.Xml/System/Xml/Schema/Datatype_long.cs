using System;

namespace System.Xml.Schema
{
	// Token: 0x02000209 RID: 521
	internal class Datatype_long : Datatype_integer
	{
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x00088F48 File Offset: 0x00087148
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_long.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x00088F4F File Offset: 0x0008714F
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Long;
			}
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x00088F54 File Offset: 0x00087154
		internal override int Compare(object value1, object value2)
		{
			return ((long)value1).CompareTo(value2);
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x00088F70 File Offset: 0x00087170
		public override Type ValueType
		{
			get
			{
				return Datatype_long.atomicValueType;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x00088F77 File Offset: 0x00087177
		internal override Type ListValueType
		{
			get
			{
				return Datatype_long.listValueType;
			}
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00088F80 File Offset: 0x00087180
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_long.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				long num;
				ex = XmlConvert.TryToInt64(s, out num);
				if (ex == null)
				{
					ex = Datatype_long.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009D8 RID: 2520
		private static readonly Type atomicValueType = typeof(long);

		// Token: 0x040009D9 RID: 2521
		private static readonly Type listValueType = typeof(long[]);

		// Token: 0x040009DA RID: 2522
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(-9223372036854775808m, 9223372036854775807m);
	}
}
