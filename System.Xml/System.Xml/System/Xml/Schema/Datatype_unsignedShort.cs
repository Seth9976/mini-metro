using System;

namespace System.Xml.Schema
{
	// Token: 0x02000210 RID: 528
	internal class Datatype_unsignedShort : Datatype_unsignedInt
	{
		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x00089418 File Offset: 0x00087618
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedShort.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x0008941F File Offset: 0x0008761F
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedShort;
			}
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x00089424 File Offset: 0x00087624
		internal override int Compare(object value1, object value2)
		{
			return ((ushort)value1).CompareTo(value2);
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x00089440 File Offset: 0x00087640
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedShort.atomicValueType;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x00089447 File Offset: 0x00087647
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedShort.listValueType;
			}
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x00089450 File Offset: 0x00087650
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedShort.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ushort num;
				ex = XmlConvert.TryToUInt16(s, out num);
				if (ex == null)
				{
					ex = Datatype_unsignedShort.numeric10FacetsChecker.CheckValueFacets((int)num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040009EB RID: 2539
		private static readonly Type atomicValueType = typeof(ushort);

		// Token: 0x040009EC RID: 2540
		private static readonly Type listValueType = typeof(ushort[]);

		// Token: 0x040009ED RID: 2541
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 65535m);
	}
}
