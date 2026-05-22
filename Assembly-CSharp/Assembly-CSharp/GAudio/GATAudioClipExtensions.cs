using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000487 RID: 1159
	public static class GATAudioClipExtensions
	{
		// Token: 0x06002E3C RID: 11836 RVA: 0x0010A880 File Offset: 0x00108A80
		public static GATData ToGATData(this AudioClip clip, GATDataAllocationMode mode)
		{
			float[] array = new float[clip.samples];
			clip.GetData(array, 0);
			GATData gatdata;
			if (mode == GATDataAllocationMode.Managed)
			{
				gatdata = GATManager.GetDataContainer(clip.samples);
				gatdata.CopyFrom(array, 0, 0, clip.samples);
			}
			else if (mode == GATDataAllocationMode.Fixed)
			{
				gatdata = GATManager.GetFixedDataContainer(clip.samples, "ClipData: " + clip.name);
				gatdata.CopyFrom(array, 0, 0, clip.samples);
			}
			else
			{
				gatdata = new GATData(array);
			}
			return gatdata;
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x0010A8FC File Offset: 0x00108AFC
		public static GATData[] ExtractChannels(this AudioClip clip, GATDataAllocationMode mode)
		{
			float[] array = new float[clip.samples * clip.channels];
			clip.GetData(array, 0);
			GATData[] array2 = new GATData[clip.channels];
			int samples = clip.samples;
			for (int i = 0; i < clip.channels; i++)
			{
				if (mode == GATDataAllocationMode.Managed)
				{
					array2[i] = GATManager.GetDataContainer(samples);
				}
				else if (mode == GATDataAllocationMode.Fixed)
				{
					array2[i] = GATManager.GetFixedDataContainer(samples, clip.name + " channel" + i.ToString() + " data");
				}
				else
				{
					array2[i] = new GATData(new float[samples]);
				}
				array2[i].CopyFromInterlaced(array, samples, i, clip.channels);
			}
			return array2;
		}
	}
}
