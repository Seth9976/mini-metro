using System;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000056 RID: 86
	internal class Level2Map
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00003C61 File Offset: 0x00001E61
		public Level2Map(byte source, byte replace)
		{
			this.Source = source;
			this.Replace = replace;
		}

		// Token: 0x04000150 RID: 336
		public byte Source;

		// Token: 0x04000151 RID: 337
		public byte Replace;
	}
}
