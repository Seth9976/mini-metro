using System;

namespace System.Xml.Schema
{
	// Token: 0x02000217 RID: 535
	internal class Datatype_char : Datatype_anySimpleType
	{
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x0008975A File Offset: 0x0008795A
		public override Type ValueType
		{
			get
			{
				return Datatype_char.atomicValueType;
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x00089761 File Offset: 0x00087961
		internal override Type ListValueType
		{
			get
			{
				return Datatype_char.listValueType;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00089768 File Offset: 0x00087968
		internal override int Compare(object value1, object value2)
		{
			return ((char)value1).CompareTo(value2);
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x00089784 File Offset: 0x00087984
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			object obj;
			try
			{
				obj = XmlConvert.ToChar(s);
			}
			catch (XmlSchemaException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new XmlSchemaException(Res.GetString("The value '{0}' is invalid according to its data type.", new object[] { s }), ex2);
			}
			return obj;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000897DC File Offset: 0x000879DC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			char c;
			Exception ex = XmlConvert.TryToChar(s, out c);
			if (ex == null)
			{
				typedValue = c;
				return null;
			}
			return ex;
		}

		// Token: 0x040009F4 RID: 2548
		private static readonly Type atomicValueType = typeof(char);

		// Token: 0x040009F5 RID: 2549
		private static readonly Type listValueType = typeof(char[]);
	}
}
