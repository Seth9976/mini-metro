using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000404 RID: 1028
	public class GATRealTimeADSR
	{
		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x000FDDEF File Offset: 0x000FBFEF
		// (set) Token: 0x060029D7 RID: 10711 RVA: 0x000FDDF7 File Offset: 0x000FBFF7
		public bool IsPlaying { get; private set; }

		// Token: 0x060029D8 RID: 10712 RVA: 0x000FDE00 File Offset: 0x000FC000
		public GATRealTimeADSR(IGATDataOwner dataOwner)
		{
			this._dataOwner = dataOwner;
			this._currentState = GATRealTimeADSR.State.Attack;
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000FDE18 File Offset: 0x000FC018
		public bool TrySetEnvelope(int offset, int attack, int decay, int sustain, int release, int loopCrossfade = -1)
		{
			if (this.IsPlaying)
			{
				Debug.LogWarning("Envelope parameters cannot be updated while the sample is playing.");
				return false;
			}
			int num = ((loopCrossfade == -1) ? sustain : loopCrossfade);
			if (offset + attack + decay < num)
			{
				Debug.LogError("loopCrossfade must be smaller than offset + attack + decay ");
				return false;
			}
			this._attackStartIndex = offset;
			this._decayStartIndex = this._attackStartIndex + attack;
			if (sustain > 0)
			{
				this._loopStartIndex = this._decayStartIndex + decay;
				this._loopEndIndex = this._loopStartIndex + sustain;
				this._loopCrossfadeLength = loopCrossfade;
			}
			else
			{
				this._noLoop = true;
				this._loopStartIndex = this._decayStartIndex + decay;
				this._loopEndIndex = this._loopStartIndex;
				this._releaseIndex = this._loopStartIndex;
				this._endIndex = this._loopStartIndex + release;
			}
			this._attackLength = attack;
			this._releaseLength = release;
			return true;
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x000FDEE8 File Offset: 0x000FC0E8
		public void PlayThroughTrack(int trackNb, float gain = 1f)
		{
			this.IsPlaying = true;
			this._keepLooping = true;
			this._nextIndex = this._attackStartIndex;
			this._currentState = GATRealTimeADSR.State.Attack;
			this._data = this._dataOwner.AudioData;
			if (!this._noLoop)
			{
				this.UpdateZeroCrossings();
			}
			GATManager.DefaultPlayer.PlayData(this._data, trackNb, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000FDF54 File Offset: 0x000FC154
		public void PlayThroughTrack(GATPlayer player, int trackNb, float gain = 1f)
		{
			this.IsPlaying = true;
			this._keepLooping = true;
			this._nextIndex = this._attackStartIndex;
			this._currentState = GATRealTimeADSR.State.Attack;
			this._data = this._dataOwner.AudioData;
			if (!this._noLoop)
			{
				this.UpdateZeroCrossings();
			}
			player.PlayData(this._data, trackNb, gain, new GATPlayer.OnShouldMixSample(this.PlayerWillMixSample));
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000FDFBC File Offset: 0x000FC1BC
		public void Release()
		{
			this._keepLooping = false;
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x000FDFC8 File Offset: 0x000FC1C8
		private void UpdateZeroCrossings()
		{
			bool flag;
			this._loopStartIndex = this._data.NextZeroCrossing(this._loopStartIndex, out flag);
			bool flag2 = flag;
			while (flag2 != flag)
			{
				this._loopEndIndex = this._data.NextZeroCrossing(this._loopEndIndex, out flag2);
			}
			this._loopLength = this._loopEndIndex - this._loopStartIndex;
			if (this._loopCrossfadeLength == -1)
			{
				this._loopCrossfadeLength = this._loopLength;
			}
			this._loopCrossfadeIndex = this._loopEndIndex - this._loopCrossfadeLength;
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x000FE04C File Offset: 0x000FC24C
		private bool PlayerWillMixSample(IGATBufferedSample sample, int length, float[] audioBuffer)
		{
			int num = 0;
			int num2 = length;
			int num3;
			float num4;
			switch (this._currentState)
			{
			case GATRealTimeADSR.State.Attack:
				if (this._nextIndex >= this._decayStartIndex)
				{
					this._currentState = GATRealTimeADSR.State.Decay;
				}
				else
				{
					if (sample.IsFirstChunk && length > this._attackLength)
					{
						num3 = this._attackLength;
					}
					else
					{
						num3 = length;
					}
					num4 = (float)(this._nextIndex - this._attackStartIndex) / (float)this._attackLength;
					float num5;
					if (this._nextIndex + num3 < this._decayStartIndex)
					{
						num5 = (float)(this._nextIndex + num3 - this._attackStartIndex) / (float)this._attackLength;
						this._data.CopySmoothedGainTo(this._nextIndex, sample.ProcessingBuffer, 0, num3, num4, num5);
						this._nextIndex += num3;
						goto IL_04A3;
					}
					num3 = this._decayStartIndex - this._nextIndex;
					num5 = 1f;
					this._data.CopySmoothedGainTo(this._nextIndex, sample.ProcessingBuffer, 0, num3, num4, num5);
					this._nextIndex = this._decayStartIndex;
					num = num3;
					this._currentState = GATRealTimeADSR.State.Decay;
				}
				break;
			case GATRealTimeADSR.State.Decay:
				break;
			case GATRealTimeADSR.State.Sustain:
				goto IL_01CC;
			case GATRealTimeADSR.State.SustainCrossfade:
				goto IL_0285;
			case GATRealTimeADSR.State.Release:
				goto IL_03DF;
			default:
				goto IL_04A3;
			}
			num3 = GATInfo.AudioBufferSizePerChannel - num;
			if (this._nextIndex + num3 < this._loopStartIndex)
			{
				this._data.CopyTo(sample.ProcessingBuffer, num, this._nextIndex, num3);
				this._nextIndex += num3;
				goto IL_04A3;
			}
			num3 = this._loopStartIndex - this._nextIndex;
			this._data.CopyTo(sample.ProcessingBuffer, num, this._nextIndex, num3);
			this._nextIndex = this._loopStartIndex;
			num += num3;
			if (this._noLoop)
			{
				this._currentState = GATRealTimeADSR.State.Release;
				goto IL_03DF;
			}
			if (this._loopCrossfadeLength == this._loopLength)
			{
				this._currentState = GATRealTimeADSR.State.SustainCrossfade;
				goto IL_0285;
			}
			this._currentState = GATRealTimeADSR.State.Sustain;
			IL_01CC:
			num3 = GATInfo.AudioBufferSizePerChannel - num;
			if (this._nextIndex + num3 < this._loopCrossfadeIndex)
			{
				this._data.CopyTo(sample.ProcessingBuffer, num, this._nextIndex, num3);
				this._nextIndex += num3;
				goto IL_04A3;
			}
			num3 = this._loopCrossfadeIndex - this._nextIndex;
			this._data.CopyTo(sample.ProcessingBuffer, num, this._nextIndex, num3);
			num += num3;
			this._nextIndex += num3;
			if (!this._keepLooping)
			{
				this._releaseIndex = this._nextIndex;
				this._endIndex = this._nextIndex + this._releaseLength;
				this._currentState = GATRealTimeADSR.State.Release;
				goto IL_03DF;
			}
			this._currentState = GATRealTimeADSR.State.SustainCrossfade;
			IL_0285:
			num3 = GATInfo.AudioBufferSizePerChannel - num;
			int num6 = this._nextIndex - this._loopCrossfadeIndex;
			num4 = 1f - (float)num6 / (float)this._loopCrossfadeLength;
			if (this._nextIndex + num3 <= this._loopEndIndex)
			{
				float num5 = 1f - (float)(num6 + num3) / (float)this._loopCrossfadeLength;
				this._data.CopySmoothedGainTo(this._nextIndex, sample.ProcessingBuffer, num, num3, num4, num5);
				this._data.MixSmoothedGainTo(this._loopStartIndex - (this._loopCrossfadeLength - num6), sample.ProcessingBuffer, num, num3, 1f - num4, 1f - num5);
				this._nextIndex += num3;
				goto IL_04A3;
			}
			num3 = this._loopEndIndex - this._nextIndex;
			this._data.CopySmoothedGainTo(this._nextIndex, sample.ProcessingBuffer, num, num3, num4, 0f);
			this._data.MixSmoothedGainTo(this._loopStartIndex - (this._loopCrossfadeLength - num6), sample.ProcessingBuffer, num, num3, 1f - num4, 1f);
			num += num3;
			this._nextIndex = this._loopStartIndex;
			if (this._keepLooping)
			{
				this._currentState = GATRealTimeADSR.State.Sustain;
				goto IL_01CC;
			}
			this._releaseIndex = this._loopStartIndex;
			this._endIndex = this._loopStartIndex + this._releaseLength;
			this._currentState = GATRealTimeADSR.State.Release;
			IL_03DF:
			num3 = GATInfo.AudioBufferSizePerChannel - num;
			num4 = 1f - (float)(this._nextIndex - this._releaseIndex) / (float)this._releaseLength;
			if (this._nextIndex + num3 >= this._endIndex)
			{
				float num5 = 0f;
				sample.IsLastChunk = true;
				this.IsPlaying = false;
				num3 = this._endIndex - this._nextIndex;
				num2 = num3 + num;
				this._data.CopySmoothedGainTo(this._nextIndex, sample.ProcessingBuffer, num, num3, num4, num5);
			}
			else
			{
				float num5 = 1f - (float)(this._nextIndex + num3 - this._releaseIndex) / (float)this._releaseLength;
				this._data.CopySmoothedGainTo(this._nextIndex, sample.ProcessingBuffer, num, num3, num4, num5);
				this._nextIndex += num3;
			}
			IL_04A3:
			sample.NextIndex = this._nextIndex;
			sample.Track.MixFrom(sample.ProcessingBuffer, 0, sample.OffsetInBuffer, num2, 1f);
			return false;
		}

		// Token: 0x04001CBE RID: 7358
		private IGATDataOwner _dataOwner;

		// Token: 0x04001CBF RID: 7359
		private GATData _data;

		// Token: 0x04001CC0 RID: 7360
		private GATRealTimeADSR.State _currentState;

		// Token: 0x04001CC1 RID: 7361
		private int _attackStartIndex;

		// Token: 0x04001CC2 RID: 7362
		private int _decayStartIndex;

		// Token: 0x04001CC3 RID: 7363
		private int _loopStartIndex;

		// Token: 0x04001CC4 RID: 7364
		private int _loopEndIndex;

		// Token: 0x04001CC5 RID: 7365
		private int _releaseIndex;

		// Token: 0x04001CC6 RID: 7366
		private int _endIndex;

		// Token: 0x04001CC7 RID: 7367
		private int _nextIndex;

		// Token: 0x04001CC8 RID: 7368
		private int _loopCrossfadeIndex;

		// Token: 0x04001CC9 RID: 7369
		private int _attackLength;

		// Token: 0x04001CCA RID: 7370
		private int _loopLength;

		// Token: 0x04001CCB RID: 7371
		private int _releaseLength;

		// Token: 0x04001CCC RID: 7372
		private int _loopCrossfadeLength;

		// Token: 0x04001CCD RID: 7373
		private bool _keepLooping;

		// Token: 0x04001CCE RID: 7374
		private bool _noLoop;

		// Token: 0x02000405 RID: 1029
		private enum State
		{
			// Token: 0x04001CD0 RID: 7376
			Attack,
			// Token: 0x04001CD1 RID: 7377
			Decay,
			// Token: 0x04001CD2 RID: 7378
			Sustain,
			// Token: 0x04001CD3 RID: 7379
			SustainCrossfade,
			// Token: 0x04001CD4 RID: 7380
			Release
		}
	}
}
