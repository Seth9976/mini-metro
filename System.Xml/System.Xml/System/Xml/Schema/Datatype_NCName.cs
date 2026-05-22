using System;

namespace System.Xml.Schema
{
	// Token: 0x02000201 RID: 513
	internal class Datatype_NCName : Datatype_Name
	{
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x00088CF4 File Offset: 0x00086EF4
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NCName;
			}
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00088CF8 File Offset: 0x00086EF8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.stringFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ex = DatatypeImplementation.stringFacetsChecker.CheckValueFacets(s, this);
				if (ex == null)
				{
					nameTable.Add(s);
					typedValue = s;
					return null;
				}
			}
			return ex;
		}
	}
}
