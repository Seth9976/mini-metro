using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x020003F6 RID: 1014
	public class FFTModule : MonoBehaviour
	{
		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002980 RID: 10624 RVA: 0x000FCD56 File Offset: 0x000FAF56
		// (set) Token: 0x06002981 RID: 10625 RVA: 0x000FCD5E File Offset: 0x000FAF5E
		public int FirstOutputBinIndex { get; private set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002982 RID: 10626 RVA: 0x000FCD67 File Offset: 0x000FAF67
		// (set) Token: 0x06002983 RID: 10627 RVA: 0x000FCD6F File Offset: 0x000FAF6F
		public int LastOutputBinIndex { get; private set; }

		// Token: 0x06002984 RID: 10628 RVA: 0x000FCD78 File Offset: 0x000FAF78
		public void SetWindow(FFTModule.WindowFunction windowFunction)
		{
			if (this._windowData == null || this._windowData.Length != this._appliedFFTSize)
			{
				this._windowData = new float[this._appliedFFTSize];
			}
			FFTModule.WindowFunction windowFunction2 = this.window;
			if (windowFunction2 == FFTModule.WindowFunction.Hanning)
			{
				GATMaths.MakeHanningWindow(this._windowData);
				return;
			}
			if (windowFunction2 != FFTModule.WindowFunction.Hamming)
			{
				return;
			}
			GATMaths.MakeHammingWindow(this._windowData);
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x000FCDD4 File Offset: 0x000FAFD4
		public void RealFFT(float[] data)
		{
			if (data.Length != this._appliedFFTSize)
			{
				Debug.LogError("Expected data lengt: " + this._appliedFFTSize.ToString() + ", received " + data.Length.ToString());
				return;
			}
			if (this.useWindowFunction)
			{
				for (int i = 0; i < this._appliedFFTSize; i++)
				{
					data[i] *= this._windowData[i];
				}
			}
			this._fft.run(data, this._im, false);
			switch (this.output)
			{
			case FFTModule.FFTOutput.SquareMagnitudes:
				this.ComputeSquareMagnitudes(data);
				break;
			case FFTModule.FFTOutput.Magnitudes:
				this.ComputeMagnitudes(data);
				break;
			case FFTModule.FFTOutput.Decibels:
				this.ComputeDB(data);
				break;
			}
			Array.Clear(this._im, 0, this._im.Length);
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000FCEA4 File Offset: 0x000FB0A4
		private void Awake()
		{
			if (this.fftSize == FFTModule.FFTSize.Custom)
			{
				this._appliedFFTSize = Mathf.NextPowerOfTwo(this.customFftSize);
				if (this._appliedFFTSize != this.customFftSize)
				{
					Debug.LogWarning("This FFT implementation only supports power of 2 lengths, defaulting to next possible value: " + this._appliedFFTSize.ToString());
					this.customFftSize = this._appliedFFTSize;
				}
			}
			else
			{
				this._appliedFFTSize = GATInfo.AudioBufferSizePerChannel;
			}
			if (this.useWindowFunction)
			{
				this.SetWindow(this.window);
			}
			this._im = new float[this._appliedFFTSize];
			this._fft = new FloatFFT();
			uint num = (uint)Mathf.Log((float)this._appliedFFTSize, 2f);
			this._fft.init(num);
			this.FirstOutputBinIndex = this.fromFrequency * this._appliedFFTSize / GATInfo.OutputSampleRate;
			this.LastOutputBinIndex = this.toFrequency * this._appliedFFTSize / GATInfo.OutputSampleRate;
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000FCF90 File Offset: 0x000FB190
		private void ComputeSquareMagnitudes(float[] data)
		{
			for (int i = this.FirstOutputBinIndex; i < this.LastOutputBinIndex; i++)
			{
				data[i] = data[i] * data[i] + this._im[i] * this._im[i];
			}
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x000FCFD0 File Offset: 0x000FB1D0
		private void ComputeMagnitudes(float[] data)
		{
			for (int i = this.FirstOutputBinIndex; i < this.LastOutputBinIndex; i++)
			{
				data[i] = Mathf.Sqrt(data[i] * data[i] + this._im[i] * this._im[i]);
			}
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000FD014 File Offset: 0x000FB214
		private void ComputeDB(float[] data)
		{
			for (int i = this.FirstOutputBinIndex; i < this.LastOutputBinIndex; i++)
			{
				data[i] = 8.685889f * Mathf.Log(Mathf.Sqrt(data[i] * data[i] + this._im[i] * this._im[i]) + float.Epsilon);
			}
		}

		// Token: 0x04001C74 RID: 7284
		public bool useWindowFunction = true;

		// Token: 0x04001C75 RID: 7285
		public int fromFrequency = 40;

		// Token: 0x04001C76 RID: 7286
		public int toFrequency = 22000;

		// Token: 0x04001C77 RID: 7287
		public FFTModule.WindowFunction window;

		// Token: 0x04001C78 RID: 7288
		public FFTModule.FFTOutput output = FFTModule.FFTOutput.Magnitudes;

		// Token: 0x04001C79 RID: 7289
		public FFTModule.FFTSize fftSize;

		// Token: 0x04001C7A RID: 7290
		public int customFftSize = 1024;

		// Token: 0x04001C7B RID: 7291
		private float[] _windowData;

		// Token: 0x04001C7C RID: 7292
		private float[] _im;

		// Token: 0x04001C7D RID: 7293
		private FloatFFT _fft;

		// Token: 0x04001C7E RID: 7294
		private int _appliedFFTSize;

		// Token: 0x020003F7 RID: 1015
		public enum WindowFunction
		{
			// Token: 0x04001C82 RID: 7298
			Hanning,
			// Token: 0x04001C83 RID: 7299
			Hamming
		}

		// Token: 0x020003F8 RID: 1016
		public enum FFTOutput
		{
			// Token: 0x04001C85 RID: 7301
			Real,
			// Token: 0x04001C86 RID: 7302
			SquareMagnitudes,
			// Token: 0x04001C87 RID: 7303
			Magnitudes,
			// Token: 0x04001C88 RID: 7304
			Decibels
		}

		// Token: 0x020003F9 RID: 1017
		public enum FFTSize
		{
			// Token: 0x04001C8A RID: 7306
			AudioBufferSize,
			// Token: 0x04001C8B RID: 7307
			Custom
		}
	}
}
