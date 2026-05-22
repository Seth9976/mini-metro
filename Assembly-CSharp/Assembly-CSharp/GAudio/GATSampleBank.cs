using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200047C RID: 1148
	[ExecuteInEditMode]
	public class GATSampleBank : MonoBehaviour
	{
		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002DCA RID: 11722 RVA: 0x001098F0 File Offset: 0x00107AF0
		public GATSoundBank SoundBank
		{
			get
			{
				return this._soundBank;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x001098F8 File Offset: 0x00107AF8
		public List<GATSoundBank> SoundBanks
		{
			get
			{
				return this._SoundBanks;
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x00109900 File Offset: 0x00107B00
		// (set) Token: 0x06002DCD RID: 11725 RVA: 0x00109908 File Offset: 0x00107B08
		public bool LoadInAwake
		{
			get
			{
				return this._loadInAwake;
			}
			set
			{
				if (this._loadInAwake == value)
				{
					return;
				}
				this._loadInAwake = value;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x0010991B File Offset: 0x00107B1B
		// (set) Token: 0x06002DCF RID: 11727 RVA: 0x00109923 File Offset: 0x00107B23
		public GATDataAllocationMode AllocationMode
		{
			get
			{
				return this._allocationMode;
			}
			set
			{
				if (!this.IsLoaded)
				{
					this._allocationMode = value;
				}
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002DD0 RID: 11728 RVA: 0x00109934 File Offset: 0x00107B34
		public string[] AllSampleNames
		{
			get
			{
				if (!this.IsLoaded)
				{
					return null;
				}
				if (this._allKeys == null)
				{
					this._allKeys = new string[this._samplesByName.Count];
					this._samplesByName.Keys.CopyTo(this._allKeys, 0);
				}
				return this._allKeys;
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x00109986 File Offset: 0x00107B86
		public int NumberOfSamplesInBank
		{
			get
			{
				if (this._allSamples == null)
				{
					return 0;
				}
				return this._allSamples.Count;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002DD2 RID: 11730 RVA: 0x0010999D File Offset: 0x00107B9D
		public bool IsLoaded
		{
			get
			{
				return this._allSamples != null;
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x001099A8 File Offset: 0x00107BA8
		public virtual void LoadAll()
		{
			if (this._soundBank == null)
			{
				return;
			}
			if (this._allSamples == null)
			{
				this.InitCollections();
			}
			foreach (KeyValuePair<string, GATData> keyValuePair in this._soundBank.LoadAll(this._allocationMode))
			{
				this.AddSample(keyValuePair.Value, keyValuePair.Key);
			}
			this._allKeys = null;
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x00109A38 File Offset: 0x00107C38
		public void LoadSamplesNamed(List<string> sampleNames)
		{
			foreach (KeyValuePair<string, GATData> keyValuePair in this._soundBank.LoadSamplesNamed(sampleNames, this._allocationMode))
			{
				this.AddSample(keyValuePair.Value, keyValuePair.Key);
			}
			this._allKeys = null;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x00109AAC File Offset: 0x00107CAC
		public void LoadStreamingAssetsAsync(List<string> sampleNames, OperationCompletedHandler onCompleted)
		{
			string[] fullPathsInStreamingAssets = this._soundBank.GetFullPathsInStreamingAssets(sampleNames);
			GATAudioLoader.SharedInstance.LoadFilesToSampleBank(fullPathsInStreamingAssets, PathRelativeType.Absolute, this, this._allocationMode, onCompleted, false);
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x00109ADC File Offset: 0x00107CDC
		public virtual void UnloadAll()
		{
			if (this._allSamples == null)
			{
				return;
			}
			if (this._allSamples != null)
			{
				for (int i = 0; i < this._allSamples.Count; i++)
				{
					this._allSamples[i].Release();
				}
			}
			this._samplesByName = null;
			this._allKeys = null;
			this._allSamples = null;
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x00109B36 File Offset: 0x00107D36
		public virtual void AddSample(GATData data, string sampleName)
		{
			if (this._allSamples == null)
			{
				this.InitCollections();
			}
			data.SampleName = sampleName;
			this._samplesByName.Add(sampleName, data);
			this._allSamples.Add(data);
			data.Retain();
			this._allKeys = null;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x00109B74 File Offset: 0x00107D74
		public void AddLoadedFile(GATData[] channelsData, string fileName)
		{
			if (this._allSamples == null)
			{
				this.InitCollections();
			}
			fileName = Path.GetFileNameWithoutExtension(fileName);
			if (channelsData.Length == 1)
			{
				this.AddSample(channelsData[0], fileName);
				return;
			}
			for (int i = 0; i < channelsData.Length; i++)
			{
				this.AddSample(channelsData[i], string.Format("{0}_{1}", fileName, i.ToString()));
			}
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x00109BD4 File Offset: 0x00107DD4
		public virtual void RemoveSample(string sampleName)
		{
			GATData gatdata = this._samplesByName[sampleName];
			gatdata.Release();
			this._samplesByName.Remove(sampleName);
			this._allSamples.Remove(gatdata);
			this._allKeys = null;
			if (this._allSamples.Count == 0)
			{
				this._allSamples = null;
				this._samplesByName = null;
			}
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x00109C30 File Offset: 0x00107E30
		public void RemoveSamples(List<string> sampleNames)
		{
			for (int i = 0; i < sampleNames.Count; i++)
			{
				this.RemoveSample(sampleNames[i]);
			}
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x00109C5B File Offset: 0x00107E5B
		public bool ContainsSampleNamed(string sampleName)
		{
			return this._samplesByName != null && this._samplesByName.ContainsKey(sampleName);
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x00109C73 File Offset: 0x00107E73
		public GATData GetAudioData(string sampleName)
		{
			return this._samplesByName[sampleName];
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x00109C81 File Offset: 0x00107E81
		public virtual GATData GetAudioData(int indexInBank)
		{
			return this._allSamples[indexInBank];
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x00109C8F File Offset: 0x00107E8F
		public void FillWithSampleData(GATData data, string sampleName, int fromIndex, int length)
		{
			this.FillWithSampleData(this._samplesByName[sampleName], data, fromIndex, length);
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x00109CA7 File Offset: 0x00107EA7
		public void FillWithSampleData(GATData data, int indexInBank, int fromIndex, int length)
		{
			this.FillWithSampleData(this._allSamples[indexInBank], data, fromIndex, length);
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x00109CBF File Offset: 0x00107EBF
		public void FillWithResampledData(GATData data, string sampleName, int fromIndex, int targetLength, double pitch)
		{
			this.FillWithResampledData(this._samplesByName[sampleName], data, fromIndex, targetLength, pitch);
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x00109CD9 File Offset: 0x00107ED9
		public void FillWithResampledData(GATData data, int indexInBank, int fromIndex, int targetLength, double pitch)
		{
			this.FillWithResampledData(this._allSamples[indexInBank], data, fromIndex, targetLength, pitch);
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x00109CF4 File Offset: 0x00107EF4
		public GATData GetClosestSampleForMidiCode(float midiCode, out float pitchShift)
		{
			int num = this._allSamples.Count - 1;
			float num2 = float.MaxValue;
			for (int i = 0; i < this._allSamples.Count; i++)
			{
				GATSampleInfo gatsampleInfo = this._soundBank.SampleInfos[i];
				float num3 = Mathf.Abs(midiCode - (float)gatsampleInfo.MidiCode);
				if (num3 >= num2)
				{
					num = i - 1;
					break;
				}
				num2 = num3;
			}
			pitchShift = GATMaths.GetRatioForInterval(midiCode - (float)this._soundBank.SampleInfos[num].MidiCode);
			return this._allSamples[num];
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x00109D89 File Offset: 0x00107F89
		protected virtual void Awake()
		{
			this.UpdateSoundBank();
			if (this._loadInAwake)
			{
				this.LoadAll();
			}
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x00109DA0 File Offset: 0x00107FA0
		protected virtual void InitCollections()
		{
			int num = this.extraCapacity;
			if (this._soundBank != null)
			{
				num += this._soundBank.SampleInfos.Count;
			}
			this._samplesByName = new Dictionary<string, GATData>(num);
			this._allSamples = new List<GATData>(num);
			this._totalCapacity = num;
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x00109DF4 File Offset: 0x00107FF4
		public void UpdateSoundBank()
		{
			if (this._soundBank == null && this._SoundBanks.Count == 0)
			{
				return;
			}
			GATSoundBank gatsoundBank = null;
			for (int i = 0; i < this._SoundBanks.Count; i++)
			{
				gatsoundBank = this._SoundBanks[i];
				if (!(gatsoundBank == null) && gatsoundBank.SampleRate == GATInfo.OutputSampleRate)
				{
					this._soundBank = gatsoundBank;
					break;
				}
			}
			gatsoundBank == null;
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x00004B87 File Offset: 0x00002D87
		private void OnEnable()
		{
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x00109E69 File Offset: 0x00108069
		protected virtual void OnDestroy()
		{
			this.UnloadAll();
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x00109E74 File Offset: 0x00108074
		protected void FillWithSampleData(GATData sourceData, GATData targetData, int fromIndex, int length)
		{
			int num = ((fromIndex + length > sourceData.Count) ? (sourceData.Count - fromIndex) : length);
			if (num < 0)
			{
				return;
			}
			sourceData.CopyTo(targetData, 0, fromIndex, num);
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x00109EAC File Offset: 0x001080AC
		protected void FillWithResampledData(GATData sourceData, GATData targetData, int fromIndex, int targetLength, double pitch)
		{
			int num = GATMaths.ClampedResampledLength(sourceData.Count - fromIndex, targetLength, pitch);
			if (num < 0)
			{
				return;
			}
			sourceData.ResampleCopyTo(fromIndex, targetData, num, pitch);
			if (num < targetLength)
			{
				targetData.Clear(num, targetData.Count - num);
			}
		}

		// Token: 0x04001E8E RID: 7822
		[SerializeField]
		protected List<GATSoundBank> _SoundBanks = new List<GATSoundBank>();

		// Token: 0x04001E8F RID: 7823
		public int extraCapacity;

		// Token: 0x04001E90 RID: 7824
		[SerializeField]
		protected bool _loadInAwake = true;

		// Token: 0x04001E91 RID: 7825
		protected GATSoundBank _soundBank;

		// Token: 0x04001E92 RID: 7826
		[SerializeField]
		protected GATDataAllocationMode _allocationMode;

		// Token: 0x04001E93 RID: 7827
		protected string[] _allKeys;

		// Token: 0x04001E94 RID: 7828
		protected List<GATData> _allSamples;

		// Token: 0x04001E95 RID: 7829
		protected int _totalCapacity;

		// Token: 0x04001E96 RID: 7830
		protected Dictionary<string, GATData> _samplesByName;
	}
}
