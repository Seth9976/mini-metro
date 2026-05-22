using System;
using System.Collections.Generic;
using Metro;

// Token: 0x020000D9 RID: 217
public class Accompaniment : Playback
{
	// Token: 0x17000190 RID: 400
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x0002E7B7 File Offset: 0x0002C9B7
	// (set) Token: 0x0600073C RID: 1852 RVA: 0x0002E7BF File Offset: 0x0002C9BF
	public int ChordTone_Pulse { get; set; }

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x0600073D RID: 1853 RVA: 0x0002E7C8 File Offset: 0x0002C9C8
	// (set) Token: 0x0600073E RID: 1854 RVA: 0x0002E7D0 File Offset: 0x0002C9D0
	public float Chord_Gain { get; set; }

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x0600073F RID: 1855 RVA: 0x0002E7D9 File Offset: 0x0002C9D9
	// (set) Token: 0x06000740 RID: 1856 RVA: 0x0002E7E1 File Offset: 0x0002C9E1
	public bool PlayChords_GameOver { get; set; }

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000741 RID: 1857 RVA: 0x0002E7EA File Offset: 0x0002C9EA
	// (set) Token: 0x06000742 RID: 1858 RVA: 0x0002E7F2 File Offset: 0x0002C9F2
	public bool PlayChords_WeekOver { get; set; }

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000743 RID: 1859 RVA: 0x0002E7FB File Offset: 0x0002C9FB
	// (set) Token: 0x06000744 RID: 1860 RVA: 0x0002E803 File Offset: 0x0002CA03
	public float Bass_Gain { get; set; }

	// Token: 0x06000745 RID: 1861 RVA: 0x0002E80C File Offset: 0x0002CA0C
	public Accompaniment(AudioEventFilter filter, bool isImportant)
		: base(filter, isImportant)
	{
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x0002E818 File Offset: 0x0002CA18
	protected override void OnPulse()
	{
		if (base.GetCityLinkCount() == 0 || !base.GetEvents(0))
		{
			return;
		}
		AudioEventType type = this.audioEvents[0].Type;
		if (type <= AudioEventType.StationMutate)
		{
			if (type == AudioEventType.StationSpawn || type == AudioEventType.StationMutate)
			{
				this.PlayBass(null);
			}
		}
		else if (type != AudioEventType.GameOver)
		{
			if (type != AudioEventType.NewAsset)
			{
				if (type == AudioEventType.StartGame)
				{
					this.PlayBass(null);
					for (int i = 0; i < 6; i++)
					{
						AudioPlayer.PlayStatic("chordTone_" + base.GetCurrentNote(i, 0), base.IsImportant, this.GetPanLtoR(i, 6), this.time + this.master.PulseDuration / (double)this.ChordTone_Pulse * (double)i, this.Chord_Gain, base.GetPitch(), 0.0);
					}
				}
			}
			else
			{
				this.PlayScreen(GameScreen.NewAsset);
				AudioPlayer.PlayStatic("perc_kick", base.IsImportant, 0.5f, this.time, 1f, 1f, 0.0);
			}
		}
		else
		{
			this.PlayScreen(GameScreen.GameOver);
		}
		this.audioEvents.Clear();
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0002E954 File Offset: 0x0002CB54
	private void PlayBass(string note = null)
	{
		if (this.Environment.City.Game != null && this.Environment.City.Game.IsEditModeActive)
		{
			return;
		}
		if (note == null)
		{
			note = this.Environment.GetBassNote() ?? this.GetBassNoteByDay();
		}
		if (string.IsNullOrEmpty(note))
		{
			return;
		}
		if (this.bassSample != null && this.bassSample.Name.Contains("bass"))
		{
			this.bassSample.ElegantStop();
			this.bassSample = null;
		}
		this.bassSample = AudioPlayer.PlayStatic("bass_" + note, base.IsImportant, 0.5f, this.time, this.Bass_Gain, 1f, Playback.GetFadeIn() / 1.5);
		this.bassNote = note;
		if (!Audio.Loadout.PedalingBass)
		{
			this.Environment.BassIndex++;
		}
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x0002EA48 File Offset: 0x0002CC48
	private void PlayScreen(GameScreen screen)
	{
		bool flag = (this.PlayChords_GameOver && screen == GameScreen.GameOver) || (this.PlayChords_WeekOver && screen == GameScreen.NewAsset) || Audio.Loadout.Id == "menu";
		string[] screenSequence = this.Environment.GetScreenSequence(screen);
		if (screenSequence == null)
		{
			this.PlayBass(null);
			if (flag)
			{
				List<string> list = new List<string>();
				int num = this.Environment.City.LineCount;
				int num2 = 0;
				for (int i = 0; i < this.Environment.City.LineCount; i++)
				{
					string currentNote = base.GetCurrentNote(i, 0);
					if (currentNote.Contains(this.bassNote + "2") || list.Contains(currentNote))
					{
						Debug.Log("Audio: Bass or Repeat Found in Chord!");
						num--;
					}
					else
					{
						this.PlayChordTone(num2, currentNote, num);
						num2++;
						list.Add(currentNote);
					}
				}
				return;
			}
		}
		else
		{
			this.PlayBass(screenSequence[0]);
			int num3 = 0;
			while (num3 < screenSequence.Length && num3 <= this.Environment.City.LineCount - 1)
			{
				this.PlayChordTone(num3, screenSequence[num3], screenSequence.Length);
				num3++;
			}
		}
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x0002EB78 File Offset: 0x0002CD78
	private void PlayChordTone(int i, string noteName, int chordSize)
	{
		AudioPlayer.PlayStatic("chordTone_" + noteName, base.IsImportant, this.GetPanLtoR(i, chordSize), this.time + this.master.PulseDuration / (double)this.ChordTone_Pulse * (double)i, this.Chord_Gain, base.GetPitch(), Playback.GetFadeIn());
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x0002EBD2 File Offset: 0x0002CDD2
	private float GetPanLtoR(int i, int length)
	{
		if (i != 0)
		{
			return (float)i / (float)(length - 1);
		}
		return 0f;
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x0002EBE4 File Offset: 0x0002CDE4
	private string GetBassNoteByDay()
	{
		int lineCount = this.Environment.City.LineCount;
		if (lineCount == 0)
		{
			return null;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < lineCount; i++)
		{
			list.Add(this.Environment.City.GetLine(i).Index);
		}
		return Note.RemoveOctave(base.GetCurrentNote(list[this.Environment.City.Clock.DayOfTheWeek % list.Count], 0));
	}

	// Token: 0x04000450 RID: 1104
	private AudioSample bassSample;

	// Token: 0x04000451 RID: 1105
	private string bassNote;

	// Token: 0x04000452 RID: 1106
	private const string CHORD_PREFIX = "chordTone_";
}
