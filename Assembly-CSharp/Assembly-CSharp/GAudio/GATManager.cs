using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GAudio
{
	// Token: 0x02000483 RID: 1155
	[ExecuteInEditMode]
	public class GATManager : MonoBehaviour, IGATDataAllocatorOwner
	{
		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x0010A580 File Offset: 0x00108780
		public GATDataAllocator.InitializationSettings AllocatorInitSettings
		{
			get
			{
				return this._AllocatorInitSettings;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x0010A588 File Offset: 0x00108788
		// (set) Token: 0x06002E21 RID: 11809 RVA: 0x0010A590 File Offset: 0x00108790
		public double PulseLatency
		{
			get
			{
				return this._PulseLatency;
			}
			set
			{
				if (this._PulseLatency == value)
				{
					return;
				}
				this._PulseLatency = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x0010A5A3 File Offset: 0x001087A3
		// (set) Token: 0x06002E23 RID: 11811 RVA: 0x0010A5AB File Offset: 0x001087AB
		public int MaxIOChannels
		{
			get
			{
				return this._MaxIOChannels;
			}
			set
			{
				if (this._MaxIOChannels == value)
				{
					return;
				}
				this._MaxIOChannels = value;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x0010A5BE File Offset: 0x001087BE
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x0010A5C6 File Offset: 0x001087C6
		public GATManager.SampleRatesSupport SupportedSampleRates
		{
			get
			{
				return this._supportedSampleRates;
			}
			set
			{
				this._supportedSampleRates = value;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x0010A5CF File Offset: 0x001087CF
		// (set) Token: 0x06002E27 RID: 11815 RVA: 0x0010A5D7 File Offset: 0x001087D7
		public GATManager.SpeakerModeBehaviour SpeakerModeInit
		{
			get
			{
				return this._speakerModeInit;
			}
			set
			{
				this._speakerModeInit = value;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x0010A5E0 File Offset: 0x001087E0
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x0010A5E7 File Offset: 0x001087E7
		public static GATPlayer DefaultPlayer { get; private set; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x0010A5EF File Offset: 0x001087EF
		public static GATDataAllocator DefaultDataAllocator
		{
			get
			{
				return GATManager.__allocator;
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x0010A5F6 File Offset: 0x001087F6
		public static GATManager UniqueInstance
		{
			get
			{
				return GATManager.__uniqueInstance;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x0010A5EF File Offset: 0x001087EF
		GATDataAllocator IGATDataAllocatorOwner.DataAllocator
		{
			get
			{
				return GATManager.__allocator;
			}
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x0010A5FD File Offset: 0x001087FD
		private void Awake()
		{
			if (GATManager.__uniqueInstance != null)
			{
				Debug.LogError("Only one GATManager may exist per scene! Manager found on go: " + GATManager.__uniqueInstance.gameObject.name);
				global::UnityEngine.Object.DestroyImmediate(this);
				return;
			}
			this.InitManager();
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x0010A638 File Offset: 0x00108838
		private void OnEnable()
		{
			AudioSource component = this._defaultPlayer.GetComponent<AudioSource>();
			if (GATManager.__uniqueInstance == null)
			{
				this.InitManager();
			}
			if (!component.isPlaying)
			{
				component.Play();
			}
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x00004B87 File Offset: 0x00002D87
		private void OnDisable()
		{
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x0010A672 File Offset: 0x00108872
		private void Start()
		{
			this._dspTimeInUpdate = AudioSettings.dspTime;
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x0010A680 File Offset: 0x00108880
		private void InitManager()
		{
			GATManager.__uniqueInstance = this;
			if (GATInfo.UniqueInstance == null)
			{
				GATInfo.Init();
			}
			GATInfo.UniqueInstance.SetSyncDspTime(AudioSettings.dspTime);
			GATInfo.UniqueInstance.SetPulseLatency(this._PulseLatency);
			GATInfo.UniqueInstance.SetMaxIOChannels(this._MaxIOChannels);
			if (GATManager.__allocator == null)
			{
				GATManager.__allocator = new GATDataAllocator(this._AllocatorInitSettings);
			}
			GATPlayer.InitStatics();
			if (this._defaultPlayer == null)
			{
				GameObject gameObject = new GameObject("DefaultPlayer");
				gameObject.transform.parent = base.transform;
				gameObject.AddComponent<AudioSource>();
				this._defaultPlayer = gameObject.AddComponent<GATPlayer>();
				this._defaultPlayer.AddTrack<GATTrack>();
			}
			GATManager.DefaultPlayer = this._defaultPlayer;
			SceneManager.sceneLoaded += this.OnSceneLoaded;
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x0010A750 File Offset: 0x00108950
		private void OnDestroy()
		{
			if (GATManager.__uniqueInstance != this)
			{
				return;
			}
			GATPlayer.CleanUpStatics();
			if (GATManager.__allocator != null)
			{
				GATManager.__allocator.Dispose();
				GATManager.__allocator = null;
			}
			GATManager.DefaultPlayer = null;
			GATManager.__uniqueInstance = null;
			GATManager.onMainThreadResumed = null;
			SceneManager.sceneLoaded -= this.OnSceneLoaded;
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x0010A7AA File Offset: 0x001089AA
		private void OnSceneLoaded(global::UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
		{
			GATInfo.UniqueInstance.SetSyncDspTime(AudioSettings.dspTime);
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x0010A7BB File Offset: 0x001089BB
		public static GATData GetDataContainer(int length)
		{
			return GATManager.__allocator.GetDataContainer(length);
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x0010A7C8 File Offset: 0x001089C8
		public static GATData GetFixedDataContainer(int length, string description)
		{
			return GATManager.__allocator.GetFixedDataContainer(length, description);
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x0010A7D8 File Offset: 0x001089D8
		private void Update()
		{
			if (GATManager.onMainThreadResumed == null)
			{
				return;
			}
			double dspTimeInUpdate = this._dspTimeInUpdate;
			this._dspTimeInUpdate = AudioSettings.dspTime;
			double num = this._dspTimeInUpdate - dspTimeInUpdate;
			if (Application.isPlaying)
			{
				if (Time.frameCount > 100 && num > 0.1 && GATManager.onMainThreadResumed != null)
				{
					GATManager.onMainThreadResumed(num);
					return;
				}
			}
			else if (num > 0.1 && GATManager.onMainThreadResumed != null)
			{
				GATManager.onMainThreadResumed(num);
			}
		}

		// Token: 0x04001EAC RID: 7852
		[SerializeField]
		private GATDataAllocator.InitializationSettings _AllocatorInitSettings = new GATDataAllocator.InitializationSettings();

		// Token: 0x04001EAD RID: 7853
		[SerializeField]
		private double _PulseLatency = 0.1;

		// Token: 0x04001EAE RID: 7854
		[SerializeField]
		private int _MaxIOChannels = 2;

		// Token: 0x04001EAF RID: 7855
		[SerializeField]
		private GATManager.SampleRatesSupport _supportedSampleRates;

		// Token: 0x04001EB0 RID: 7856
		[SerializeField]
		private GATManager.SpeakerModeBehaviour _speakerModeInit;

		// Token: 0x04001EB1 RID: 7857
		[SerializeField]
		private GATPlayer _defaultPlayer;

		// Token: 0x04001EB3 RID: 7859
		private static GATDataAllocator __allocator;

		// Token: 0x04001EB4 RID: 7860
		private static GATManager __uniqueInstance;

		// Token: 0x04001EB5 RID: 7861
		private double _dspTimeInUpdate;

		// Token: 0x04001EB6 RID: 7862
		public static GATManager.OnMainThreadResumed onMainThreadResumed;

		// Token: 0x02000484 RID: 1156
		public enum SampleRatesSupport
		{
			// Token: 0x04001EB8 RID: 7864
			All,
			// Token: 0x04001EB9 RID: 7865
			Only44100
		}

		// Token: 0x02000485 RID: 1157
		public enum SpeakerModeBehaviour
		{
			// Token: 0x04001EBB RID: 7867
			Stereo,
			// Token: 0x04001EBC RID: 7868
			PlatformMax
		}

		// Token: 0x02000486 RID: 1158
		// (Invoke) Token: 0x06002E39 RID: 11833
		public delegate void OnMainThreadResumed(double dspTimeDelta);
	}
}
