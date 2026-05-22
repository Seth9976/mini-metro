using System;
using UnityEngine;

// Token: 0x020000DF RID: 223
public class MenuLinePlayback : Playback
{
	// Token: 0x060007AB RID: 1963 RVA: 0x000300EE File Offset: 0x0002E2EE
	public MenuLinePlayback(AudioEventFilter filter, bool isImportant, float gain, MenuScreenPan pan, int index)
		: base(filter, isImportant)
	{
		this.gain = gain;
		this.menuPan = pan;
		this.lineIndex = index;
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x00030117 File Offset: 0x0002E317
	public override void Reset()
	{
		this.stop = false;
		this.playCount = 0;
		base.SetTransposition();
		this.SetGainSequence();
		this.SetShapeSequence();
		this.SetAttackTimeSequence();
		this.SetRhythm();
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x00030148 File Offset: 0x0002E348
	protected override void OnPulse()
	{
		if (this.stop)
		{
			return;
		}
		this.Environment.LimitVoices(1.0, 6);
		if (this.IsDesiredStep())
		{
			this.Environment.AddVoice(this.GetVoice());
			this.playCount++;
		}
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x0003019A File Offset: 0x0002E39A
	public override void Update()
	{
		if (this.menuPan != null)
		{
			this.menuPan.Update((this.Environment == null) ? null : this.Environment.Menu);
		}
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x000301C8 File Offset: 0x0002E3C8
	private void SetGainSequence()
	{
		this.gainSeq = new float[global::UnityEngine.Random.Range(1, 6)];
		for (int i = 0; i < this.gainSeq.Length; i++)
		{
			this.gainSeq[i] = global::UnityEngine.Random.Range(0.33f, 1f);
		}
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x00030214 File Offset: 0x0002E414
	private void SetShapeSequence()
	{
		this.shapeSeq = new string[global::UnityEngine.Random.Range(1, 6)];
		for (int i = 0; i < this.shapeSeq.Length; i++)
		{
			this.shapeSeq[i] = "CIRCLE";
			if (0.3f.Odds())
			{
				this.shapeSeq[i] = "SQUARE";
			}
			if (0.2f.Odds())
			{
				this.shapeSeq[i] = "TRIANGLE";
			}
			if (0.1f.Odds())
			{
				this.shapeSeq[i] = Audio.PickFrom<string>(new string[] { "STAR", "WEDGE", "EGG", "PENTAGON", "DIAMOND", "CROSS", "GEM" });
			}
		}
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x000302E4 File Offset: 0x0002E4E4
	private void SetAttackTimeSequence()
	{
		this.atSeq = new float[global::UnityEngine.Random.Range(1, 6)];
		for (int i = 0; i < this.atSeq.Length; i++)
		{
			this.atSeq[i] = Audio.PickFrom<float>(new float[]
			{
				0f,
				global::UnityEngine.Random.Range(0f, 1f)
			});
		}
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x0003033C File Offset: 0x0002E53C
	private void SetRhythm()
	{
		if (MenuLinePlayback.rhythms == null)
		{
			MenuLinePlayback.rhythms = new int[] { Audio.PickFrom<int>(new int[] { 6, 8, 9, 12, 16 }) };
			if (0.6f.Odds())
			{
				MenuLinePlayback.rhythms = Audio.PickFrom<int[]>(new int[][]
				{
					MenuLinePlayback.POLYRHYTHMS,
					MenuLinePlayback.TRIPLETS,
					MenuLinePlayback.DUPLETS
				});
			}
			if (0.1f.Odds())
			{
				MenuLinePlayback.rhythms = MenuLinePlayback.ANARCHY;
			}
		}
		this.rhythm = MenuLinePlayback.rhythms.PickOne(null);
		this.startingStep = ((this.rhythm % 12 == 0) ? Audio.PickFrom<int>(new int[] { 0, 3, 4, 6, 8, 9 }) : ((this.rhythm % 3 == 0) ? Audio.PickFrom<int>(new int[] { 0, 3, 6, 9 }) : ((this.rhythm % 4 == 0) ? Audio.PickFrom<int>(new int[] { 0, 4, 8 }) : 0)));
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x0003043A File Offset: 0x0002E63A
	private bool IsDesiredStep()
	{
		return (this.absoluteStep - this.startingStep) % this.rhythm == 0;
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x00030454 File Offset: 0x0002E654
	private AudioSample GetVoice()
	{
		return AudioPlayer.PlayDynamic(this.GetSampleName(), base.IsImportant, this.menuPan, this.time, this.GetGain(), base.GetPitch(), (double)this.atSeq[this.playCount % this.atSeq.Length]);
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x000304A1 File Offset: 0x0002E6A1
	private string GetSampleName()
	{
		return "LineLoop_" + this.shapeSeq[this.playCount % this.shapeSeq.Length] + "_" + base.GetCurrentNote(this.lineIndex, 0);
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x000304D5 File Offset: 0x0002E6D5
	private float GetGain()
	{
		return this.gain * this.gainSeq[this.playCount % this.gainSeq.Length];
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x000304F4 File Offset: 0x0002E6F4
	protected override void AddEventListeners()
	{
		AudioEventFilter audioEventFilter = new AudioEventFilter(AudioEventType.UserInterface)
		{
			UIEventType = UIEventType.Click,
			UIAudioProfile = UIAudioProfile.StartGame
		};
		this.EventListener.Add(new Action<AudioEvent>(this.OnStartGame), audioEventFilter);
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x0003053D File Offset: 0x0002E73D
	protected void OnStartGame(AudioEvent transitionEvent)
	{
		this.stop = true;
	}

	// Token: 0x04000492 RID: 1170
	private bool stop;

	// Token: 0x04000493 RID: 1171
	private MenuScreenPan menuPan;

	// Token: 0x04000494 RID: 1172
	private int lineIndex;

	// Token: 0x04000495 RID: 1173
	private string[] shapeSeq;

	// Token: 0x04000496 RID: 1174
	private float[] gainSeq;

	// Token: 0x04000497 RID: 1175
	private float[] atSeq;

	// Token: 0x04000498 RID: 1176
	private int playCount;

	// Token: 0x04000499 RID: 1177
	private int startingStep;

	// Token: 0x0400049A RID: 1178
	private int rhythm = 12;

	// Token: 0x0400049B RID: 1179
	private static int[] POLYRHYTHMS = new int[] { 4, 6, 8, 9, 12 };

	// Token: 0x0400049C RID: 1180
	private static int[] TRIPLETS = new int[] { 4, 8, 12, 16, 20 };

	// Token: 0x0400049D RID: 1181
	private static int[] DUPLETS = new int[] { 6, 9, 12, 15, 18, 21 };

	// Token: 0x0400049E RID: 1182
	private static int[] ANARCHY = new int[] { 4, 6, 8, 9, 12, 15, 16, 18, 20, 21 };

	// Token: 0x0400049F RID: 1183
	private static int[] rhythms;
}
