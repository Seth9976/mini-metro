using System;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	public sealed class GUILayoutOption
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00003E9E File Offset: 0x0000209E
		internal GUILayoutOption(GUILayoutOption.Type type, object value)
		{
			this.type = type;
			this.value = value;
		}

		// Token: 0x04000059 RID: 89
		internal GUILayoutOption.Type type;

		// Token: 0x0400005A RID: 90
		internal object value;

		// Token: 0x02000010 RID: 16
		internal enum Type
		{
			// Token: 0x0400005C RID: 92
			fixedWidth,
			// Token: 0x0400005D RID: 93
			fixedHeight,
			// Token: 0x0400005E RID: 94
			minWidth,
			// Token: 0x0400005F RID: 95
			maxWidth,
			// Token: 0x04000060 RID: 96
			minHeight,
			// Token: 0x04000061 RID: 97
			maxHeight,
			// Token: 0x04000062 RID: 98
			stretchWidth,
			// Token: 0x04000063 RID: 99
			stretchHeight,
			// Token: 0x04000064 RID: 100
			alignStart,
			// Token: 0x04000065 RID: 101
			alignMiddle,
			// Token: 0x04000066 RID: 102
			alignEnd,
			// Token: 0x04000067 RID: 103
			alignJustify,
			// Token: 0x04000068 RID: 104
			equalSize,
			// Token: 0x04000069 RID: 105
			spacing
		}
	}
}
