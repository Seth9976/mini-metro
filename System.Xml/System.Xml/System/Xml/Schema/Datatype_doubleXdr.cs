using System;

namespace System.Xml.Schema
{
	// Token: 0x02000213 RID: 531
	internal class Datatype_doubleXdr : Datatype_double
	{
		// Token: 0x06001925 RID: 6437 RVA: 0x000895C8 File Offset: 0x000877C8
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			double num;
			try
			{
				num = XmlConvert.ToDouble(s);
			}
			catch (Exception ex)
			{
				throw new XmlSchemaException(Res.GetString("The value '{0}' is invalid according to its data type.", new object[] { s }), ex);
			}
			if (double.IsInfinity(num) || double.IsNaN(num))
			{
				throw new XmlSchemaException("The value '{0}' is invalid according to its data type.", s);
			}
			return num;
		}
	}
}
