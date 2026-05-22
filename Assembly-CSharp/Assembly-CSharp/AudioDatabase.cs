using System;
using System.Collections.Generic;
using System.IO;
using GAudio;
using Metro;
using UnityEngine;

// Token: 0x020000BD RID: 189
public class AudioDatabase
{
	// Token: 0x060005EB RID: 1515 RVA: 0x00029438 File Offset: 0x00027638
	public AudioDatabase()
	{
		new GameObject("GATManager").AddComponent<GATManager>();
		this.CreateBanks();
		this.CreatePulseModules();
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x0002949E File Offset: 0x0002769E
	public bool LoadBanks()
	{
		this.masterBank = this.LoadSampleBank();
		return !(this.masterBank == null);
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x000294C0 File Offset: 0x000276C0
	public bool LoadLoadouts()
	{
		List<string> list = new List<string>();
		list.Add("Audio/Loadouts/ui");
		list.Add("Audio/Loadouts/common");
		list.Add("Audio/Loadouts/city");
		list.Add("Audio/Loadouts/Cities/london");
		if (!Main.IsDemo)
		{
			list.Add("Audio/Loadouts/Cities/london1960");
			list.Add("Audio/Loadouts/Cities/paris");
			list.Add("Audio/Loadouts/Cities/paris1937");
			list.Add("Audio/Loadouts/Cities/nyc");
			list.Add("Audio/Loadouts/Cities/nyc1972");
			list.Add("Audio/Loadouts/Cities/berlin");
			list.Add("Audio/Loadouts/Cities/hongkong");
			list.Add("Audio/Loadouts/Cities/osaka");
			list.Add("Audio/Loadouts/Cities/saintpetersburg");
			list.Add("Audio/Loadouts/Cities/montreal");
			list.Add("Audio/Loadouts/Cities/melbourne");
			list.Add("Audio/Loadouts/Cities/saopaulo");
			list.Add("Audio/Loadouts/Cities/shanghai");
			list.Add("Audio/Loadouts/Cities/seoul");
			list.Add("Audio/Loadouts/Cities/stockholm");
			list.Add("Audio/Loadouts/Cities/cairo");
			list.Add("Audio/Loadouts/Cities/auckland");
			list.Add("Audio/Loadouts/Cities/sanfrancisco");
			list.Add("Audio/Loadouts/Cities/canberra");
			list.Add("Audio/Loadouts/Cities/washingtondc");
			list.Add("Audio/Loadouts/Cities/mumbai");
			list.Add("Audio/Loadouts/Cities/istanbul");
			list.Add("Audio/Loadouts/Cities/singapore");
			list.Add("Audio/Loadouts/Cities/barcelona");
			list.Add("Audio/Loadouts/Cities/santiago");
			list.Add("Audio/Loadouts/Cities/lagos");
			list.Add("Audio/Loadouts/Cities/chicago");
			list.Add("Audio/Loadouts/Cities/chongqing");
			list.Add("Audio/Loadouts/Cities/budapest");
			list.Add("Audio/Loadouts/Cities/nanjing");
			list.Add("Audio/Loadouts/Cities/addisababa");
			list.Add("Audio/Loadouts/Cities/tashkent");
			list.Add("Audio/Loadouts/Cities/boston");
			list.Add("Audio/Loadouts/Cities/lisbon");
			list.Add("Audio/Loadouts/Cities/tokyo");
			list.Add("Audio/Loadouts/Cities/warsaw");
			list.Add("Audio/Loadouts/Cities/menu");
			list.Add("Audio/Loadouts/Cities/tutorial");
			list.Add("Audio/Loadouts/Cities/faq");
		}
		foreach (string text in list)
		{
			object obj = null;
			if (obj == null)
			{
				obj = JSON.Load(text);
			}
			if (obj == null)
			{
				global::Metro.Debug.Log("AudioDatabase: Failed to load {0} as JSON.", new object[] { text });
			}
			else
			{
				AudioLoadout audioLoadout = AudioLoadout.FromJSON(obj as JSON.Dictionary);
				if (audioLoadout == null)
				{
					global::Metro.Debug.Log("AudioDatabase: Failed to parse {0}.", new object[] { text });
				}
				else
				{
					this.loadouts[audioLoadout.Id] = audioLoadout;
				}
			}
		}
		return true;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00029754 File Offset: 0x00027954
	public bool LoadUgc(List<string> ugcPaths)
	{
		for (int i = 0; i < ugcPaths.Count; i++)
		{
			string text = ugcPaths[i];
			string text2 = string.Format("{0}/{1}", text, "audio.json");
			string fileName = Path.GetFileName(text);
			if (File.Exists(text2))
			{
				AudioLoadout audioLoadout = AudioLoadout.FromUGC(JSON.LoadFromString(File.ReadAllText(text2)) as JSON.Dictionary, fileName);
				if (audioLoadout == null)
				{
					global::Metro.Debug.Log("AudioDatabase: Failed to parse UGC audio loadout in {0}.", new object[] { fileName });
				}
				else
				{
					this.loadouts[audioLoadout.Id] = audioLoadout;
				}
			}
		}
		return true;
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x000297E4 File Offset: 0x000279E4
	public AudioDataBank CreateDataBank(string id, int frequency, bool isCompressed)
	{
		AudioDataBank audioDataBank = new AudioDataBank(id, frequency, isCompressed);
		this.audioDataBanks.Add(audioDataBank);
		return audioDataBank;
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00029808 File Offset: 0x00027A08
	public AudioSampleData GetSampleData(string name)
	{
		for (int i = 0; i < this.activeAudioDataBanks.Count; i++)
		{
			AudioSampleData sampleData = this.activeAudioDataBanks[i].GetSampleData(name);
			if (sampleData != null)
			{
				return sampleData;
			}
		}
		global::Metro.Debug.Log("AudioDatabase: Failed to find data for sample '{0}'.", new object[] { name });
		return null;
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x00029858 File Offset: 0x00027A58
	public AudioLoadout GetLoadout(string id)
	{
		if (!this.loadouts.ContainsKey(id))
		{
			return null;
		}
		return this.loadouts[id];
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00029876 File Offset: 0x00027A76
	public GATActiveSampleBank DefaultSampleBank
	{
		get
		{
			return this.masterBank;
		}
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x0002987E File Offset: 0x00027A7E
	public GATActiveSampleBank GetSampleBank(string bankId)
	{
		return null;
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00029881 File Offset: 0x00027A81
	public MasterPulseModule MasterPulse
	{
		get
		{
			return this.masterPulse;
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00029889 File Offset: 0x00027A89
	public MasterPulseModule StaticPulse
	{
		get
		{
			return this.staticPulse;
		}
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00029894 File Offset: 0x00027A94
	public SubPulseModule GetStaticPulse(int stepCount)
	{
		if (this.staticSubPulses.ContainsKey(stepCount))
		{
			return this.staticSubPulses[stepCount];
		}
		if (stepCount <= 0)
		{
			return null;
		}
		SubPulseModule subPulseModule = this.CreateStaticSubPulseModule(string.Format("STATIC SUBPULSE: {0:0.00} MIN", 60f / (float)stepCount), stepCount);
		this.staticSubPulses[stepCount] = subPulseModule;
		return subPulseModule;
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x000298F0 File Offset: 0x00027AF0
	public SubPulseModule GetPulse(int stepCount)
	{
		if (this.subPulses.ContainsKey(stepCount))
		{
			return this.subPulses[stepCount];
		}
		if (stepCount <= 0)
		{
			return null;
		}
		SubPulseModule subPulseModule = this.CreateSubPulseModule(string.Format("SUBPULSE: {0:0.00} MIN", 60f / (float)stepCount), stepCount);
		this.subPulses[stepCount] = subPulseModule;
		return subPulseModule;
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x0002994C File Offset: 0x00027B4C
	private GATActiveSampleBank LoadSampleBank()
	{
		int sampleBankRate = this.SampleBankRate;
		if (sampleBankRate != AudioSettings.outputSampleRate)
		{
			global::Metro.Debug.Log("AudioDatabase: Resampling {0} Hz audio to {1} Hz.", new object[]
			{
				sampleBankRate,
				AudioSettings.outputSampleRate
			});
		}
		if (!this.LoadAudioBank("core", sampleBankRate))
		{
			return null;
		}
		return new GameObject("sampleBank").AddComponent<GATActiveSampleBank>();
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x000299B0 File Offset: 0x00027BB0
	private void CreatePulseModules()
	{
		GameObject gameObject = new GameObject("PULSE: MASTER");
		this.masterPulse = gameObject.AddComponent<MasterPulseModule>();
		bool[] array = new bool[12];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = true;
		}
		this.masterPulse.Steps = array;
		this.masterPulse.Period = 0.8333333333333334;
		this.subPulses[1] = this.CreateSubPulseModule("SUBPULSE: 60 MIN", 1);
		this.subPulses[2] = this.CreateSubPulseModule("SUBPULSE: 30 MIN", 2);
		this.subPulses[3] = this.CreateSubPulseModule("SUBPULSE: 20 MIN", 3);
		this.subPulses[4] = this.CreateSubPulseModule("SUBPULSE: 15 MIN", 4);
		this.subPulses[5] = this.CreateSubPulseModule("SUBPULSE: 12 MIN", 5);
		this.subPulses[6] = this.CreateSubPulseModule("SUBPULSE: 10 MIN", 6);
		this.subPulses[8] = this.CreateSubPulseModule("SUBPULSE: 7.5 MIN", 8);
		this.subPulses[9] = this.CreateSubPulseModule("SUBPULSE: 6.66 MIN", 9);
		this.subPulses[12] = this.CreateSubPulseModule("SUBPULSE: 5 MIN", 12);
		this.subPulses[0] = this.CreateSubPulseModule("SUBPULSE: FAST", 16);
		this.masterPulse.StartPulsing(0, 0.0);
		gameObject = new GameObject("PULSE: STATIC");
		this.staticPulse = gameObject.AddComponent<MasterPulseModule>();
		this.staticPulse.Steps = new bool[] { true };
		this.staticPulse.Period = 0.8333333333333334;
		this.staticPulse.StartPulsing(0, 0.0);
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x00029B70 File Offset: 0x00027D70
	private SubPulseModule CreateStaticSubPulseModule(string name, int stepCount)
	{
		SubPulseModule subPulseModule = new GameObject(name).AddComponent<SubPulseModule>();
		bool[] array = new bool[stepCount];
		for (int i = 0; i < stepCount; i++)
		{
			array[i] = true;
		}
		subPulseModule.Steps = array;
		subPulseModule.SubPulseMode = SubPulseModule.PeriodMode.SubdivideParent;
		subPulseModule.ParentPulse = this.staticPulse;
		return subPulseModule;
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x00029BBC File Offset: 0x00027DBC
	private SubPulseModule CreateSubPulseModule(string name, int stepCount)
	{
		SubPulseModule subPulseModule = new GameObject(name).AddComponent<SubPulseModule>();
		bool[] array = new bool[stepCount];
		for (int i = 0; i < stepCount; i++)
		{
			array[i] = true;
		}
		subPulseModule.Steps = array;
		subPulseModule.SubPulseMode = SubPulseModule.PeriodMode.SubdivideParent;
		subPulseModule.ParentPulse = this.masterPulse;
		return subPulseModule;
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00029C08 File Offset: 0x00027E08
	private bool LoadAudioBank(string id, int sampleRate)
	{
		bool flag = Application.platform != RuntimePlatform.Android;
		foreach (AudioDataBank audioDataBank in this.audioDataBanks)
		{
			if (audioDataBank.Id == id && audioDataBank.Frequency == sampleRate && audioDataBank.IsCompressed == flag)
			{
				if (!audioDataBank.Load())
				{
					global::Metro.Debug.Log("AudioDatabase: Failed to load audio bank '{0}' for {1} kHz.", new object[] { id, sampleRate });
					return false;
				}
				this.activeAudioDataBanks.Add(audioDataBank);
				return true;
			}
		}
		global::Metro.Debug.Log("AudioDatabase: Failed to find {0} audio bank '{1}' for {2} kHz.", new object[]
		{
			flag ? "compressed" : "uncompressed",
			id,
			sampleRate
		});
		return false;
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x060005FD RID: 1533 RVA: 0x00029CEC File Offset: 0x00027EEC
	private int SampleBankRate
	{
		get
		{
			int[] array;
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				array = new int[] { 48000 };
			}
			else if (Application.platform == RuntimePlatform.Android)
			{
				array = new int[] { 48000 };
			}
			else
			{
				array = new int[] { 24000, 44100, 48000 };
			}
			int outputSampleRate = AudioSettings.outputSampleRate;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] >= outputSampleRate)
				{
					return array[i];
				}
			}
			return array[array.Length - 1];
		}
	}

	// Token: 0x04000340 RID: 832
	private GATActiveSampleBank masterBank;

	// Token: 0x04000341 RID: 833
	private MasterPulseModule masterPulse;

	// Token: 0x04000342 RID: 834
	private MasterPulseModule staticPulse;

	// Token: 0x04000343 RID: 835
	private Dictionary<int, SubPulseModule> subPulses = new Dictionary<int, SubPulseModule>();

	// Token: 0x04000344 RID: 836
	private Dictionary<int, SubPulseModule> staticSubPulses = new Dictionary<int, SubPulseModule>();

	// Token: 0x04000345 RID: 837
	private Dictionary<string, AudioLoadout> loadouts = new Dictionary<string, AudioLoadout>();

	// Token: 0x04000346 RID: 838
	private List<AudioDataBank> audioDataBanks = new List<AudioDataBank>();

	// Token: 0x04000347 RID: 839
	private List<AudioDataBank> activeAudioDataBanks = new List<AudioDataBank>();
}
