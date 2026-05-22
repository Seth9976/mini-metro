using System;

namespace GAudio
{
	// Token: 0x02000478 RID: 1144
	public class GATActiveSampleBank : GATSampleBank
	{
		// Token: 0x06002DA1 RID: 11681 RVA: 0x00109109 File Offset: 0x00107309
		public virtual IGATProcessedSample GetProcessedSample(string sampleName, GATEnvelope envelope, double pitch = 1.0)
		{
			return this._cache.GetProcessedSample(this._samplesByName[sampleName], pitch, envelope);
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x00109124 File Offset: 0x00107324
		public virtual IGATProcessedSample GetProcessedSample(int indexInBank, GATEnvelope envelope, double pitch = 1.0)
		{
			return this._cache.GetProcessedSample(this._allSamples[indexInBank], pitch, envelope);
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x0010913F File Offset: 0x0010733F
		public void FlushCacheForEnvelope(GATEnvelope envelope)
		{
			if (this._cache == null)
			{
				return;
			}
			this._cache.FlushCacheForEnvelope(envelope);
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x00109156 File Offset: 0x00107356
		public override void AddSample(GATData data, string sampleName)
		{
			base.AddSample(data, sampleName);
			if (this._cache == null)
			{
				this._cache = new GATProcessedSamplesCache(this._totalCapacity);
			}
			this._cache.AddSample(data);
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x00109188 File Offset: 0x00107388
		public override void RemoveSample(string name)
		{
			GATData gatdata = this._samplesByName[name];
			base.RemoveSample(name);
			this._cache.RemoveSample(gatdata);
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x001091B5 File Offset: 0x001073B5
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.CleanUpCache();
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x001091C3 File Offset: 0x001073C3
		protected virtual void CleanUpCache()
		{
			if (this._cache == null)
			{
				return;
			}
			this._cache.Dispose();
			this._cache = null;
		}

		// Token: 0x04001E80 RID: 7808
		private GATProcessedSamplesCache _cache;
	}
}
