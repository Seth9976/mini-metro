using System;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x020000F0 RID: 240
	internal class ForState
	{
		// Token: 0x06000D1B RID: 3355 RVA: 0x0003A9DE File Offset: 0x00038BDE
		internal ForState(LocalBuilder indexVar, Label beginLabel, Label testLabel, object end)
		{
			this.indexVar = indexVar;
			this.beginLabel = beginLabel;
			this.testLabel = testLabel;
			this.end = end;
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0003AA03 File Offset: 0x00038C03
		internal LocalBuilder Index
		{
			get
			{
				return this.indexVar;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0003AA0B File Offset: 0x00038C0B
		internal Label BeginLabel
		{
			get
			{
				return this.beginLabel;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x0003AA13 File Offset: 0x00038C13
		internal Label TestLabel
		{
			get
			{
				return this.testLabel;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0003AA1B File Offset: 0x00038C1B
		internal object End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x0400058A RID: 1418
		private LocalBuilder indexVar;

		// Token: 0x0400058B RID: 1419
		private Label beginLabel;

		// Token: 0x0400058C RID: 1420
		private Label testLabel;

		// Token: 0x0400058D RID: 1421
		private object end;
	}
}
