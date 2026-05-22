using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200000D RID: 13
	internal struct Extents
	{
		// Token: 0x06000093 RID: 147 RVA: 0x000061CC File Offset: 0x000043CC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Min (",
				this.min.x.ToString("f2"),
				", ",
				this.min.y.ToString("f2"),
				")   Max (",
				this.max.x.ToString("f2"),
				", ",
				this.max.y.ToString("f2"),
				")"
			});
		}

		// Token: 0x04000072 RID: 114
		public Vector2 min;

		// Token: 0x04000073 RID: 115
		public Vector2 max;
	}
}
