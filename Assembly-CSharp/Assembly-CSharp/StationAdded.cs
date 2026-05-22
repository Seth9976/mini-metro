using System;
using System.Collections.Generic;

// Token: 0x020000E3 RID: 227
public class StationAdded : Playback
{
	// Token: 0x170001BD RID: 445
	// (get) Token: 0x060007F2 RID: 2034 RVA: 0x00030EC9 File Offset: 0x0002F0C9
	// (set) Token: 0x060007F3 RID: 2035 RVA: 0x00030ED1 File Offset: 0x0002F0D1
	public float Gain { get; set; }

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00030EDA File Offset: 0x0002F0DA
	// (set) Token: 0x060007F5 RID: 2037 RVA: 0x00030EE2 File Offset: 0x0002F0E2
	public int Event_Limit { get; set; }

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00030EEB File Offset: 0x0002F0EB
	// (set) Token: 0x060007F7 RID: 2039 RVA: 0x00030EF3 File Offset: 0x0002F0F3
	public string Scenario { get; set; }

	// Token: 0x060007F8 RID: 2040 RVA: 0x0002E80C File Offset: 0x0002CA0C
	public StationAdded(AudioEventFilter filter, bool isImportant)
		: base(filter, isImportant)
	{
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00030EFC File Offset: 0x0002F0FC
	public override void Reset()
	{
		StationAdded.staticVoices.Clear();
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00030F08 File Offset: 0x0002F108
	public static void CullVoices()
	{
		StationAdded.staticVoices.RemoveAll((AudioSample v) => v.CanRecycle);
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00030F34 File Offset: 0x0002F134
	protected override void OnPulse()
	{
		if (!base.GetEvents(1))
		{
			return;
		}
		int num;
		if (this.Scenario == "AssetPanelSelectLine")
		{
			LineButton lineButton = this.audioEvents[0].UIElement as LineButton;
			num = ((lineButton != null) ? lineButton.LineIndex : (-1));
		}
		else
		{
			num = this.audioEvents[0].LineIndex;
		}
		if (num != -1)
		{
			if (StationAdded.staticVoices.Count > 1)
			{
				StationAdded.staticVoices[0].FadeOutAndStop(0.25);
				StationAdded.staticVoices.RemoveAt(0);
			}
			AudioSample audioSample = AudioPlayer.PlayStatic("StationAdded_" + base.GetCurrentNote(num, 0), base.IsImportant, this.audioEvents[0].Pan, this.time, this.Gain, 1f, 0.0);
			if (audioSample != null)
			{
				StationAdded.staticVoices.Add(audioSample);
			}
		}
		this.audioEvents.Clear();
	}

	// Token: 0x040004C1 RID: 1217
	private static List<AudioSample> staticVoices = new List<AudioSample>();
}
