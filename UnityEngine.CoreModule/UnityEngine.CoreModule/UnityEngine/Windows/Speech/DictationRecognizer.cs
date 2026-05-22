using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x0200016A RID: 362
	public sealed class DictationRecognizer
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x00012258 File Offset: 0x00010458
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeHypothesisGeneratedEvent(string keyword)
		{
			DictationRecognizer.DictationHypothesisDelegate dictationHypothesis = this.DictationHypothesis;
			bool flag = dictationHypothesis != null;
			if (flag)
			{
				dictationHypothesis(keyword);
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00012280 File Offset: 0x00010480
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeResultGeneratedEvent(string keyword, ConfidenceLevel minimumConfidence)
		{
			DictationRecognizer.DictationResultDelegate dictationResult = this.DictationResult;
			bool flag = dictationResult != null;
			if (flag)
			{
				dictationResult(keyword, minimumConfidence);
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000122A8 File Offset: 0x000104A8
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeCompletedEvent(DictationCompletionCause cause)
		{
			DictationRecognizer.DictationCompletedDelegate dictationComplete = this.DictationComplete;
			bool flag = dictationComplete != null;
			if (flag)
			{
				dictationComplete(cause);
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000122D0 File Offset: 0x000104D0
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeErrorEvent(string error, int hresult)
		{
			DictationRecognizer.DictationErrorHandler dictationError = this.DictationError;
			bool flag = dictationError != null;
			if (flag)
			{
				dictationError(error, hresult);
			}
		}

		// Token: 0x04000564 RID: 1380
		private IntPtr m_Recognizer;

		// Token: 0x04000565 RID: 1381
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DictationRecognizer.DictationHypothesisDelegate DictationHypothesis;

		// Token: 0x04000566 RID: 1382
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private DictationRecognizer.DictationResultDelegate DictationResult;

		// Token: 0x04000567 RID: 1383
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DictationRecognizer.DictationCompletedDelegate DictationComplete;

		// Token: 0x04000568 RID: 1384
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DictationRecognizer.DictationErrorHandler DictationError;

		// Token: 0x0200016B RID: 363
		// (Invoke) Token: 0x060007B8 RID: 1976
		public delegate void DictationHypothesisDelegate(string text);

		// Token: 0x0200016C RID: 364
		// (Invoke) Token: 0x060007BA RID: 1978
		public delegate void DictationResultDelegate(string text, ConfidenceLevel confidence);

		// Token: 0x0200016D RID: 365
		// (Invoke) Token: 0x060007BC RID: 1980
		public delegate void DictationCompletedDelegate(DictationCompletionCause cause);

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x060007BE RID: 1982
		public delegate void DictationErrorHandler(string error, int hresult);
	}
}
