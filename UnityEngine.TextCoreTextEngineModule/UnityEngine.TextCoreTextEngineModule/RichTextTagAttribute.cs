using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002A RID: 42
	internal struct RichTextTagAttribute
	{
		// Token: 0x040001FF RID: 511
		public int nameHashCode;

		// Token: 0x04000200 RID: 512
		public int valueHashCode;

		// Token: 0x04000201 RID: 513
		public TagValueType valueType;

		// Token: 0x04000202 RID: 514
		public int valueStartIndex;

		// Token: 0x04000203 RID: 515
		public int valueLength;

		// Token: 0x04000204 RID: 516
		public TagUnitType unitType;
	}
}
