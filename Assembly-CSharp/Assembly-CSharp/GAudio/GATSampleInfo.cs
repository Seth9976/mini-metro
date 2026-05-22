using System;
using System.IO;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200047D RID: 1149
	[Serializable]
	public class GATSampleInfo
	{
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x00109F09 File Offset: 0x00108109
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x00109F11 File Offset: 0x00108111
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (this._name == value)
				{
					return;
				}
				this._name = value;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x00109F29 File Offset: 0x00108129
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x00109F31 File Offset: 0x00108131
		public int MidiCode
		{
			get
			{
				return this._midiCode;
			}
			set
			{
				if (this._midiCode == value)
				{
					return;
				}
				this._midiCode = value;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x00109F44 File Offset: 0x00108144
		public string PathInResources
		{
			get
			{
				return this._pathInResources;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x00109F4C File Offset: 0x0010814C
		public int NumChannels
		{
			get
			{
				return this._numChannels;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x00109F54 File Offset: 0x00108154
		public int SamplesPerChannel
		{
			get
			{
				return this._samplesPerChannel;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002DF2 RID: 11762 RVA: 0x00109F5C File Offset: 0x0010815C
		public string GUID
		{
			get
			{
				return this._guid;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x00109F64 File Offset: 0x00108164
		public bool IsStreamingAsset
		{
			get
			{
				return this._isStreamingAsset;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x00109F6C File Offset: 0x0010816C
		public int UncompressedBytesInMemory
		{
			get
			{
				return this._numChannels * this._samplesPerChannel * 4;
			}
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x00109F7D File Offset: 0x0010817D
		public string GetStreamingAssetFullPath()
		{
			if (!this._isStreamingAsset)
			{
				return null;
			}
			return Path.Combine(Application.streamingAssetsPath, this._pathInResources);
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x00109F9C File Offset: 0x0010819C
		public GATSampleInfo(string path, string guid, int numChannels, int samplesPerChannel, bool isStreamingAsset = false)
		{
			this._isStreamingAsset = isStreamingAsset;
			this._pathInResources = path;
			this._guid = guid;
			this._numChannels = numChannels;
			this._samplesPerChannel = samplesPerChannel;
			if (!isStreamingAsset)
			{
				this._name = Path.GetFileName(this._pathInResources);
				return;
			}
			this._name = Path.GetFileNameWithoutExtension(this._pathInResources);
		}

		// Token: 0x04001E97 RID: 7831
		[SerializeField]
		private string _name;

		// Token: 0x04001E98 RID: 7832
		[SerializeField]
		private int _midiCode;

		// Token: 0x04001E99 RID: 7833
		[SerializeField]
		private string _pathInResources;

		// Token: 0x04001E9A RID: 7834
		[SerializeField]
		private int _numChannels;

		// Token: 0x04001E9B RID: 7835
		[SerializeField]
		private int _samplesPerChannel;

		// Token: 0x04001E9C RID: 7836
		[SerializeField]
		private string _guid;

		// Token: 0x04001E9D RID: 7837
		[SerializeField]
		private bool _isStreamingAsset;
	}
}
