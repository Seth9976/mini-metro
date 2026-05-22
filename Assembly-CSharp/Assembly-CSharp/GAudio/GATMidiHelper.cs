using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000466 RID: 1126
	public static class GATMidiHelper
	{
		// Token: 0x06002CF8 RID: 11512 RVA: 0x00107DE8 File Offset: 0x00105FE8
		public static string MidiCodeToString(int midiCode, bool flats = false)
		{
			int num = midiCode / 12 - 1;
			if (num < 0)
			{
				return "";
			}
			int num2 = midiCode % 12;
			if (flats)
			{
				return string.Format("{0}-{1}", GATMidiHelper.__notesFlat[num2], num.ToString());
			}
			return string.Format("{0}-{1}", GATMidiHelper.__notesShatp[num2], num.ToString());
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x00107E3F File Offset: 0x0010603F
		public static int FrequencyToClosestMidiCode(float frequency)
		{
			return Mathf.RoundToInt(69f + 12f * Mathf.Log(frequency / 440f, 2f));
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x00107E63 File Offset: 0x00106063
		public static float FrequencyToMidiCode(float frequency, float tuningA = 440f)
		{
			return 69f + 12f * Mathf.Log(frequency / tuningA, 2f);
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x00107E7E File Offset: 0x0010607E
		public static float MidiCodeToFrequency(float midicode, float tuningA = 440f)
		{
			return tuningA / 32f * Mathf.Pow(2f, (midicode - 9f) / 12f);
		}

		// Token: 0x04001E3F RID: 7743
		private static string[] __notesShatp = new string[]
		{
			"C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A",
			"A#", "B"
		};

		// Token: 0x04001E40 RID: 7744
		private static string[] __notesFlat = new string[]
		{
			"C", "Db", "D", "Eb", "E", "F", "Gb", "G", "Ab", "A",
			"Bb", "B"
		};
	}
}
