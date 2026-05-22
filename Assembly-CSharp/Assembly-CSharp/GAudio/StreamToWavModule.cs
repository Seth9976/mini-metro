using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000438 RID: 1080
	public class StreamToWavModule : AGATStreamObserver, IGATAudioThreadStreamClient
	{
		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x00103A89 File Offset: 0x00101C89
		public bool IsWriting
		{
			get
			{
				return this._writing;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x00103A91 File Offset: 0x00101C91
		public string AbsolutePath
		{
			get
			{
				return this._absPath;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002BA9 RID: 11177 RVA: 0x00103A99 File Offset: 0x00101C99
		public string FileURL
		{
			get
			{
				if (this._absPath == null)
				{
					return null;
				}
				return GATPathsHelper.URLFromFilePath(this._absPath);
			}
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x00103AB0 File Offset: 0x00101CB0
		protected override void Start()
		{
			base.Start();
			if (this.path != "")
			{
				this.SetPath(this.path, this.pathType);
			}
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x00103AE0 File Offset: 0x00101CE0
		void IGATAudioThreadStreamClient.HandleAudioThreadStream(float[] data, int offset, bool emptyData, IGATAudioThreadStream stream)
		{
			int num = stream.BufferSizePerChannel;
			if (!this._writing)
			{
				double dspTime = AudioSettings.dspTime;
				double num2 = dspTime + GATInfo.AudioBufferDuration;
				if (this._targetDspTime < dspTime)
				{
					this._targetDspTime = dspTime;
				}
				if (num2 <= this._targetDspTime)
				{
					return;
				}
				if (!this._waiting)
				{
					return;
				}
				this._waiting = false;
				this._writing = true;
				int num3 = (int)((this._targetDspTime - dspTime) * (double)GATInfo.OutputSampleRate);
				offset += num3 * stream.NbOfChannels;
				num -= num3;
			}
			if (this._recFixedFrames > 0 && this._writtenFrames + num > this._recFixedFrames)
			{
				num = this._recFixedFrames - this._writtenFrames;
				this._writer.WriteStreamAsync(data, offset, num);
				this.EndWriting();
				return;
			}
			this._writer.WriteStreamAsync(data, offset, num);
			this._writtenFrames += num;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x00103BB6 File Offset: 0x00101DB6
		private void OnDisable()
		{
			if (this._writing)
			{
				this._writer.StopAndFinalize();
				this._writing = false;
			}
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x00103BD2 File Offset: 0x00101DD2
		private void OnDestroy()
		{
			if (this._writer != null)
			{
				this._writer.Dispose();
			}
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x00103BE7 File Offset: 0x00101DE7
		public string SetPath(string newPath, PathRelativeType newPathType)
		{
			this.path = newPath;
			this.pathType = newPathType;
			this._absPath = GATPathsHelper.GetAbsolutePath(newPath, newPathType, true);
			return this._absPath;
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x00103C0C File Offset: 0x00101E0C
		public void StartWriting(double targetDspTime = 0.0, int recNumFrames = -1)
		{
			if (this._writing)
			{
				return;
			}
			this._recFixedFrames = recNumFrames;
			this._writtenFrames = 0;
			this._waiting = true;
			this._targetDspTime = targetDspTime;
			this._writer = new GATAsyncWavWriter(this._absPath, this._stream.NbOfChannels, true);
			this._writer.PrepareToWrite();
			this._stream.AddAudioThreadStreamClient(this);
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x00103C72 File Offset: 0x00101E72
		public void EndWriting()
		{
			if (!this._writing)
			{
				return;
			}
			this._writing = false;
			this._stream.RemoveAudioThreadStreamClient(this);
			this._writer.StopAndFinalize();
		}

		// Token: 0x04001D75 RID: 7541
		public string path;

		// Token: 0x04001D76 RID: 7542
		public PathRelativeType pathType;

		// Token: 0x04001D77 RID: 7543
		private GATAsyncWavWriter _writer;

		// Token: 0x04001D78 RID: 7544
		private bool _writing;

		// Token: 0x04001D79 RID: 7545
		private bool _waiting;

		// Token: 0x04001D7A RID: 7546
		private string _absPath;

		// Token: 0x04001D7B RID: 7547
		private double _targetDspTime;

		// Token: 0x04001D7C RID: 7548
		private int _writtenFrames;

		// Token: 0x04001D7D RID: 7549
		private int _recFixedFrames;
	}
}
