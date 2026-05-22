using System;

namespace System.Xml.Schema
{
	// Token: 0x02000215 RID: 533
	internal class Datatype_QNameXdr : Datatype_anySimpleType
	{
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x00027C45 File Offset: 0x00025E45
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.QName;
			}
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000896A0 File Offset: 0x000878A0
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			if (s == null || s.Length == 0)
			{
				throw new XmlSchemaException("The attribute value cannot be empty.", string.Empty);
			}
			if (nsmgr == null)
			{
				throw new ArgumentNullException("nsmgr");
			}
			object obj;
			try
			{
				string text;
				obj = XmlQualifiedName.Parse(s.Trim(), nsmgr, out text);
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

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x00089724 File Offset: 0x00087924
		public override Type ValueType
		{
			get
			{
				return Datatype_QNameXdr.atomicValueType;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x0008972B File Offset: 0x0008792B
		internal override Type ListValueType
		{
			get
			{
				return Datatype_QNameXdr.listValueType;
			}
		}

		// Token: 0x040009F2 RID: 2546
		private static readonly Type atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x040009F3 RID: 2547
		private static readonly Type listValueType = typeof(XmlQualifiedName[]);
	}
}
