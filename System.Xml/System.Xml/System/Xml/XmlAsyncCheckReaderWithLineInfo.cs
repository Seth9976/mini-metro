using System;

namespace System.Xml
{
	// Token: 0x0200003A RID: 58
	internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IXmlLineInfo
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x000065D0 File Offset: 0x000047D0
		public XmlAsyncCheckReaderWithLineInfo(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlLineInfo = (IXmlLineInfo)reader;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000065E5 File Offset: 0x000047E5
		public virtual bool HasLineInfo()
		{
			return this.readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x000065F2 File Offset: 0x000047F2
		public virtual int LineNumber
		{
			get
			{
				return this.readerAsIXmlLineInfo.LineNumber;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x000065FF File Offset: 0x000047FF
		public virtual int LinePosition
		{
			get
			{
				return this.readerAsIXmlLineInfo.LinePosition;
			}
		}

		// Token: 0x040000AA RID: 170
		private readonly IXmlLineInfo readerAsIXmlLineInfo;
	}
}
