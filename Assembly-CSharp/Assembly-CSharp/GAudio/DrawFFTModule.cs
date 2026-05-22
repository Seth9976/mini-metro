using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x020003F5 RID: 1013
	public class DrawFFTModule : DrawAudioModule
	{
		// Token: 0x0600297B RID: 10619 RVA: 0x000FCC2E File Offset: 0x000FAE2E
		protected override void Start()
		{
			this._fromIndex = this.fftModule.FirstOutputBinIndex;
			this._toIndex = this.fftModule.LastOutputBinIndex;
			this._vertexCount = this._toIndex - this._fromIndex;
			base.Start();
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x000FCC6B File Offset: 0x000FAE6B
		protected override void SetVertexCount()
		{
			this._lineRenderer.positionCount = this._vertexCount;
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x000FCC80 File Offset: 0x000FAE80
		protected override void HandleAudioDataUpdate()
		{
			if (this.fftModule == null)
			{
				return;
			}
			this.fftModule.RealFFT(this._data);
			int num = this._fromIndex;
			for (int i = 0; i < this._vertexCount; i++)
			{
				this._lineRenderer.SetPosition(i, new Vector3((float)i * this.xFactor, this._data[num] * this.yFactor, 0f));
				num++;
			}
			Array.Clear(this._data, 0, this._data.Length);
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x000FCD0C File Offset: 0x000FAF0C
		protected override void HandleNoMoreData()
		{
			for (int i = 0; i < this._vertexCount; i++)
			{
				this._lineRenderer.SetPosition(i, new Vector3((float)i * this.xFactor, 0f, 0f));
			}
		}

		// Token: 0x04001C70 RID: 7280
		public FFTModule fftModule;

		// Token: 0x04001C71 RID: 7281
		private int _fromIndex;

		// Token: 0x04001C72 RID: 7282
		private int _toIndex;

		// Token: 0x04001C73 RID: 7283
		private int _vertexCount;
	}
}
