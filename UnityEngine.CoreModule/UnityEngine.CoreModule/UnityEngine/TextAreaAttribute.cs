using System;

namespace UnityEngine
{
	// Token: 0x020000F2 RID: 242
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class TextAreaAttribute : PropertyAttribute
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0000DF66 File Offset: 0x0000C166
		public TextAreaAttribute(int minLines, int maxLines)
		{
			this.minLines = minLines;
			this.maxLines = maxLines;
		}

		// Token: 0x0400048C RID: 1164
		public readonly int minLines;

		// Token: 0x0400048D RID: 1165
		public readonly int maxLines;
	}
}
