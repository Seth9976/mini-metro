using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000171 RID: 369
	public enum SpeechError
	{
		// Token: 0x04000573 RID: 1395
		NoError,
		// Token: 0x04000574 RID: 1396
		TopicLanguageNotSupported,
		// Token: 0x04000575 RID: 1397
		GrammarLanguageMismatch,
		// Token: 0x04000576 RID: 1398
		GrammarCompilationFailure,
		// Token: 0x04000577 RID: 1399
		AudioQualityFailure,
		// Token: 0x04000578 RID: 1400
		PauseLimitExceeded,
		// Token: 0x04000579 RID: 1401
		TimeoutExceeded,
		// Token: 0x0400057A RID: 1402
		NetworkFailure,
		// Token: 0x0400057B RID: 1403
		MicrophoneUnavailable,
		// Token: 0x0400057C RID: 1404
		UnknownError
	}
}
