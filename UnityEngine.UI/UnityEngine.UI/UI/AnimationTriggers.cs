using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class AnimationTriggers
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public string normalTrigger
		{
			get
			{
				return this.m_NormalTrigger;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public string highlightedTrigger
		{
			get
			{
				return this.m_HighlightedTrigger;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002060 File Offset: 0x00000260
		public string pressedTrigger
		{
			get
			{
				return this.m_PressedTrigger;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002068 File Offset: 0x00000268
		public string selectedTrigger
		{
			get
			{
				return this.m_SelectedTrigger;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002070 File Offset: 0x00000270
		public string disabledTrigger
		{
			get
			{
				return this.m_DisabledTrigger;
			}
		}

		// Token: 0x04000001 RID: 1
		private const string kDefaultNormalAnimName = "Normal";

		// Token: 0x04000002 RID: 2
		private const string kDefaultHighlightedAnimName = "Highlighted";

		// Token: 0x04000003 RID: 3
		private const string kDefaultPressedAnimName = "Pressed";

		// Token: 0x04000004 RID: 4
		private const string kDefaultSelectedAnimName = "Selected";

		// Token: 0x04000005 RID: 5
		private const string kDefaultDisabledAnimName = "Disabled";

		// Token: 0x04000006 RID: 6
		[FormerlySerializedAs("normalTrigger")]
		[SerializeField]
		private string m_NormalTrigger = "Normal";

		// Token: 0x04000007 RID: 7
		[FormerlySerializedAs("highlightedTrigger")]
		[SerializeField]
		private string m_HighlightedTrigger = "Highlighted";

		// Token: 0x04000008 RID: 8
		[SerializeField]
		[FormerlySerializedAs("pressedTrigger")]
		private string m_PressedTrigger = "Pressed";

		// Token: 0x04000009 RID: 9
		[SerializeField]
		[FormerlySerializedAs("m_HighlightedTrigger")]
		private string m_SelectedTrigger = "Selected";

		// Token: 0x0400000A RID: 10
		[SerializeField]
		[FormerlySerializedAs("disabledTrigger")]
		private string m_DisabledTrigger = "Disabled";
	}
}
