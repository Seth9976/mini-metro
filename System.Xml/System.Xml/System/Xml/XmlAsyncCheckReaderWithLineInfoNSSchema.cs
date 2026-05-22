using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200003C RID: 60
	internal class XmlAsyncCheckReaderWithLineInfoNSSchema : XmlAsyncCheckReaderWithLineInfoNS, IXmlSchemaInfo
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0000664B File Offset: 0x0000484B
		public XmlAsyncCheckReaderWithLineInfoNSSchema(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlSchemaInfo = (IXmlSchemaInfo)reader;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00006660 File Offset: 0x00004860
		XmlSchemaValidity IXmlSchemaInfo.Validity
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.Validity;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000666D File Offset: 0x0000486D
		bool IXmlSchemaInfo.IsDefault
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.IsDefault;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000667A File Offset: 0x0000487A
		bool IXmlSchemaInfo.IsNil
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.IsNil;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00006687 File Offset: 0x00004887
		XmlSchemaSimpleType IXmlSchemaInfo.MemberType
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.MemberType;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00006694 File Offset: 0x00004894
		XmlSchemaType IXmlSchemaInfo.SchemaType
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.SchemaType;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000066A1 File Offset: 0x000048A1
		XmlSchemaElement IXmlSchemaInfo.SchemaElement
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.SchemaElement;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000066AE File Offset: 0x000048AE
		XmlSchemaAttribute IXmlSchemaInfo.SchemaAttribute
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.SchemaAttribute;
			}
		}

		// Token: 0x040000AC RID: 172
		private readonly IXmlSchemaInfo readerAsIXmlSchemaInfo;
	}
}
