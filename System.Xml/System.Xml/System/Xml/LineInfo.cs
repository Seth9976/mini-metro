using System;

namespace System.Xml
{
	// Token: 0x020000B2 RID: 178
	internal struct LineInfo
	{
		// Token: 0x06000A7B RID: 2683 RVA: 0x0002DD49 File Offset: 0x0002BF49
		public LineInfo(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0002DD49 File Offset: 0x0002BF49
		public void Set(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x04000437 RID: 1079
		internal int lineNo;

		// Token: 0x04000438 RID: 1080
		internal int linePos;
	}
}
