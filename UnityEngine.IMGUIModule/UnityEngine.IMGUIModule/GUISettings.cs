using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000013 RID: 19
	[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
	[Serializable]
	public sealed class GUISettings
	{
		// Token: 0x04000072 RID: 114
		[SerializeField]
		private bool m_DoubleClickSelectsWord = true;

		// Token: 0x04000073 RID: 115
		[SerializeField]
		private bool m_TripleClickSelectsLine = true;

		// Token: 0x04000074 RID: 116
		[SerializeField]
		private Color m_CursorColor = Color.white;

		// Token: 0x04000075 RID: 117
		[SerializeField]
		private float m_CursorFlashSpeed = -1f;

		// Token: 0x04000076 RID: 118
		[SerializeField]
		private Color m_SelectionColor = new Color(0.5f, 0.5f, 1f);
	}
}
