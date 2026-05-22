using System;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x0200000E RID: 14
	[UsedByNativeCode]
	internal struct GlyphMarshallingStruct
	{
		// Token: 0x04000067 RID: 103
		public uint index;

		// Token: 0x04000068 RID: 104
		public GlyphMetrics metrics;

		// Token: 0x04000069 RID: 105
		public GlyphRect glyphRect;

		// Token: 0x0400006A RID: 106
		public float scale;

		// Token: 0x0400006B RID: 107
		public int atlasIndex;

		// Token: 0x0400006C RID: 108
		public GlyphClassDefinitionType classDefinitionType;
	}
}
