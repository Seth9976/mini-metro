using System;

namespace System.Xml.Schema
{
	// Token: 0x020002AE RID: 686
	internal class IdRefNode
	{
		// Token: 0x06001F00 RID: 7936 RVA: 0x000A98E1 File Offset: 0x000A7AE1
		internal IdRefNode(IdRefNode next, string id, int lineNo, int linePos)
		{
			this.Id = id;
			this.LineNo = lineNo;
			this.LinePos = linePos;
			this.Next = next;
		}

		// Token: 0x04000D99 RID: 3481
		internal string Id;

		// Token: 0x04000D9A RID: 3482
		internal int LineNo;

		// Token: 0x04000D9B RID: 3483
		internal int LinePos;

		// Token: 0x04000D9C RID: 3484
		internal IdRefNode Next;
	}
}
