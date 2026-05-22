using System;
using System.Diagnostics;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002B RID: 43
	[DebuggerDisplay("Unicode ({unicode})  '{(char)unicode}'")]
	internal struct TextProcessingElement
	{
		// Token: 0x04000205 RID: 517
		public TextProcessingElementType elementType;

		// Token: 0x04000206 RID: 518
		public uint unicode;

		// Token: 0x04000207 RID: 519
		public int stringIndex;

		// Token: 0x04000208 RID: 520
		public int length;
	}
}
