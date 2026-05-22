using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000434 RID: 1076
	public class SourceToStreamModule : MonoBehaviour, IGATAudioThreadStreamOwner
	{
		// Token: 0x06002B88 RID: 11144 RVA: 0x0010367E File Offset: 0x0010187E
		protected virtual void Awake()
		{
			this._audioThreadStreamProxy = new GATAudioThreadStreamProxy(GATInfo.AudioBufferSizePerChannel, GATInfo.NbOfChannels, GATAudioBuffer.AudioBufferPointer, 0, "MicrophoneStream");
			this._source = base.GetComponent<AudioSource>();
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x001036AC File Offset: 0x001018AC
		IGATAudioThreadStream IGATAudioThreadStreamOwner.GetAudioThreadStream(int index)
		{
			return this._audioThreadStreamProxy;
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x0000F230 File Offset: 0x0000D430
		int IGATAudioThreadStreamOwner.NbOfStreams
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x001036B4 File Offset: 0x001018B4
		protected virtual void OnAudioFilterRead(float[] data, int numChannels)
		{
			int num = data.Length;
			this._audioThreadStreamProxy.BroadcastStream(data, 0, false);
			if (!this.playThrough)
			{
				Array.Clear(data, 0, num);
			}
		}

		// Token: 0x04001D65 RID: 7525
		public bool playThrough;

		// Token: 0x04001D66 RID: 7526
		protected AudioSource _source;

		// Token: 0x04001D67 RID: 7527
		protected GATAudioThreadStreamProxy _audioThreadStreamProxy;
	}
}
