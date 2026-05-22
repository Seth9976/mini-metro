using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000172 RID: 370
	public enum DictationCompletionCause
	{
		// Token: 0x0400057E RID: 1406
		Complete,
		// Token: 0x0400057F RID: 1407
		AudioQualityFailure,
		// Token: 0x04000580 RID: 1408
		Canceled,
		// Token: 0x04000581 RID: 1409
		TimeoutExceeded,
		// Token: 0x04000582 RID: 1410
		PauseLimitExceeded,
		// Token: 0x04000583 RID: 1411
		NetworkFailure,
		// Token: 0x04000584 RID: 1412
		MicrophoneUnavailable,
		// Token: 0x04000585 RID: 1413
		UnknownError
	}
}
