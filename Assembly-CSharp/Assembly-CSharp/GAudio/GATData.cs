using System;
using Metro;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000426 RID: 1062
	public class GATData : RetainableObject, IGATDataOwner, IRetainable
	{
		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06002AE6 RID: 10982 RVA: 0x00100DEE File Offset: 0x000FEFEE
		// (set) Token: 0x06002AE7 RID: 10983 RVA: 0x00100DF6 File Offset: 0x000FEFF6
		public string SampleName { get; set; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002AE8 RID: 10984 RVA: 0x00100DFF File Offset: 0x000FEFFF
		public int MemOffset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x00100E07 File Offset: 0x000FF007
		public float[] ParentArray
		{
			get
			{
				return this._parentArray;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x00100E0F File Offset: 0x000FF00F
		public short[] ParentArray16
		{
			get
			{
				AudioSampleData data = this._data16;
				if (data == null)
				{
					return null;
				}
				return data.SampleBuffer;
			}
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x00100E22 File Offset: 0x000FF022
		public GATData(float[] parentArray)
		{
			this._parentArray = parentArray;
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x00100E31 File Offset: 0x000FF031
		public GATData(AudioSampleData data16)
		{
			this._data16 = data16;
			this._offset = data16.SampleBufferOffset;
			this._parentArray = null;
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x00100E53 File Offset: 0x000FF053
		public virtual int Count
		{
			get
			{
				if (this._data16 != null)
				{
					return this._data16.Length;
				}
				return this._parentArray.Length - this._offset;
			}
		}

		// Token: 0x17000A72 RID: 2674
		public float this[int index]
		{
			get
			{
				return this._parentArray[this._offset + index];
			}
			set
			{
				this._parentArray[this._offset + index] = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000E2B47 File Offset: 0x000E0D47
		GATData IGATDataOwner.AudioData
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x00100E9B File Offset: 0x000FF09B
		public virtual IntPtr GetPointer()
		{
			return IntPtr.Zero;
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x00100EA2 File Offset: 0x000FF0A2
		public void CopyTo(float[] destinationArray, int destinationIndex, int sourceIndex, int length)
		{
			Array.Copy(this._parentArray, sourceIndex + this._offset, destinationArray, destinationIndex, length);
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x00100EBB File Offset: 0x000FF0BB
		public void CopyTo(GATData destinationData, int destinationIndex, int sourceIndex, int length)
		{
			Array.Copy(this._parentArray, sourceIndex + this._offset, destinationData._parentArray, destinationIndex + destinationData._offset, length);
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x00100EE0 File Offset: 0x000FF0E0
		public void CopyFrom(float[] sourceArray, int destinationIndex, int sourceIndex, int length)
		{
			Array.Copy(sourceArray, sourceIndex, this._parentArray, this._offset + destinationIndex, length);
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x00100EFC File Offset: 0x000FF0FC
		public void CopyFrom(short[] sourceArray, int destinationIndex, int sourceIndex, int length)
		{
			int num = this._parentArray.Length - (this._offset + destinationIndex + length);
			int num2 = sourceArray.Length - (sourceIndex + length);
			if (num < 0 || num2 < 0)
			{
				global::Metro.Debug.Log("GATData: Caught illegal copy! _parentArray[{0} + {1} + 0 -> {2}], length = {3}. sourceArray[{4} + 0 -> {5}], length = {6}.", new object[]
				{
					this._offset,
					destinationIndex,
					length,
					this._parentArray.Length,
					sourceIndex,
					length,
					sourceArray.Length
				});
				length += Mathf.Min(num, num2);
			}
			for (int i = 0; i < length; i++)
			{
				this._parentArray[this._offset + destinationIndex + i] = (float)sourceArray[sourceIndex + i] * GATWavHelper.int16ToFloatRescaleFactor;
			}
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x00100FC4 File Offset: 0x000FF1C4
		public void CopyGainTo(GATData destinationData, int sourceIndex, int destinationIndex, int length, float gain)
		{
			sourceIndex += this._offset;
			length += sourceIndex;
			float[] parentArray = destinationData.ParentArray;
			destinationIndex += destinationData._offset;
			while (sourceIndex < length)
			{
				parentArray[destinationIndex] = this._parentArray[sourceIndex] * gain;
				sourceIndex++;
				destinationIndex++;
			}
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x00101014 File Offset: 0x000FF214
		public void CopyFromInterlaced(float[] sourceArray, int targetLength, int channelNb, int nbOfChannels)
		{
			int num = channelNb;
			targetLength += this._offset;
			for (int i = this._offset; i < targetLength; i++)
			{
				this._parentArray[i] = sourceArray[num];
				num += nbOfChannels;
			}
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x00101050 File Offset: 0x000FF250
		public void CopyFromInterlaced(float[] sourceArray, int targetLength, int targetOffset, int channelNb, int nbOfChannels)
		{
			int num = channelNb;
			targetLength += this._offset + targetOffset;
			for (int i = this._offset + targetOffset; i < targetLength; i++)
			{
				this._parentArray[i] = sourceArray[num];
				num += nbOfChannels;
			}
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x00101090 File Offset: 0x000FF290
		public void CopyFromInterlaced(float[] sourceArray, int sourceOffset, int targetLength, int targetOffset, int channelNb, int nbOfChannels)
		{
			int num = sourceOffset + channelNb;
			targetLength += this._offset + targetOffset;
			for (int i = this._offset + targetOffset; i < targetLength; i++)
			{
				this._parentArray[i] = sourceArray[num];
				num += nbOfChannels;
			}
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x001010D4 File Offset: 0x000FF2D4
		public void MixFromInterlaced(float[] sourceArray, int sourceFrameOffset, int targetLength, int targetOffset, int channelNb, int nbOfChannels)
		{
			int num = sourceFrameOffset + channelNb;
			targetLength += this._offset + targetOffset;
			for (int i = this._offset + targetOffset; i < targetLength; i++)
			{
				this._parentArray[i] += sourceArray[num];
				num += nbOfChannels;
			}
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x00101120 File Offset: 0x000FF320
		public void CopySmoothedGainFrom(float[] sourceArray, int sourceIndex, int destinationIndex, int length, float fromGain, float toGain)
		{
			float num = (toGain - fromGain) / (float)length;
			destinationIndex += this._offset;
			length += sourceIndex;
			while (sourceIndex < length)
			{
				this._parentArray[destinationIndex] = sourceArray[sourceIndex] * fromGain;
				fromGain += num;
				destinationIndex++;
				sourceIndex++;
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x0010116C File Offset: 0x000FF36C
		public void CopySmoothedGainTo(int sourceIndex, GATData destination, int destinationIndex, int length, float fromGain, float toGain)
		{
			sourceIndex += this._offset;
			destination.CopySmoothedGainFrom(this._parentArray, sourceIndex, destinationIndex, length, fromGain, toGain);
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x0010118C File Offset: 0x000FF38C
		public void MixTo(float[] destinationArray, int destinationIndex, int sourceIndex, int length)
		{
			sourceIndex += this._offset;
			length += sourceIndex;
			while (sourceIndex < length)
			{
				destinationArray[destinationIndex] += this._parentArray[sourceIndex];
				destinationIndex++;
				sourceIndex++;
			}
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x001011C2 File Offset: 0x000FF3C2
		public void MixFrom(float[] sourceArray, int destinationIndex, int sourceIndex, int length)
		{
			length += sourceIndex;
			destinationIndex += this._offset;
			while (sourceIndex < length)
			{
				this._parentArray[destinationIndex] += sourceArray[sourceIndex];
				destinationIndex++;
				sourceIndex++;
			}
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x001011F8 File Offset: 0x000FF3F8
		public void MixTo(GATData destination, int destinationIndex, int sourceIndex, int length)
		{
			float[] parentArray = destination._parentArray;
			sourceIndex += this._offset;
			length += sourceIndex;
			destinationIndex += destination._offset;
			while (sourceIndex < length)
			{
				parentArray[destinationIndex] += this._parentArray[sourceIndex];
				destinationIndex++;
				sourceIndex++;
			}
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x0010124C File Offset: 0x000FF44C
		public void GainMixTo(GATData destinationData, int sourceIndex, int destinationIndex, int length, float gain)
		{
			sourceIndex += this._offset;
			length += sourceIndex;
			float[] parentArray = destinationData.ParentArray;
			destinationIndex += destinationData._offset;
			while (sourceIndex < length)
			{
				parentArray[destinationIndex] += this._parentArray[sourceIndex] * gain;
				sourceIndex++;
				destinationIndex++;
			}
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x001012A4 File Offset: 0x000FF4A4
		public void GainMixToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, GATChannelGain channelGain)
		{
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelGain.ChannelNumber;
			while (sourceIndex < length)
			{
				if (destinationOffset < 0 || destinationOffset >= destinationArray.Length || sourceIndex < 0 || sourceIndex >= this._parentArray.Length)
				{
					return;
				}
				destinationArray[destinationOffset] += this._parentArray[sourceIndex] * channelGain.Gain;
				destinationOffset += GATInfo.NbOfChannels;
				sourceIndex++;
			}
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x00101318 File Offset: 0x000FF518
		public void GainMixToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, GATChannelGain channelGain, float igain)
		{
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelGain.ChannelNumber;
			float num = igain * channelGain.Gain;
			while (sourceIndex < length)
			{
				if (destinationOffset < 0 || destinationOffset >= destinationArray.Length || sourceIndex < 0 || sourceIndex >= this._parentArray.Length)
				{
					return;
				}
				destinationArray[destinationOffset] += this._parentArray[sourceIndex] * num;
				destinationOffset += GATInfo.NbOfChannels;
				sourceIndex++;
			}
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x00101390 File Offset: 0x000FF590
		public void GainCopyToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, GATChannelGain channelGain)
		{
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelGain.ChannelNumber;
			while (sourceIndex < length)
			{
				destinationArray[destinationOffset] = this._parentArray[sourceIndex] * channelGain.Gain;
				destinationOffset += GATInfo.NbOfChannels;
				sourceIndex++;
			}
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x001013E0 File Offset: 0x000FF5E0
		public void CopyToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, int channelNb)
		{
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelNb;
			while (sourceIndex < length)
			{
				destinationArray[destinationOffset] = this._parentArray[sourceIndex];
				destinationOffset += GATInfo.NbOfChannels;
				sourceIndex++;
			}
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x00101418 File Offset: 0x000FF618
		public void SmoothedGainMixToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, GATDynamicChannelGain channelGain)
		{
			float num = channelGain.PrevGain;
			float interpolationDelta = channelGain.InterpolationDelta;
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelGain.ChannelNumber;
			while (sourceIndex < length)
			{
				destinationArray[destinationOffset] += this._parentArray[sourceIndex] * num;
				destinationOffset += GATInfo.NbOfChannels;
				num += interpolationDelta;
				sourceIndex++;
			}
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x00101480 File Offset: 0x000FF680
		public void SmoothedGainMixToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, GATDynamicChannelGain channelGain, float igain)
		{
			float num = channelGain.PrevGain;
			float interpolationDelta = channelGain.InterpolationDelta;
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelGain.ChannelNumber;
			while (sourceIndex < length)
			{
				destinationArray[destinationOffset] += this._parentArray[sourceIndex] * num * igain;
				destinationOffset += GATInfo.NbOfChannels;
				num += interpolationDelta;
				sourceIndex++;
			}
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x001014EC File Offset: 0x000FF6EC
		public void SmoothedGainCopyToInterlaced(float[] destinationArray, int destinationOffset, int sourceIndex, int length, GATDynamicChannelGain channelGain)
		{
			float num = channelGain.PrevGain;
			float interpolationDelta = channelGain.InterpolationDelta;
			sourceIndex += this._offset;
			length = sourceIndex + length;
			destinationOffset += channelGain.ChannelNumber;
			while (sourceIndex < length)
			{
				destinationArray[destinationOffset] = this._parentArray[sourceIndex] * num;
				destinationOffset += GATInfo.NbOfChannels;
				num += interpolationDelta;
				sourceIndex++;
			}
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x0010154C File Offset: 0x000FF74C
		public void MixSmoothedGainFrom(float[] sourceArray, int sourceIndex, int destinationIndex, int length, float fromGain, float toGain)
		{
			float num = (toGain - fromGain) / (float)length;
			destinationIndex += this._offset;
			length += sourceIndex;
			while (sourceIndex < length)
			{
				this._parentArray[destinationIndex] += sourceArray[sourceIndex] * fromGain;
				fromGain += num;
				destinationIndex++;
				sourceIndex++;
			}
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x001015A0 File Offset: 0x000FF7A0
		public void MixSmoothedGainTo(int sourceIndex, GATData destination, int destinationIndex, int length, float fromGain, float toGain)
		{
			float num = (toGain - fromGain) / (float)length;
			destinationIndex += destination._offset;
			sourceIndex += this._offset;
			length += sourceIndex;
			float[] parentArray = destination._parentArray;
			while (sourceIndex < length)
			{
				parentArray[destinationIndex] += this._parentArray[sourceIndex] * fromGain;
				fromGain += num;
				destinationIndex++;
				sourceIndex++;
			}
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x00101608 File Offset: 0x000FF808
		public void SmoothedGain(int fromIndex, int length, float fromGain, float toGain)
		{
			float num = (toGain - fromGain) / (float)length;
			fromIndex += this._offset;
			length += fromIndex;
			while (fromIndex < length)
			{
				this._parentArray[fromIndex] *= fromGain;
				fromGain += num;
				fromIndex++;
			}
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x0010164D File Offset: 0x000FF84D
		public void Gain(int fromIndex, int length, float gain)
		{
			fromIndex += this._offset;
			length += this._offset;
			while (fromIndex < length)
			{
				this._parentArray[fromIndex] *= gain;
				fromIndex++;
			}
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x00101680 File Offset: 0x000FF880
		public void FadeIn(int fadeLength)
		{
			if (fadeLength > this.Count)
			{
				fadeLength = this.Count;
			}
			float num = 1f / (float)fadeLength;
			int num2 = this._offset;
			for (int i = 0; i < fadeLength; i++)
			{
				this._parentArray[num2] *= (float)i * num;
				num2++;
			}
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x001016D4 File Offset: 0x000FF8D4
		public void FadeInSquared(int fadeLength)
		{
			if (fadeLength > this.Count)
			{
				fadeLength = this.Count;
			}
			float num = 1f / (float)fadeLength;
			int num2 = this._offset;
			for (int i = 0; i < fadeLength; i++)
			{
				float num3 = (float)i * num;
				num3 *= num3;
				this._parentArray[num2] *= num3;
				num2++;
			}
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x0010172C File Offset: 0x000FF92C
		public void FadeOut(int fadeLength)
		{
			if (fadeLength > this.Count)
			{
				fadeLength = this.Count;
			}
			float num = 1f / (float)fadeLength;
			int num2 = this._offset + this.Count - fadeLength;
			for (int i = 0; i < fadeLength; i++)
			{
				this._parentArray[num2] *= 1f - (float)i * num;
				num2++;
			}
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x00101790 File Offset: 0x000FF990
		public void FadeOutSquared(int fadeLength)
		{
			if (fadeLength > this.Count)
			{
				fadeLength = this.Count;
			}
			float num = 1f / (float)fadeLength;
			int num2 = this._offset + this.Count - fadeLength;
			for (int i = 0; i < fadeLength; i++)
			{
				float num3 = 1f - (float)i * num;
				num3 *= num3;
				this._parentArray[num2] *= num3;
				num2++;
			}
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x001017F8 File Offset: 0x000FF9F8
		public void FadeOut(int offset, int fadeLength)
		{
			if (offset + fadeLength > this.Count)
			{
				fadeLength = this.Count - offset;
			}
			float num = 1f / (float)fadeLength;
			offset += this._offset;
			for (int i = 0; i < fadeLength; i++)
			{
				this._parentArray[offset] *= 1f - (float)i * num;
				offset++;
			}
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x00101858 File Offset: 0x000FFA58
		public void Fade(float fromGain, float toGain, int fadeLength, int offset = 0)
		{
			if (offset + fadeLength > this.Count)
			{
				fadeLength = this.Count - offset;
			}
			offset += this._offset;
			float num = (toGain - fromGain) / (float)fadeLength;
			float num2 = fromGain;
			for (int i = 0; i < fadeLength; i++)
			{
				this._parentArray[offset] *= num2;
				offset++;
				num2 += num;
			}
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x001018B8 File Offset: 0x000FFAB8
		public void Normalize(float normalizedMax)
		{
			float num = 0f;
			int num2 = this._offset + this.Count;
			for (int i = this._offset; i < num2; i++)
			{
				if (this._parentArray[i] > num)
				{
					num = this._parentArray[i];
				}
			}
			float num3 = normalizedMax / num;
			for (int i = this._offset; i < num2; i++)
			{
				this._parentArray[i] *= num3;
			}
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x00101924 File Offset: 0x000FFB24
		public void ResampleCopyTo(int sourceIndex, GATData destinationSample, int targetLength, double resamplingFactor)
		{
			sourceIndex += this._offset;
			destinationSample.ResampleCopyFrom(this._parentArray, (double)sourceIndex, targetLength, 0, resamplingFactor);
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x00101944 File Offset: 0x000FFB44
		public double ResampleCopyFrom(float[] sourceArray, double trueInterpolatedIndex, int targetLength, int targetOffset, double resamplingFactor)
		{
			int i = this._offset + targetOffset;
			targetLength += i;
			while (i < targetLength)
			{
				int num = (int)trueInterpolatedIndex;
				double num2 = trueInterpolatedIndex - (double)num;
				float num3 = sourceArray[num];
				this._parentArray[i] = num3 + (sourceArray[num + 1] - num3) * (float)num2;
				i++;
				trueInterpolatedIndex += resamplingFactor;
			}
			return trueInterpolatedIndex;
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x00101994 File Offset: 0x000FFB94
		public double ResampleCopyFrom(short[] sourceArray, double trueInterpolatedIndex, int targetLength, int targetOffset, double resamplingFactor)
		{
			int i = this._offset + targetOffset;
			targetLength += i;
			if (targetLength > this._parentArray.Length)
			{
				global::Metro.Debug.LogWarning("GATData: Caught illegal copy! _parentArray[{0} + {1} -> {2}], length = {3}.", new object[]
				{
					this._offset,
					targetOffset,
					targetLength,
					this._parentArray.Length
				});
				targetLength = this._parentArray.Length;
			}
			int num = targetLength - i;
			int num2 = (int)(trueInterpolatedIndex + resamplingFactor * (double)(num - 1)) + 1;
			if (num2 >= sourceArray.Length)
			{
				global::Metro.Debug.LogWarning("GATData: Caught illegal copy! sourceArray[{0} -> {1}], length = {2}.", new object[]
				{
					(int)trueInterpolatedIndex,
					num2,
					sourceArray.Length
				});
			}
			num2 = sourceArray.Length - 2;
			while (i < targetLength)
			{
				int num3 = Mathf.Min(num2, (int)trueInterpolatedIndex);
				double num4 = trueInterpolatedIndex - (double)num3;
				float num5 = (float)sourceArray[num3] * GATWavHelper.int16ToFloatRescaleFactor;
				this._parentArray[i] = num5 + ((float)sourceArray[num3 + 1] * GATWavHelper.int16ToFloatRescaleFactor - num5) * (float)num4;
				i++;
				trueInterpolatedIndex += resamplingFactor;
			}
			return trueInterpolatedIndex;
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x00101A9D File Offset: 0x000FFC9D
		public double ResampleCopyTo(double trueInterpolatedIndex, GATData destinationSample, int targetLength, double resamplingFactor)
		{
			return destinationSample.ResampleCopyFrom(this._parentArray, trueInterpolatedIndex, targetLength, 0, resamplingFactor);
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x00101AB0 File Offset: 0x000FFCB0
		public void ApplyFilter(AGATFilter filter, int fromIndex, int length, bool emptyData)
		{
			fromIndex += this._offset;
			filter.ProcessChunk(this._parentArray, fromIndex, length, emptyData);
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x00101ACD File Offset: 0x000FFCCD
		public void Clear(int fromIndex, int length)
		{
			Array.Clear(this._parentArray, this._offset + fromIndex, length);
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x00101AE3 File Offset: 0x000FFCE3
		public void Clear()
		{
			Array.Clear(this._parentArray, this._offset, this.Count);
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x00101AFC File Offset: 0x000FFCFC
		public void ClearInterlaced(int channelNb, int nbOfInterlacedChannels, int length)
		{
			int i = this._offset + channelNb;
			length += i;
			while (i < length)
			{
				this._parentArray[i] = 0f;
				i += nbOfInterlacedChannels;
			}
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x00101B2E File Offset: 0x000FFD2E
		public void Reverse()
		{
			Array.Reverse<float>(this._parentArray, this._offset, this.Count);
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x00101B47 File Offset: 0x000FFD47
		public void Reverse(int offset, int length)
		{
			Array.Reverse<float>(this._parentArray, this._offset + offset, length);
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x00101B60 File Offset: 0x000FFD60
		public int NextZeroCrossing(int fromIndex, out bool positive)
		{
			fromIndex += this._offset;
			if (this._parentArray[fromIndex] < 0f)
			{
				while (this._parentArray[fromIndex] < 0f)
				{
					fromIndex++;
				}
				positive = true;
				return fromIndex - this._offset;
			}
			if (this._parentArray[fromIndex] > 0f)
			{
				while (this._parentArray[fromIndex] > 0f)
				{
					fromIndex++;
				}
				positive = false;
				return fromIndex - this._offset;
			}
			while (this._parentArray[fromIndex] == 0f)
			{
				fromIndex++;
			}
			positive = this._parentArray[fromIndex] > 0f;
			return fromIndex - this._offset;
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x00101C08 File Offset: 0x000FFE08
		public void ConvertAndSetInt16(short[] source, int sourceOffset, int targetOffset, int length)
		{
			targetOffset += this._offset;
			length += sourceOffset;
			while (sourceOffset < length)
			{
				float num = (float)source[sourceOffset] / (float)GATWavHelper.floatToInt16RescaleFactor;
				this._parentArray[targetOffset] = num;
				sourceOffset++;
				targetOffset++;
			}
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x00101C4C File Offset: 0x000FFE4C
		public bool CheckSampleBounds()
		{
			for (int i = this._offset; i < this.Count; i++)
			{
				if (this._parentArray[i] > 1f || this._parentArray[i] < -1f)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x00004B87 File Offset: 0x00002D87
		protected override void Discard()
		{
		}

		// Token: 0x04001D2E RID: 7470
		protected readonly float[] _parentArray;

		// Token: 0x04001D2F RID: 7471
		protected int _offset;

		// Token: 0x04001D30 RID: 7472
		protected readonly AudioSampleData _data16;
	}
}
