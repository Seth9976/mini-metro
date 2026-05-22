using System;
using System.Collections.Generic;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000479 RID: 1145
	public class GATProcessedSamplesCache : IDisposable
	{
		// Token: 0x06002DA9 RID: 11689 RVA: 0x001091E8 File Offset: 0x001073E8
		public GATProcessedSamplesCache(List<GATData> sourceSamples, int extraCapacity = 0)
		{
			this._processedChunksInMemory = new Dictionary<GATData, List<GATProcessedSamplesCache.ProcessedAudioChunk>>(sourceSamples.Count + extraCapacity);
			for (int i = 0; i < sourceSamples.Count; i++)
			{
				this._processedChunksInMemory.Add(sourceSamples[i], new List<GATProcessedSamplesCache.ProcessedAudioChunk>());
			}
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x00109236 File Offset: 0x00107436
		public GATProcessedSamplesCache(int capacity)
		{
			this._processedChunksInMemory = new Dictionary<GATData, List<GATProcessedSamplesCache.ProcessedAudioChunk>>(capacity);
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x0010924A File Offset: 0x0010744A
		public void AddSample(GATData sample)
		{
			this._processedChunksInMemory.Add(sample, new List<GATProcessedSamplesCache.ProcessedAudioChunk>());
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x00109260 File Offset: 0x00107460
		public IGATProcessedSample GetProcessedSample(GATData sourceSample, double pitch, GATEnvelope envelope)
		{
			if (envelope == null)
			{
				envelope = GATEnvelope.nullEnvelope;
			}
			List<GATProcessedSamplesCache.ProcessedAudioChunk> list = this._processedChunksInMemory[sourceSample];
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].envelope == envelope && list[i].Pitch == pitch)
				{
					return list[i];
				}
			}
			GATProcessedSamplesCache.ProcessedAudioChunk processedAudioChunk = new GATProcessedSamplesCache.ProcessedAudioChunk(sourceSample, envelope, this, pitch);
			list.Add(processedAudioChunk);
			return processedAudioChunk;
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x001092D0 File Offset: 0x001074D0
		public void RemoveSample(GATData sample)
		{
			List<GATProcessedSamplesCache.ProcessedAudioChunk> list = this._processedChunksInMemory[sample];
			for (int i = 0; i < list.Count; i++)
			{
				list[i].CleanUp();
			}
			this._processedChunksInMemory.Remove(sample);
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x00109314 File Offset: 0x00107514
		public void FlushCacheForEnvelope(GATEnvelope envelope)
		{
			List<GATProcessedSamplesCache.ProcessedAudioChunk> list = new List<GATProcessedSamplesCache.ProcessedAudioChunk>();
			if (envelope == null)
			{
				envelope = GATEnvelope.nullEnvelope;
			}
			foreach (KeyValuePair<GATData, List<GATProcessedSamplesCache.ProcessedAudioChunk>> keyValuePair in this._processedChunksInMemory)
			{
				List<GATProcessedSamplesCache.ProcessedAudioChunk> value = keyValuePair.Value;
				if (value.Count != 0)
				{
					for (int i = 0; i < value.Count; i++)
					{
						GATProcessedSamplesCache.ProcessedAudioChunk processedAudioChunk = value[i];
						if (processedAudioChunk.envelope == envelope)
						{
							processedAudioChunk.CleanUp();
							list.Add(processedAudioChunk);
						}
					}
					if (list.Count > 0)
					{
						for (int i = 0; i < list.Count; i++)
						{
							value.Remove(list[i]);
						}
						list.Clear();
					}
				}
			}
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x001093E0 File Offset: 0x001075E0
		private void RemoveChunkFromCache(GATProcessedSamplesCache.ProcessedAudioChunk chunk)
		{
			if (this._processedChunksInMemory.Count == 0)
			{
				return;
			}
			this._processedChunksInMemory[chunk.sourceSample].Remove(chunk);
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x00109408 File Offset: 0x00107608
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x00109417 File Offset: 0x00107617
		private void Dispose(bool explicitly)
		{
			if (this._disposed)
			{
				return;
			}
			if (explicitly)
			{
				this.FreeAll();
			}
			this._disposed = true;
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x00109434 File Offset: 0x00107634
		~GATProcessedSamplesCache()
		{
			this.Dispose(false);
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x00109464 File Offset: 0x00107664
		private void FreeAll()
		{
			foreach (KeyValuePair<GATData, List<GATProcessedSamplesCache.ProcessedAudioChunk>> keyValuePair in this._processedChunksInMemory)
			{
				List<GATProcessedSamplesCache.ProcessedAudioChunk> value = keyValuePair.Value;
				if (value.Count != 0)
				{
					for (int i = 0; i < value.Count; i++)
					{
						value[i].CleanUp();
					}
				}
			}
			this._processedChunksInMemory.Clear();
		}

		// Token: 0x04001E81 RID: 7809
		private Dictionary<GATData, List<GATProcessedSamplesCache.ProcessedAudioChunk>> _processedChunksInMemory;

		// Token: 0x04001E82 RID: 7810
		private bool _disposed;

		// Token: 0x0200047A RID: 1146
		private class ProcessedAudioChunk : RetainableObject, IGATProcessedSample, IRetainable, IGATDataOwner
		{
			// Token: 0x17000B29 RID: 2857
			// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x001094E8 File Offset: 0x001076E8
			// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x001094F0 File Offset: 0x001076F0
			public double Pitch
			{
				get
				{
					return this._pitch;
				}
				set
				{
					this.SetPitch(value);
				}
			}

			// Token: 0x06002DB6 RID: 11702 RVA: 0x001094F9 File Offset: 0x001076F9
			public IGATBufferedSampleOptions Play(AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return GATManager.DefaultPlayer.PlayData(this._audioData, panInfo, gain, mixCallback);
			}

			// Token: 0x06002DB7 RID: 11703 RVA: 0x00109514 File Offset: 0x00107714
			public IGATBufferedSampleOptions Play(GATPlayer player, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return player.PlayData(this._audioData, panInfo, gain, mixCallback);
			}

			// Token: 0x06002DB8 RID: 11704 RVA: 0x0010952C File Offset: 0x0010772C
			public IGATBufferedSampleOptions Play(int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return GATManager.DefaultPlayer.PlayData(this._audioData, trackNb, gain, mixCallback);
			}

			// Token: 0x06002DB9 RID: 11705 RVA: 0x00109547 File Offset: 0x00107747
			public IGATBufferedSampleOptions Play(GATPlayer player, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return player.PlayData(this._audioData, trackNb, gain, mixCallback);
			}

			// Token: 0x06002DBA RID: 11706 RVA: 0x0010955F File Offset: 0x0010775F
			public IGATBufferedSampleOptions PlayScheduled(double dspTime, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return GATManager.DefaultPlayer.PlayDataScheduled(this._audioData, dspTime, panInfo, gain, mixCallback);
			}

			// Token: 0x06002DBB RID: 11707 RVA: 0x0010957C File Offset: 0x0010777C
			public IGATBufferedSampleOptions PlayScheduled(GATPlayer player, double dspTime, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return player.PlayDataScheduled(this._audioData, dspTime, panInfo, gain, mixCallback);
			}

			// Token: 0x06002DBC RID: 11708 RVA: 0x00109596 File Offset: 0x00107796
			public IGATBufferedSampleOptions PlayScheduled(double dspTime, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return GATManager.DefaultPlayer.PlayDataScheduled(this._audioData, dspTime, trackNb, gain, mixCallback);
			}

			// Token: 0x06002DBD RID: 11709 RVA: 0x001095B3 File Offset: 0x001077B3
			public IGATBufferedSampleOptions PlayScheduled(GATPlayer player, double dspTime, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
			{
				this.UpdateAudioData();
				return player.PlayDataScheduled(this._audioData, dspTime, trackNb, gain, mixCallback);
			}

			// Token: 0x06002DBE RID: 11710 RVA: 0x001095D0 File Offset: 0x001077D0
			public void UpdateAudioData()
			{
				if (this._lastDataChange < this.envelope.LastChangeTime)
				{
					this._needsDataUpdate = true;
					this._lastDataChange = AudioSettings.dspTime;
					if (this._lastLengthChange < this.envelope.LastLengthChangeTime)
					{
						this._needsNewContainer = true;
						this._lastLengthChange = this._lastDataChange;
						this._cachedLength = this.envelope.Length;
					}
				}
				if (!this._needsDataUpdate)
				{
					return;
				}
				if (!this._needsNewContainer)
				{
					this.CheckNeedsNewContainer();
				}
				if (this._needsNewContainer)
				{
					this.UpdateContainer();
				}
				else if (!this._needsDataUpdate)
				{
					return;
				}
				this.FillAndProcessData();
			}

			// Token: 0x17000B2A RID: 2858
			// (get) Token: 0x06002DBF RID: 11711 RVA: 0x0010966F File Offset: 0x0010786F
			GATData IGATDataOwner.AudioData
			{
				get
				{
					this.UpdateAudioData();
					return this._audioData;
				}
			}

			// Token: 0x06002DC0 RID: 11712 RVA: 0x00109680 File Offset: 0x00107880
			public ProcessedAudioChunk(GATData sourcesample, GATEnvelope ienvelope, GATProcessedSamplesCache parentCache, double pitch = 1.0)
			{
				this.sourceSample = sourcesample;
				this.envelope = ienvelope;
				this._parentCache = parentCache;
				if (this.envelope == GATEnvelope.nullEnvelope)
				{
					this._cachedLength = sourcesample.Count;
				}
				else
				{
					this._cachedLength = this.envelope.Length;
				}
				this.SetPitch(pitch);
			}

			// Token: 0x06002DC1 RID: 11713 RVA: 0x001096EC File Offset: 0x001078EC
			private void SetPitch(double newPitch)
			{
				if (newPitch == this._nextPitch)
				{
					return;
				}
				this._nextPitch = newPitch;
				this._needsDataUpdate = true;
				if (this.envelope == GATEnvelope.nullEnvelope)
				{
					this._cachedLength = GATMaths.ResampledLength(this.sourceSample.Count, this._nextPitch);
					this._needsNewContainer = true;
				}
			}

			// Token: 0x06002DC2 RID: 11714 RVA: 0x00109741 File Offset: 0x00107941
			public void CleanUp()
			{
				if (this._audioData != null)
				{
					this._audioData.Release();
					this._audioData = null;
				}
			}

			// Token: 0x06002DC3 RID: 11715 RVA: 0x00109760 File Offset: 0x00107960
			protected virtual void FillAndProcessData()
			{
				if (this._nextPitch == 1.0)
				{
					this.FillWithSampleData(this.envelope.Offset, this._cachedLength);
				}
				else
				{
					this.FillWithResampledData(this.envelope.Offset, this._cachedLength, this._nextPitch);
				}
				this._pitch = this._nextPitch;
				this.envelope.ProcessSample(this._audioData);
				this._needsDataUpdate = false;
			}

			// Token: 0x06002DC4 RID: 11716 RVA: 0x001097D8 File Offset: 0x001079D8
			protected override void Discard()
			{
				this.CleanUp();
				this._parentCache.RemoveChunkFromCache(this);
				this._retainCount = 0;
			}

			// Token: 0x06002DC5 RID: 11717 RVA: 0x001097F3 File Offset: 0x001079F3
			private void CheckNeedsNewContainer()
			{
				if (this._needsDataUpdate && this._audioData.RetainCount > 1)
				{
					this._needsNewContainer = true;
				}
			}

			// Token: 0x06002DC6 RID: 11718 RVA: 0x00109812 File Offset: 0x00107A12
			private void UpdateContainer()
			{
				if (this._audioData != null)
				{
					this._audioData.Release();
				}
				this._audioData = GATManager.GetDataContainer(this._cachedLength);
				this._audioData.Retain();
			}

			// Token: 0x06002DC7 RID: 11719 RVA: 0x00109844 File Offset: 0x00107A44
			private void FillWithSampleData(int fromIndex, int length)
			{
				int num = ((fromIndex + length > this.sourceSample.Count) ? (this.sourceSample.Count - fromIndex) : length);
				if (num < 0)
				{
					return;
				}
				this.sourceSample.CopyTo(this._audioData, 0, fromIndex, num);
			}

			// Token: 0x06002DC8 RID: 11720 RVA: 0x00109890 File Offset: 0x00107A90
			private void FillWithResampledData(int fromIndex, int targetLength, double pitch)
			{
				int num = GATMaths.ClampedResampledLength(this.sourceSample.Count - fromIndex, targetLength, pitch);
				if (num < 0)
				{
					return;
				}
				this.sourceSample.ResampleCopyTo(fromIndex, this._audioData, num, pitch);
				if (num < targetLength)
				{
					this._audioData.Clear(num, this._audioData.Count - num);
				}
			}

			// Token: 0x04001E83 RID: 7811
			private double _pitch;

			// Token: 0x04001E84 RID: 7812
			private double _nextPitch;

			// Token: 0x04001E85 RID: 7813
			public readonly GATEnvelope envelope;

			// Token: 0x04001E86 RID: 7814
			protected readonly GATProcessedSamplesCache _parentCache;

			// Token: 0x04001E87 RID: 7815
			protected GATData _audioData;

			// Token: 0x04001E88 RID: 7816
			protected bool _needsNewContainer = true;

			// Token: 0x04001E89 RID: 7817
			protected bool _needsDataUpdate = true;

			// Token: 0x04001E8A RID: 7818
			protected int _cachedLength;

			// Token: 0x04001E8B RID: 7819
			private double _lastLengthChange;

			// Token: 0x04001E8C RID: 7820
			private double _lastDataChange;

			// Token: 0x04001E8D RID: 7821
			public readonly GATData sourceSample;
		}
	}
}
