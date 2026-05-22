using System;
using UnityEngine;

// Token: 0x020000E6 RID: 230
public class TrainArrives : Playback
{
	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x0600080D RID: 2061 RVA: 0x00030807 File Offset: 0x0002EA07
	// (set) Token: 0x0600080E RID: 2062 RVA: 0x0003080F File Offset: 0x0002EA0F
	public float Pitch
	{
		get
		{
			return this.pitch;
		}
		set
		{
			this.pitch = value;
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x0600080F RID: 2063 RVA: 0x00030818 File Offset: 0x0002EA18
	// (set) Token: 0x06000810 RID: 2064 RVA: 0x00030820 File Offset: 0x0002EA20
	public float Pitch_Var
	{
		get
		{
			return this.pitchVar;
		}
		set
		{
			this.pitchVar = value;
		}
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000811 RID: 2065 RVA: 0x0003138F File Offset: 0x0002F58F
	// (set) Token: 0x06000812 RID: 2066 RVA: 0x00031397 File Offset: 0x0002F597
	public int Event_Limit { get; set; }

	// Token: 0x06000813 RID: 2067 RVA: 0x000313A0 File Offset: 0x0002F5A0
	public TrainArrives(AudioEventFilter filter)
		: base(filter, false)
	{
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x000313AC File Offset: 0x0002F5AC
	protected override void OnPulse()
	{
		if (!base.GetEvents(this.Event_Limit))
		{
			return;
		}
		for (int i = 0; i < this.audioEvents.Count; i++)
		{
			AudioEvent audioEvent = this.audioEvents[i];
			if (audioEvent.Train != null)
			{
				if (!audioEvent.ArePeepsTransferring)
				{
					break;
				}
				AudioPlayer.PlayStatic("TrainArrives_" + Audio.PickFrom<string>(new string[] { "0", "1" }), base.IsImportant, audioEvent.Pan, this.time, base.GetTrainGain(audioEvent.Train) * audioEvent.Gain * audioEvent.Train.Line.Gain, Mathf.Lerp(base.GetPitch(), 0.5f, Mathf.Clamp01((float)audioEvent.Train.RailcarCount / 8f)), 0.0);
			}
		}
		this.audioEvents.Clear();
	}
}
