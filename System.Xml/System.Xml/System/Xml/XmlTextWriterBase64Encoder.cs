using System;

namespace System.Xml
{
	// Token: 0x0200000B RID: 11
	internal class XmlTextWriterBase64Encoder : Base64Encoder
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002668 File Offset: 0x00000868
		internal XmlTextWriterBase64Encoder(XmlTextEncoder xmlTextEncoder)
		{
			this.xmlTextEncoder = xmlTextEncoder;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002677 File Offset: 0x00000877
		internal override void WriteChars(char[] chars, int index, int count)
		{
			this.xmlTextEncoder.WriteRaw(chars, index, count);
		}

		// Token: 0x04000017 RID: 23
		private XmlTextEncoder xmlTextEncoder;
	}
}
