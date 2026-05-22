using System;

namespace System.Net.Mime
{
	// Token: 0x020005DF RID: 1503
	internal class Base64WriteStateInfo : WriteStateInfoBase
	{
		// Token: 0x06002841 RID: 10305 RVA: 0x0009F229 File Offset: 0x0009D429
		internal Base64WriteStateInfo()
		{
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x0009F231 File Offset: 0x0009D431
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x0009F239 File Offset: 0x0009D439
		internal int Padding { get; set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x0009F242 File Offset: 0x0009D442
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x0009F24A File Offset: 0x0009D44A
		internal byte LastBits { get; set; }
	}
}
