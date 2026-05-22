using System;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x020000F2 RID: 242
	internal class IfState
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0003AA23 File Offset: 0x00038C23
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x0003AA2B File Offset: 0x00038C2B
		internal Label EndIf
		{
			get
			{
				return this.endIf;
			}
			set
			{
				this.endIf = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0003AA34 File Offset: 0x00038C34
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x0003AA3C File Offset: 0x00038C3C
		internal Label ElseBegin
		{
			get
			{
				return this.elseBegin;
			}
			set
			{
				this.elseBegin = value;
			}
		}

		// Token: 0x04000595 RID: 1429
		private Label elseBegin;

		// Token: 0x04000596 RID: 1430
		private Label endIf;
	}
}
