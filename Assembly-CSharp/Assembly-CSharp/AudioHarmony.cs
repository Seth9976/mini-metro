using System;
using System.Collections.Generic;
using Metro;

// Token: 0x020000C7 RID: 199
public class AudioHarmony
{
	// Token: 0x060006AE RID: 1710 RVA: 0x0002BCD2 File Offset: 0x00029ED2
	public AudioHarmony(List<string[]> sequences, string[] bassSequence, Dictionary<GameScreen, string[]> screenSequences)
	{
		this.sequences = sequences;
		this.bassSequence = bassSequence;
		this.screenSequences = screenSequences;
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0002BCF0 File Offset: 0x00029EF0
	public string GetNote(int noteOffset, int sequenceIndex)
	{
		string[] array = this.sequences[sequenceIndex % this.sequences.Count];
		return array[noteOffset % array.Length];
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0002BD20 File Offset: 0x00029F20
	public string GetBassNote(int noteOffset)
	{
		string[] array = this.bassSequence;
		if (array == null)
		{
			Debug.LogWarning("Bass Sequence is Null.", Array.Empty<object>());
			return null;
		}
		return array[noteOffset % array.Length];
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0002BD4F File Offset: 0x00029F4F
	public string[] GetScreenSequence(GameScreen screen)
	{
		if (!this.screenSequences.ContainsKey(screen))
		{
			return null;
		}
		return this.screenSequences[screen];
	}

	// Token: 0x040003F5 RID: 1013
	private List<string[]> sequences;

	// Token: 0x040003F6 RID: 1014
	private string[] bassSequence;

	// Token: 0x040003F7 RID: 1015
	private Dictionary<GameScreen, string[]> screenSequences;
}
