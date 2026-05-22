using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000165 RID: 357
	public static class PhraseRecognitionSystem
	{
		// Token: 0x060007A9 RID: 1961 RVA: 0x00012110 File Offset: 0x00010310
		[RequiredByNativeCode]
		private static void PhraseRecognitionSystem_InvokeErrorEvent(SpeechError errorCode)
		{
			PhraseRecognitionSystem.ErrorDelegate onError = PhraseRecognitionSystem.OnError;
			bool flag = onError != null;
			if (flag)
			{
				onError(errorCode);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00012134 File Offset: 0x00010334
		[RequiredByNativeCode]
		private static void PhraseRecognitionSystem_InvokeStatusChangedEvent(SpeechSystemStatus status)
		{
			PhraseRecognitionSystem.StatusDelegate onStatusChanged = PhraseRecognitionSystem.OnStatusChanged;
			bool flag = onStatusChanged != null;
			if (flag)
			{
				onStatusChanged(status);
			}
		}

		// Token: 0x04000560 RID: 1376
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static PhraseRecognitionSystem.ErrorDelegate OnError;

		// Token: 0x04000561 RID: 1377
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static PhraseRecognitionSystem.StatusDelegate OnStatusChanged;

		// Token: 0x02000166 RID: 358
		// (Invoke) Token: 0x060007AC RID: 1964
		public delegate void ErrorDelegate(SpeechError errorCode);

		// Token: 0x02000167 RID: 359
		// (Invoke) Token: 0x060007AE RID: 1966
		public delegate void StatusDelegate(SpeechSystemStatus status);
	}
}
