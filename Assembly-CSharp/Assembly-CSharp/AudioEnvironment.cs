using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x020000BE RID: 190
public class AudioEnvironment
{
	// Token: 0x060005FE RID: 1534 RVA: 0x00029D64 File Offset: 0x00027F64
	public AudioEnvironment(AudioLoadout loadout, City city, Menu menu = null)
	{
		AudioEnvironment.Instance = this;
		this.loadout = loadout;
		this.City = city;
		this.Menu = menu;
		this.loadout.Activate(this);
		this.oldLineGains = new float[city.Definition.LineCount];
		this.lineGains = new float[city.Definition.LineCount];
		for (int i = 0; i < city.Definition.LineCount; i++)
		{
			this.lineGains[i] = 1f;
		}
		this.selectedLineIndex = -1;
		this.editingLineIndex = -1;
		this.gainChangeTime = -1f;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00029E27 File Offset: 0x00028027
	public void AddVoice(AudioSample voice)
	{
		if (voice != null)
		{
			this.voices.Add(voice);
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000600 RID: 1536 RVA: 0x00029E38 File Offset: 0x00028038
	// (set) Token: 0x06000601 RID: 1537 RVA: 0x00029E40 File Offset: 0x00028040
	public City City { get; private set; }

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000602 RID: 1538 RVA: 0x00029E49 File Offset: 0x00028049
	// (set) Token: 0x06000603 RID: 1539 RVA: 0x00029E51 File Offset: 0x00028051
	public Menu Menu { get; private set; }

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000604 RID: 1540 RVA: 0x00029E5C File Offset: 0x0002805C
	public int CityLinkCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.City.LineCount; i++)
			{
				num += this.City.GetLine(i).LiveLinkCount;
			}
			return num;
		}
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x00029E98 File Offset: 0x00028098
	public void Reset()
	{
		this.lineNotes.Clear();
		this.recycledLineNotes.Clear();
		this.BassIndex = 0;
		this.WeekIndex = 0;
		this.voices.Clear();
		this.loadout.Reset();
		this.IsGainDynamic = false;
		for (int i = 0; i < this.lineGains.Length; i++)
		{
			this.lineGains[i] = 1f;
		}
		this.selectedLineIndex = -1;
		this.editingLineIndex = -1;
		this.gainChangeTime = -1f;
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00029F1F File Offset: 0x0002811F
	public void Deactivate()
	{
		this.loadout.Deactivate();
		this.loadout = null;
		this.City = null;
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x00029F3A File Offset: 0x0002813A
	public void Pause()
	{
		this.loadout.Pause();
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x00029F48 File Offset: 0x00028148
	public void Update(TimeInterval time)
	{
		int i = 0;
		while (i < this.voices.Count)
		{
			if (this.voices[i].CanRecycle)
			{
				this.voices.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
		if (this.loadout != null)
		{
			this.loadout.Update();
		}
		int num = -1;
		int num2 = -1;
		if (this.City != null)
		{
			Game game = this.City.Game;
			if (game != null && game.LineBuilder.Line != null)
			{
				num = game.LineBuilder.Line.Index;
			}
			for (int j = 0; j < this.City.LineCount; j++)
			{
				Line line = this.City.GetLine(j);
				if (line.IsSelected)
				{
					num2 = line.Index;
					break;
				}
			}
		}
		if (num != this.editingLineIndex || num2 != this.selectedLineIndex)
		{
			this.editingLineIndex = num;
			this.selectedLineIndex = num2;
			Array.Copy(this.lineGains, this.oldLineGains, this.lineGains.Length);
			this.gainChangeTime = 0.25f;
		}
		if (this.gainChangeTime > 0f)
		{
			this.gainChangeTime -= time.UnsyncedDelta;
			if (this.gainChangeTime < 0f)
			{
				this.gainChangeTime = 0f;
			}
			float num3 = this.gainChangeTime / 0.25f;
			for (int k = 0; k < this.lineGains.Length; k++)
			{
				float num4 = 1f;
				if (this.editingLineIndex != -1)
				{
					num4 = ((k != this.editingLineIndex) ? 0.35f : num4);
				}
				if (this.selectedLineIndex != -1)
				{
					num4 = ((k != this.selectedLineIndex) ? 0.25f : num4);
				}
				this.lineGains[k] = this.oldLineGains[k] * num3 + num4 * (1f - num3);
			}
		}
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000609 RID: 1545 RVA: 0x0002A11C File Offset: 0x0002831C
	public float PeepPulsePeriod
	{
		get
		{
			if (this.loadout != null)
			{
				return this.loadout.PeepPulsePeriod;
			}
			return 0.5f;
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x0600060A RID: 1546 RVA: 0x0002A137 File Offset: 0x00028337
	public int PeepPulseStepCount
	{
		get
		{
			if (this.loadout != null)
			{
				return this.loadout.PeepPulseStepCount;
			}
			return 2;
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x0600060B RID: 1547 RVA: 0x0002A14E File Offset: 0x0002834E
	public int PeepPulseRhythm
	{
		get
		{
			if (this.loadout != null)
			{
				return this.loadout.PeepPulseRhythm;
			}
			return 2;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x0600060C RID: 1548 RVA: 0x0002A165 File Offset: 0x00028365
	// (set) Token: 0x0600060D RID: 1549 RVA: 0x0002A16D File Offset: 0x0002836D
	public bool IsGainDynamic { get; set; }

	// Token: 0x0600060E RID: 1550 RVA: 0x00004B87 File Offset: 0x00002D87
	public void FadeOut()
	{
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x0002A178 File Offset: 0x00028378
	public void RecycleLineNote(int lineIndex)
	{
		if (lineIndex >= this.lineNotes.Count)
		{
			return;
		}
		if (this.lineNotes[lineIndex] == -1)
		{
			return;
		}
		this.recycledLineNotes.Add(this.lineNotes[lineIndex]);
		this.lineNotes[lineIndex] = -1;
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x0002A1C8 File Offset: 0x000283C8
	public void UpdateLineNote(int lineIndex)
	{
		int sequenceAssignment = this.loadout.GetSequenceAssignment(lineIndex);
		while (this.lineNotes.Count <= lineIndex)
		{
			this.lineNotes.Add(-1);
		}
		if (this.recycledLineNotes.Count > 0)
		{
			this.lineNotes[lineIndex] = this.recycledLineNotes[0];
			this.recycledLineNotes.RemoveAt(0);
			return;
		}
		int num = 0;
		for (int i = 0; i < this.lineNotes.Count; i++)
		{
			int num2 = this.lineNotes[i];
			if (num2 != -1 && this.loadout.GetSequenceAssignment(i) == sequenceAssignment)
			{
				num = Mathf.Max(num, num2 + 1);
			}
		}
		this.lineNotes[lineIndex] = num;
		if (this.loadout.PedalingBass && sequenceAssignment == 0)
		{
			this.BassIndex = this.lineNotes[this.GetStablestLineIndex(lineIndex)];
		}
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x0002A2A8 File Offset: 0x000284A8
	public string GetBassNote()
	{
		AudioHarmony harmony = this.loadout.GetHarmony(this.WeekIndex);
		if (harmony == null)
		{
			global::Metro.Debug.LogWarning("GetBassNote() : harmony is null.", Array.Empty<object>());
			return null;
		}
		string text = harmony.GetBassNote(this.BassIndex);
		if (text != null && this.Transposition != 0)
		{
			text = Note.Transpose(text, this.Transposition, true);
		}
		if (text == null)
		{
			global::Metro.Debug.LogWarning("GetBassNote() : note is null.", Array.Empty<object>());
		}
		return text;
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x0002A314 File Offset: 0x00028514
	public string GetLineNote(int lineIndex)
	{
		AudioHarmony harmony = this.loadout.GetHarmony(this.WeekIndex);
		if (harmony == null)
		{
			return null;
		}
		if (lineIndex >= this.lineNotes.Count || this.lineNotes[lineIndex] == -1)
		{
			this.UpdateLineNote(lineIndex);
		}
		int num = this.lineNotes[lineIndex];
		int sequenceAssignment = this.loadout.GetSequenceAssignment(lineIndex);
		string text = harmony.GetNote(num, sequenceAssignment);
		if (this.Transposition != 0)
		{
			text = Note.Transpose(text, this.Transposition, false);
		}
		return text;
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x0002A398 File Offset: 0x00028598
	public string GetSecondaryNote(int lineIndex)
	{
		AudioHarmony harmony = this.loadout.GetHarmony(this.WeekIndex);
		if (harmony == null)
		{
			return null;
		}
		int num = this.BassIndex + this.loadout.GetStaticSequenceOffset(lineIndex);
		int sequenceAssignment = this.loadout.GetSequenceAssignment(lineIndex);
		string text = harmony.GetNote(num, sequenceAssignment);
		if (this.Transposition != 0)
		{
			text = Note.Transpose(text, this.Transposition, false);
		}
		return text;
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0002A3FD File Offset: 0x000285FD
	public float GetLineGain(int lineIndex)
	{
		return this.lineGains[lineIndex];
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x0002A408 File Offset: 0x00028608
	public string[] GetScreenSequence(GameScreen screen)
	{
		AudioHarmony harmony = this.loadout.GetHarmony(this.WeekIndex);
		if (harmony == null)
		{
			return null;
		}
		string[] screenSequence = harmony.GetScreenSequence(screen);
		if (screenSequence == null)
		{
			return null;
		}
		string[] array = new string[screenSequence.Length];
		screenSequence.CopyTo(array, 0);
		if (this.Transposition != 0)
		{
			for (int i = 0; i < screenSequence.Length; i++)
			{
				array[i] = Note.Transpose(screenSequence[i], this.Transposition, i == 0);
			}
		}
		return array;
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x0002A476 File Offset: 0x00028676
	public float GetNoteTiming(int pulseIndex, AudioEventType eventType, StationType stationType, bool isTransfer)
	{
		if (this.loadout == null)
		{
			return 0f;
		}
		return this.loadout.GetNoteTiming(pulseIndex, eventType, stationType, isTransfer);
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x0002A498 File Offset: 0x00028698
	public void LimitVoices(double fadeTime, int voiceLimit = -1)
	{
		voiceLimit = ((voiceLimit > 0) ? voiceLimit : this.City.LineCount);
		if (this.voices.Count >= voiceLimit && this.voices.Count > 0)
		{
			if (fadeTime < 0.001)
			{
				this.voices[0].ElegantStop();
			}
			else
			{
				this.voices[0].FadeOutAndStop(fadeTime);
			}
			this.voices.RemoveAt(0);
		}
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x0002A514 File Offset: 0x00028714
	public int GetStablestLineIndex(int lineIndexInSequence)
	{
		if (this.lineNotes.Count == 0)
		{
			return -1;
		}
		int sequenceAssignment = this.loadout.GetSequenceAssignment(lineIndexInSequence);
		int num = int.MaxValue;
		int num2 = 0;
		for (int i = 0; i < this.lineNotes.Count; i++)
		{
			int num3 = this.lineNotes[i];
			if (num3 != -1 && this.loadout.GetSequenceAssignment(i) == sequenceAssignment)
			{
				num = Mathf.Min(num, num3);
				if (num3 == num)
				{
					num2 = i;
				}
			}
		}
		return num2;
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x0002A590 File Offset: 0x00028790
	private void LogLineNotes()
	{
		string text = "";
		for (int i = 0; i < this.lineNotes.Count; i++)
		{
			if (this.lineNotes[i] != -1)
			{
				if (text.Length > 0)
				{
					text += ", ";
				}
				text += string.Format("{0} = {1} ({2})", i, this.lineNotes[i], this.GetLineNote(i));
			}
		}
		global::Metro.Debug.LogWarning("Notes: [{0}], Bass: {1}", new object[] { text, this.BassIndex });
	}

	// Token: 0x04000348 RID: 840
	private List<int> lineNotes = new List<int>();

	// Token: 0x04000349 RID: 841
	private List<int> recycledLineNotes = new List<int>();

	// Token: 0x0400034A RID: 842
	private List<AudioSample> voices = new List<AudioSample>();

	// Token: 0x0400034B RID: 843
	public int BassIndex;

	// Token: 0x0400034C RID: 844
	public int WeekIndex;

	// Token: 0x0400034D RID: 845
	public int Transposition;

	// Token: 0x0400034E RID: 846
	private float[] oldLineGains;

	// Token: 0x0400034F RID: 847
	private float[] lineGains;

	// Token: 0x04000350 RID: 848
	private int selectedLineIndex;

	// Token: 0x04000351 RID: 849
	private int editingLineIndex;

	// Token: 0x04000352 RID: 850
	private float gainChangeTime;

	// Token: 0x04000353 RID: 851
	public static AudioEnvironment Instance;

	// Token: 0x04000354 RID: 852
	public AudioLoadout loadout;
}
