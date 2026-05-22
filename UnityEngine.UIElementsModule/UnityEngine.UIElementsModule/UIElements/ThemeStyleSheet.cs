using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000302 RID: 770
	[HelpURL("UIE-tss")]
	[Serializable]
	public class ThemeStyleSheet : StyleSheet
	{
		// Token: 0x06001589 RID: 5513 RVA: 0x0005C9DF File Offset: 0x0005ABDF
		internal override void OnEnable()
		{
			base.isDefaultStyleSheet = true;
			base.OnEnable();
		}
	}
}
