using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000227 RID: 551
	internal interface IGroupManager
	{
		// Token: 0x06000DCA RID: 3530
		void Init(IGroupBox groupBox);

		// Token: 0x06000DCB RID: 3531
		void OnOptionSelectionChanged(IGroupBoxOption selectedOption);

		// Token: 0x06000DCC RID: 3532
		void RegisterOption(IGroupBoxOption option);

		// Token: 0x06000DCD RID: 3533
		void UnregisterOption(IGroupBoxOption option);
	}
}
