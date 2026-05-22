using System;

namespace Mono.Xml
{
	// Token: 0x0200004C RID: 76
	internal class SmallXmlParserException : SystemException
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00003837 File Offset: 0x00001A37
		public SmallXmlParserException(string msg, int line, int column)
			: base(string.Format("{0}. At ({1},{2})", msg, line, column))
		{
			this.line = line;
			this.column = column;
		}

		// Token: 0x04000139 RID: 313
		private int line;

		// Token: 0x0400013A RID: 314
		private int column;
	}
}
