using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200047E RID: 1150
	public class GATSoundBank : ScriptableObject
	{
		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x00109FFB File Offset: 0x001081FB
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x0010A003 File Offset: 0x00108203
		public AssetBundle AssetBundle { get; set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x0010A00C File Offset: 0x0010820C
		public int SampleRate
		{
			get
			{
				return this._sampleRate;
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x0010A014 File Offset: 0x00108214
		public List<GATSampleInfo> SampleInfos
		{
			get
			{
				return this._sampleInfos;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x0010A01C File Offset: 0x0010821C
		public int TotalUncompressedBytes
		{
			get
			{
				return this._totalUncompressedBytes;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x0010A024 File Offset: 0x00108224
		public string HumanReadableUncompressedSize
		{
			get
			{
				if (this._humanReadableUncompressedSize == null)
				{
					this._humanReadableUncompressedSize = this._totalUncompressedBytes.HumanReadableBytes();
				}
				return this._humanReadableUncompressedSize;
			}
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x0010A045 File Offset: 0x00108245
		public void Init(int sampleRate)
		{
			if (this._sampleRate != 0)
			{
				throw new GATException("Sound Bank's sample rate is already set.");
			}
			this._sampleRate = sampleRate;
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x0010A064 File Offset: 0x00108264
		public void AddSample(string pathInResources, string guid, int numChannels, int samplesPerChannel, bool isStreamingAsset)
		{
			GATSampleInfo gatsampleInfo = new GATSampleInfo(pathInResources, guid, numChannels, samplesPerChannel, isStreamingAsset);
			this._sampleInfos.Add(gatsampleInfo);
			this._totalUncompressedBytes += gatsampleInfo.UncompressedBytesInMemory;
			this._humanReadableUncompressedSize = null;
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x0010A0A4 File Offset: 0x001082A4
		public void RemoveSample(GATSampleInfo sampleInfo)
		{
			this._sampleInfos.Remove(sampleInfo);
			this._totalUncompressedBytes -= sampleInfo.UncompressedBytesInMemory;
			this._humanReadableUncompressedSize = null;
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x0010A0D0 File Offset: 0x001082D0
		public bool ContainsSampleNamed(string sampleName)
		{
			for (int i = 0; i < this._sampleInfos.Count; i++)
			{
				if (this._sampleInfos[i].Name == sampleName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x0010A110 File Offset: 0x00108310
		public GATSampleInfo GetSampleInfo(string sampleName)
		{
			for (int i = 0; i < this._sampleInfos.Count; i++)
			{
				if (this._sampleInfos[i].Name == sampleName)
				{
					return this._sampleInfos[i];
				}
			}
			return null;
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x0010A15C File Offset: 0x0010835C
		public int SizeOfShortestSample()
		{
			int num = int.MaxValue;
			foreach (GATSampleInfo gatsampleInfo in this._sampleInfos)
			{
				if (gatsampleInfo.SamplesPerChannel < num)
				{
					num = gatsampleInfo.SamplesPerChannel;
				}
			}
			return num;
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x0010A1C0 File Offset: 0x001083C0
		public int SizeOfLongestSample()
		{
			int num = 0;
			foreach (GATSampleInfo gatsampleInfo in this._sampleInfos)
			{
				if (gatsampleInfo.SamplesPerChannel > num)
				{
					num = gatsampleInfo.SamplesPerChannel;
				}
			}
			return num;
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x0010A220 File Offset: 0x00108420
		public Dictionary<string, GATData> LoadAll(GATDataAllocationMode allocationMode)
		{
			Dictionary<string, GATData> dictionary = new Dictionary<string, GATData>(this._sampleInfos.Count);
			for (int i = 0; i < this._sampleInfos.Count; i++)
			{
				this.LoadSample(this._sampleInfos[i], dictionary, allocationMode);
			}
			return dictionary;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x0010A26C File Offset: 0x0010846C
		public Dictionary<string, GATData> LoadSamplesNamed(List<string> sampleNames, GATDataAllocationMode allocationMode)
		{
			Dictionary<string, GATData> dictionary = new Dictionary<string, GATData>(sampleNames.Count);
			for (int i = 0; i < this._sampleInfos.Count; i++)
			{
				GATSampleInfo gatsampleInfo = this._sampleInfos[i];
				if (sampleNames.Contains(gatsampleInfo.Name))
				{
					this.LoadSample(gatsampleInfo, dictionary, allocationMode);
				}
			}
			return dictionary;
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x0010A2C0 File Offset: 0x001084C0
		public string[] GetFullPathsInStreamingAssets(List<string> sampleNames)
		{
			List<string> list = new List<string>(sampleNames.Count);
			for (int i = 0; i < this._sampleInfos.Count; i++)
			{
				GATSampleInfo gatsampleInfo = this._sampleInfos[i];
				if (sampleNames.Contains(gatsampleInfo.Name))
				{
					string streamingAssetFullPath = gatsampleInfo.GetStreamingAssetFullPath();
					if (streamingAssetFullPath != null)
					{
						list.Add(streamingAssetFullPath);
					}
				}
			}
			string[] array = new string[list.Count];
			list.CopyTo(array);
			return array;
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x0010A332 File Offset: 0x00108532
		private void LoadSample(GATSampleInfo info, Dictionary<string, GATData> target, GATDataAllocationMode allocationMode)
		{
			if (info.IsStreamingAsset)
			{
				this.LoadSampleFromStreamingAssets(allocationMode, info, target);
				return;
			}
			this.LoadSampleFromResources(allocationMode, info, target);
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x0010A350 File Offset: 0x00108550
		private void LoadSampleFromResources(GATDataAllocationMode mode, GATSampleInfo info, Dictionary<string, GATData> loadedSamples)
		{
			for (int i = 0; i < info.NumChannels; i++)
			{
				string text = ((info.NumChannels == 1) ? info.Name : string.Format("{0}_{1}", info.Name, i));
				if (AudioSystem.Instance.Database.GetSampleData(text) == null)
				{
					global::Metro.Debug.LogWarning("GATSoundBank: Unable to load data for sample '{0}'.", new object[] { text });
					return;
				}
			}
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x0010A3C0 File Offset: 0x001085C0
		private void LoadSampleFromStreamingAssets(GATDataAllocationMode mode, GATSampleInfo info, Dictionary<string, GATData> loadedSamples)
		{
			AGATAudioFile agataudioFile2;
			AGATAudioFile agataudioFile = (agataudioFile2 = AGATAudioFile.OpenAudioFileAtPath(info.GetStreamingAssetFullPath()));
			GATData[] array;
			try
			{
				array = GATAudioLoader.SharedInstance.LoadSync(agataudioFile, mode);
			}
			finally
			{
				if (agataudioFile2 != null)
				{
					((IDisposable)agataudioFile2).Dispose();
				}
			}
			if (array.Length == 1)
			{
				loadedSamples.Add(info.Name, array[0]);
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				loadedSamples.Add(string.Format("{0}_{1}", info.Name, i), array[i]);
			}
		}

		// Token: 0x04001E9F RID: 7839
		[SerializeField]
		private int _sampleRate;

		// Token: 0x04001EA0 RID: 7840
		[SerializeField]
		private List<GATSampleInfo> _sampleInfos = new List<GATSampleInfo>();

		// Token: 0x04001EA1 RID: 7841
		[SerializeField]
		private int _totalUncompressedBytes;

		// Token: 0x04001EA2 RID: 7842
		private string _humanReadableUncompressedSize;
	}
}
