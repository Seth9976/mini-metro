using System;

namespace System.Xml
{
	// Token: 0x0200000A RID: 10
	internal class XmlRawWriterBase64Encoder : Base64Encoder
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002649 File Offset: 0x00000849
		internal XmlRawWriterBase64Encoder(XmlRawWriter rawWriter)
		{
			this.rawWriter = rawWriter;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002658 File Offset: 0x00000858
		internal override void WriteChars(char[] chars, int index, int count)
		{
			this.rawWriter.WriteRaw(chars, index, count);
		}

		// Token: 0x04000016 RID: 22
		private XmlRawWriter rawWriter;
	}
}
