using System;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	public class GUILayout
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00003E60 File Offset: 0x00002060
		public static GUILayoutOption Width(float width)
		{
			return new GUILayoutOption(GUILayoutOption.Type.fixedWidth, width);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003E80 File Offset: 0x00002080
		public static GUILayoutOption Height(float height)
		{
			return new GUILayoutOption(GUILayoutOption.Type.fixedHeight, height);
		}
	}
}
