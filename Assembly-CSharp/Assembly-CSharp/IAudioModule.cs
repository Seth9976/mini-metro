using System;

// Token: 0x020000D3 RID: 211
public interface IAudioModule
{
	// Token: 0x0600070C RID: 1804
	void Activate(AudioEnvironment environment);

	// Token: 0x0600070D RID: 1805
	void Deactivate();

	// Token: 0x0600070E RID: 1806
	void Pause();

	// Token: 0x0600070F RID: 1807
	void Reset();

	// Token: 0x06000710 RID: 1808
	void UpdateModule();
}
