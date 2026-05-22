using System;

namespace GAudio
{
	// Token: 0x02000472 RID: 1138
	public interface IGATPulseClient
	{
		// Token: 0x06002D6A RID: 11626
		void OnPulse(IGATPulseInfo pulseInfo);

		// Token: 0x06002D6B RID: 11627
		void PulseStepsDidChange(bool[] newSteps);
	}
}
