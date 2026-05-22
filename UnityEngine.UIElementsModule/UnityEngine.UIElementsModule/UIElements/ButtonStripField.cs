using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000070 RID: 112
	internal class ButtonStripField : BaseField<int>
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x00012EA9 File Offset: 0x000110A9
		public ButtonStripField()
			: base(null)
		{
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00012EBF File Offset: 0x000110BF
		public override void SetValueWithoutNotify(int newValue)
		{
			newValue = Mathf.Clamp(newValue, 0, this.m_Buttons.Count - 1);
			base.SetValueWithoutNotify(newValue);
			this.RefreshButtonsState();
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012EE8 File Offset: 0x000110E8
		private void RefreshButtonsState()
		{
			for (int i = 0; i < this.m_Buttons.Count; i++)
			{
				bool flag = i == this.value;
				if (flag)
				{
					this.m_Buttons[i].pseudoStates |= PseudoStates.Checked;
				}
				else
				{
					this.m_Buttons[i].pseudoStates &= ~PseudoStates.Checked;
				}
			}
		}

		// Token: 0x040001FC RID: 508
		private List<Button> m_Buttons = new List<Button>();

		// Token: 0x02000071 RID: 113
		public new class UxmlFactory : UxmlFactory<ButtonStripField, ButtonStripField.UxmlTraits>
		{
		}

		// Token: 0x02000072 RID: 114
		public new class UxmlTraits : BaseField<int>.UxmlTraits
		{
		}
	}
}
