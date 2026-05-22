using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000228 RID: 552
	internal class DefaultGroupManager : IGroupManager
	{
		// Token: 0x06000DCE RID: 3534 RVA: 0x00037B40 File Offset: 0x00035D40
		public void Init(IGroupBox groupBox)
		{
			this.m_GroupBox = groupBox;
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x00037B4C File Offset: 0x00035D4C
		public void OnOptionSelectionChanged(IGroupBoxOption selectedOption)
		{
			bool flag = this.m_SelectedOption == selectedOption;
			if (!flag)
			{
				this.m_SelectedOption = selectedOption;
				foreach (IGroupBoxOption groupBoxOption in this.m_GroupOptions)
				{
					groupBoxOption.SetSelected(groupBoxOption == this.m_SelectedOption);
				}
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00037BC4 File Offset: 0x00035DC4
		public void RegisterOption(IGroupBoxOption option)
		{
			bool flag = !this.m_GroupOptions.Contains(option);
			if (flag)
			{
				this.m_GroupOptions.Add(option);
				this.m_GroupBox.OnOptionAdded(option);
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00037C01 File Offset: 0x00035E01
		public void UnregisterOption(IGroupBoxOption option)
		{
			this.m_GroupOptions.Remove(option);
			this.m_GroupBox.OnOptionRemoved(option);
		}

		// Token: 0x040006D1 RID: 1745
		private List<IGroupBoxOption> m_GroupOptions = new List<IGroupBoxOption>();

		// Token: 0x040006D2 RID: 1746
		private IGroupBoxOption m_SelectedOption;

		// Token: 0x040006D3 RID: 1747
		private IGroupBox m_GroupBox;
	}
}
