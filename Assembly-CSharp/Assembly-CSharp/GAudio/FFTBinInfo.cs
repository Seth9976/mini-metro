using System;
using System.Collections.Generic;

namespace GAudio
{
	// Token: 0x020003FB RID: 1019
	public class FFTBinInfo
	{
		// Token: 0x06002993 RID: 10643 RVA: 0x000FD2C8 File Offset: 0x000FB4C8
		public FFTBinInfo(float[] magnitudes, int index, float binFreqWidth)
		{
			float num = magnitudes[index - 1];
			float num2 = magnitudes[index];
			float num3 = magnitudes[index + 1];
			float num4 = (num3 - num) / (2f * (2f * num2 - num - num3));
			this.InterpolatedMagnitude = num2 - (num - num3) * num4 / 4f;
			this.InterpolatedBinIndex = (float)index + num4;
			this.InterpolatedFrequency = this.InterpolatedBinIndex * binFreqWidth;
			this.BinIndex = index;
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000FD333 File Offset: 0x000FB533
		public FFTBinInfo(float[] magnitudes, int index, int sampleRate, int fftSize)
			: this(magnitudes, index, (float)sampleRate / (float)fftSize)
		{
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000FD343 File Offset: 0x000FB543
		public int GetMidiCode()
		{
			return GATMidiHelper.FrequencyToClosestMidiCode(this.InterpolatedFrequency);
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002996 RID: 10646 RVA: 0x000FD350 File Offset: 0x000FB550
		public string Description
		{
			get
			{
				return string.Format("Interpolated frequency: {0}, magnitude: {1}, midicode: {2}", this.InterpolatedFrequency, this.InterpolatedMagnitude, this.GetMidiCode());
			}
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000FD380 File Offset: 0x000FB580
		public static List<FFTBinInfo> GetLowerMaxBins(float[] magnitudes, int fromIndex, int toIndex, float binFrequencyWidth, float magThresholdRatio)
		{
			List<FFTBinInfo> list = new List<FFTBinInfo>();
			fromIndex++;
			toIndex--;
			int num = GATMaths.GetIndexOfMaxValue(magnitudes, fromIndex, toIndex);
			FFTBinInfo fftbinInfo = new FFTBinInfo(magnitudes, num, binFrequencyWidth);
			list.Add(fftbinInfo);
			float num2 = fftbinInfo.InterpolatedMagnitude * magThresholdRatio;
			for (;;)
			{
				toIndex = fftbinInfo.BinIndex - 1;
				if (toIndex - fromIndex < 3)
				{
					break;
				}
				num = GATMaths.GetIndexOfMaxValue(magnitudes, fromIndex, toIndex);
				fftbinInfo = new FFTBinInfo(magnitudes, num, binFrequencyWidth);
				if (fftbinInfo.InterpolatedMagnitude < num2)
				{
					break;
				}
				list.Add(fftbinInfo);
			}
			return list;
		}

		// Token: 0x04001C96 RID: 7318
		public readonly int BinIndex;

		// Token: 0x04001C97 RID: 7319
		public readonly float InterpolatedBinIndex;

		// Token: 0x04001C98 RID: 7320
		public readonly float InterpolatedFrequency;

		// Token: 0x04001C99 RID: 7321
		public readonly float InterpolatedMagnitude;
	}
}
