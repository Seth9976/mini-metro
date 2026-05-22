using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000489 RID: 1161
	public static class GATMaths
	{
		// Token: 0x06002E58 RID: 11864 RVA: 0x0010AB48 File Offset: 0x00108D48
		public static void GetMaxAndMin(float[] data, int fromIndex, int length, out float min, out float max)
		{
			max = 0f;
			min = 0f;
			for (int i = fromIndex; i < fromIndex + length; i++)
			{
				if (data[i] > max)
				{
					max = data[i];
				}
				else if (data[i] < min)
				{
					min = data[i];
				}
			}
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x0010AB90 File Offset: 0x00108D90
		public static void GetMaxAndMin(float[] data, int fromIndex, int length, out float min, out float max, int stride)
		{
			max = 0f;
			min = 0f;
			length += fromIndex;
			for (int i = fromIndex; i < length; i += stride)
			{
				if (data[i] > max)
				{
					max = data[i];
				}
				else if (data[i] < min)
				{
					min = data[i];
				}
			}
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x0010ABDC File Offset: 0x00108DDC
		public static float GetAbsMaxValue(float[] data, int fromIndex, int length)
		{
			float num;
			float num2;
			GATMaths.GetMaxAndMin(data, fromIndex, length, out num, out num2);
			num = Mathf.Abs(num);
			if (num > num2)
			{
				return num;
			}
			return num2;
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x0010AC04 File Offset: 0x00108E04
		public static float GetAbsMaxValueFromInterleaved(float[] data, int fromIndex, int length, int channelNb, int nbOfChannels)
		{
			fromIndex += channelNb;
			float num;
			float num2;
			GATMaths.GetMaxAndMin(data, fromIndex, length, out num, out num2, nbOfChannels);
			num = Mathf.Abs(num);
			if (num > num2)
			{
				return num;
			}
			return num2;
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x0010AC34 File Offset: 0x00108E34
		public static void ClampData(float[] data, float minValue, float maxValue, out int nbOfClippedFloats)
		{
			nbOfClippedFloats = 0;
			for (int i = 0; i < data.Length; i++)
			{
				if (data[i] > maxValue)
				{
					data[i] = maxValue;
					nbOfClippedFloats++;
				}
				else if (data[i] < minValue)
				{
					data[i] = minValue;
					nbOfClippedFloats++;
				}
			}
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x0010AC74 File Offset: 0x00108E74
		public static int GetIndexOfMaxValue(float[] data)
		{
			int num = 0;
			float num2 = 0f;
			for (int i = 0; i < data.Length; i++)
			{
				if (data[i] > num2)
				{
					num = i;
					num2 = data[i];
				}
			}
			return num;
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x0010ACA4 File Offset: 0x00108EA4
		public static int GetIndexOfMaxValue(float[] data, int first, int toIndex)
		{
			int num = 0;
			float num2 = 0f;
			for (int i = first; i < toIndex; i++)
			{
				if (data[i] > num2)
				{
					num = i;
					num2 = data[i];
				}
			}
			return num;
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x0010ACD4 File Offset: 0x00108ED4
		public static int ClampedResampledLength(int sourceLength, int targetLength, double resamplingFactor)
		{
			int num = (int)((double)targetLength * resamplingFactor);
			if (sourceLength < num)
			{
				targetLength = (int)((double)sourceLength / resamplingFactor);
			}
			return targetLength;
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x0010ACF3 File Offset: 0x00108EF3
		public static int ResampledLength(int sourceLength, double resamplingFactor)
		{
			return (int)((double)sourceLength / resamplingFactor);
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x0010ACFA File Offset: 0x00108EFA
		public static float GetRatioForInterval(float semiTones)
		{
			if (semiTones == 0f)
			{
				return 1f;
			}
			return Mathf.Pow(2f, semiTones / 12f);
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x0010AD1B File Offset: 0x00108F1B
		public static float GetSemiTonesForRatio(float ratio)
		{
			return 12f * Mathf.Log(ratio, 2f);
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x0010AD30 File Offset: 0x00108F30
		public static bool IsPrime(int number)
		{
			if ((number & 1) == 1)
			{
				int num = (int)Mathf.Sqrt((float)number);
				for (int i = 3; i <= num; i += 2)
				{
					if (number % i == 0)
					{
						return false;
					}
				}
				return true;
			}
			return number == 2;
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x0010AD68 File Offset: 0x00108F68
		public static void MakeHanningWindow(float[] data)
		{
			int num = data.Length;
			for (int i = 0; i < num; i++)
			{
				data[i] = 0.5f * (1f - Mathf.Cos(6.2831855f * (float)i / (float)num));
			}
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x0010ADA4 File Offset: 0x00108FA4
		public static void MakeHammingWindow(float[] data)
		{
			int num = data.Length;
			for (int i = 0; i < num; i++)
			{
				data[i] = 0.54f + 0.46f * Mathf.Cos(6.2831855f * (float)i / (float)num);
			}
		}

		// Token: 0x04001EC7 RID: 7879
		public const double SQRT2 = 1.414213562373095;
	}
}
