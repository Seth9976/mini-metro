using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000174 RID: 372
	public struct PhraseRecognizedEventArgs
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x000122F6 File Offset: 0x000104F6
		internal PhraseRecognizedEventArgs(string text, ConfidenceLevel confidence, SemanticMeaning[] semanticMeanings, DateTime phraseStartTime, TimeSpan phraseDuration)
		{
			this.text = text;
			this.confidence = confidence;
			this.semanticMeanings = semanticMeanings;
			this.phraseStartTime = phraseStartTime;
			this.phraseDuration = phraseDuration;
		}

		// Token: 0x04000588 RID: 1416
		public readonly ConfidenceLevel confidence;

		// Token: 0x04000589 RID: 1417
		public readonly SemanticMeaning[] semanticMeanings;

		// Token: 0x0400058A RID: 1418
		public readonly string text;

		// Token: 0x0400058B RID: 1419
		public readonly DateTime phraseStartTime;

		// Token: 0x0400058C RID: 1420
		public readonly TimeSpan phraseDuration;
	}
}
