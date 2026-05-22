using System;

namespace System.Xml
{
	// Token: 0x020000B0 RID: 176
	internal class ReaderPositionInfo : PositionInfo
	{
		// Token: 0x06000A74 RID: 2676 RVA: 0x0002DD13 File Offset: 0x0002BF13
		public ReaderPositionInfo(IXmlLineInfo lineInfo)
		{
			this.lineInfo = lineInfo;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0002DD22 File Offset: 0x0002BF22
		public override bool HasLineInfo()
		{
			return this.lineInfo.HasLineInfo();
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0002DD2F File Offset: 0x0002BF2F
		public override int LineNumber
		{
			get
			{
				return this.lineInfo.LineNumber;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x0002DD3C File Offset: 0x0002BF3C
		public override int LinePosition
		{
			get
			{
				return this.lineInfo.LinePosition;
			}
		}

		// Token: 0x04000436 RID: 1078
		private IXmlLineInfo lineInfo;
	}
}
