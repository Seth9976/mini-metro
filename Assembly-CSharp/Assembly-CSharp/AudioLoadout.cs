using System;
using System.Collections.Generic;
using GAudio;
using Metro;
using UnityEngine;

// Token: 0x020000CE RID: 206
public class AudioLoadout
{
	// Token: 0x1700017F RID: 383
	// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0002C833 File Offset: 0x0002AA33
	// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0002C83B File Offset: 0x0002AA3B
	public GameObject GameObject { get; private set; }

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0002C844 File Offset: 0x0002AA44
	// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0002C84C File Offset: 0x0002AA4C
	public string Id { get; private set; }

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0002C855 File Offset: 0x0002AA55
	// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0002C85D File Offset: 0x0002AA5D
	public float PeepPulsePeriod { get; private set; }

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x060006DA RID: 1754 RVA: 0x0002C866 File Offset: 0x0002AA66
	// (set) Token: 0x060006DB RID: 1755 RVA: 0x0002C86E File Offset: 0x0002AA6E
	public int PeepPulseStepCount { get; private set; }

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x060006DC RID: 1756 RVA: 0x0002C877 File Offset: 0x0002AA77
	// (set) Token: 0x060006DD RID: 1757 RVA: 0x0002C87F File Offset: 0x0002AA7F
	public int PeepPulseRhythm { get; private set; }

	// Token: 0x060006DE RID: 1758 RVA: 0x0002C888 File Offset: 0x0002AA88
	private AudioLoadout()
	{
		this.PeepPulsePeriod = 0.5f;
		this.PeepPulseRhythm = 1;
		this.PeepPulseStepCount = 2;
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0002C8D8 File Offset: 0x0002AAD8
	public void Activate(AudioEnvironment environment = null)
	{
		global::Metro.Debug.Log("AudioLoadout: Activating loadout {0}.", new object[] { this.Id });
		if (!this.isActive)
		{
			if (this.modules == null)
			{
				this.CreateHarmonies();
				this.CreateModules();
			}
			this.isActive = true;
		}
		if (this.AreHarmoniesRandomized)
		{
			this.RandomizeHarmonies();
		}
		for (int i = 0; i < this.modules.Count; i++)
		{
			this.modules[i].Activate(environment);
		}
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0002C958 File Offset: 0x0002AB58
	public void Deactivate()
	{
		if (!this.isActive)
		{
			return;
		}
		global::Metro.Debug.Log("AudioLoadout: Deactivating loadout {0}.", new object[] { this.Id });
		this.isActive = false;
		for (int i = 0; i < this.modules.Count; i++)
		{
			this.modules[i].Deactivate();
		}
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0002C9B8 File Offset: 0x0002ABB8
	public void Pause()
	{
		if (!this.isActive)
		{
			return;
		}
		for (int i = 0; i < this.modules.Count; i++)
		{
			this.modules[i].Pause();
		}
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0002C9F5 File Offset: 0x0002ABF5
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0002CA00 File Offset: 0x0002AC00
	public void Reset()
	{
		for (int i = 0; i < this.modules.Count; i++)
		{
			this.modules[i].Reset();
		}
		for (int j = 0; j < this.noteTimings.Count; j++)
		{
			this.noteTimings[j].Reset();
		}
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0002CA5C File Offset: 0x0002AC5C
	public void Update()
	{
		for (int i = 0; i < this.modules.Count; i++)
		{
			this.modules[i].UpdateModule();
		}
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0002CA90 File Offset: 0x0002AC90
	public float GetNoteTiming(int pulseIndex, AudioEventType eventType, StationType stationType, bool isTransfer)
	{
		for (int i = 0; i < this.noteTimings.Count; i++)
		{
			AudioLoadout.NoteTiming noteTiming = this.noteTimings[i];
			if (noteTiming.IsApplicableTo(eventType, stationType, isTransfer))
			{
				return noteTiming.GetTiming(pulseIndex);
			}
		}
		return 0f;
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0002CAD9 File Offset: 0x0002ACD9
	public AudioLoadout BaseLoadout
	{
		get
		{
			return this.baseLoadout;
		}
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0002CAE4 File Offset: 0x0002ACE4
	public AudioHarmonyDefinition GetHarmonyDefinition(int weekIndex)
	{
		for (int i = 0; i < this.harmonyDefinitions.Count; i++)
		{
			if (this.harmonyDefinitions[i].WeekIndex == weekIndex)
			{
				return this.harmonyDefinitions[i];
			}
		}
		if (this.baseLoadout == null)
		{
			return null;
		}
		return this.baseLoadout.GetHarmonyDefinition(weekIndex);
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0002CB40 File Offset: 0x0002AD40
	public AudioModuleDefinition GetModuleDefinition(string moduleId)
	{
		for (int i = 0; i < this.moduleDefinitions.Count; i++)
		{
			if (this.moduleDefinitions[i].Id == moduleId)
			{
				return this.moduleDefinitions[i];
			}
		}
		if (this.baseLoadout == null)
		{
			return null;
		}
		return this.baseLoadout.GetModuleDefinition(moduleId);
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0002CB9F File Offset: 0x0002AD9F
	public global::Attribute GetConstant(string name)
	{
		if (this.constants != null && this.constants.ContainsKey(name))
		{
			return this.constants[name];
		}
		if (this.baseLoadout != null)
		{
			return this.baseLoadout.GetConstant(name);
		}
		return null;
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0002CBDC File Offset: 0x0002ADDC
	public AudioHarmony GetHarmony(int weekIndex)
	{
		if (this.harmonies.Count == 0)
		{
			return null;
		}
		int num;
		if (this.HarmonyOrder != null)
		{
			num = this.harmonyOrder[weekIndex % this.harmonyOrder.Length];
		}
		else
		{
			num = weekIndex % this.harmonies.Count;
		}
		return this.harmonies[num];
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0002CC30 File Offset: 0x0002AE30
	public int GetSequenceAssignment(int lineIndex)
	{
		int[] array = this.HarmonySequenceAssignments;
		if (array == null || array.Length == 0)
		{
			return 0;
		}
		return array[Mathf.Min(lineIndex, array.Length - 1)];
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0002CC5C File Offset: 0x0002AE5C
	public int GetStaticSequenceOffset(int lineIndex)
	{
		int[] array = this.HarmonySequenceAssignments;
		if (array == null || array.Length == 0)
		{
			return 0;
		}
		int num = 0;
		int sequenceAssignment = this.GetSequenceAssignment(lineIndex);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == sequenceAssignment)
			{
				if (i == lineIndex)
				{
					break;
				}
				num++;
			}
		}
		return num;
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x0002CCA0 File Offset: 0x0002AEA0
	public static AudioLoadout FromJSON(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		string @string = jsonDictionary.GetString("id");
		if (@string == null)
		{
			return null;
		}
		AudioLoadout audioLoadout = new AudioLoadout();
		audioLoadout.Id = @string;
		audioLoadout.GameObject = new GameObject();
		string string2 = jsonDictionary.GetString("base");
		if (string2 != null)
		{
			audioLoadout.baseLoadout = AudioSystem.Instance.Database.GetLoadout(string2);
			if (audioLoadout.baseLoadout == null)
			{
				global::Metro.Debug.Assert(false);
			}
		}
		JSON.Dictionary dictionary = jsonDictionary.GetDictionary("constants");
		if (dictionary != null)
		{
			audioLoadout.constants = new Dictionary<string, global::Attribute>();
			foreach (string text in dictionary.Keys)
			{
				global::Attribute attribute = global::Attribute.FromJSON(dictionary[text]);
				if (attribute != null)
				{
					audioLoadout.constants[text] = attribute;
				}
			}
		}
		JSON.Dictionary dictionary2 = jsonDictionary.GetDictionary("harmonies");
		if (dictionary2 != null)
		{
			object obj = dictionary2["randomize"];
			if (obj != null)
			{
				audioLoadout.areHarmoniesRandomized = global::Attribute.FromJSON(obj);
			}
			object obj2 = dictionary2["assignments"];
			if (obj2 != null)
			{
				audioLoadout.harmonySequenceAssignmentsAttribute = global::Attribute.FromJSON(obj2);
			}
			object obj3 = dictionary2["order"];
			if (obj3 != null)
			{
				audioLoadout.harmonyOrderAttribute = global::Attribute.FromJSON(obj3);
			}
			object obj4 = dictionary2["pedalingBass"];
			if (obj4 != null)
			{
				audioLoadout.pedalingBassAttribute = global::Attribute.FromJSON(obj4);
			}
			JSON.Array array = dictionary2.GetArray("weeks");
			if (array != null)
			{
				int num = 0;
				for (int i = 0; i < array.Count; i++)
				{
					JSON.Dictionary dictionary3 = array.GetDictionary(i);
					if (dictionary3 != null)
					{
						AudioHarmonyDefinition audioHarmonyDefinition = AudioHarmonyDefinition.FromJSON(audioLoadout, num, dictionary3);
						if (audioHarmonyDefinition != null)
						{
							num = audioHarmonyDefinition.WeekIndex + 1;
							audioLoadout.harmonyDefinitions.Add(audioHarmonyDefinition);
						}
					}
				}
			}
		}
		JSON.Array array2 = jsonDictionary.GetArray("modules");
		if (array2 != null)
		{
			for (int j = 0; j < array2.Count; j++)
			{
				JSON.Dictionary dictionary4 = array2.GetDictionary(j);
				if (dictionary4 != null)
				{
					if (dictionary4.ContainsKey("template") && dictionary4.ContainsKey("instances"))
					{
						JSON.Dictionary dictionary5 = dictionary4.GetDictionary("template");
						JSON.Array array3 = dictionary4.GetArray("instances");
						for (int k = 0; k < array3.Count; k++)
						{
							JSON.Dictionary dictionary6 = array3.GetDictionary(k);
							AudioModuleDefinition audioModuleDefinition = AudioModuleDefinition.FromJSON(audioLoadout, JSON.Dictionary.Merge(dictionary5, dictionary6));
							if (audioModuleDefinition != null)
							{
								audioLoadout.moduleDefinitions.Add(audioModuleDefinition);
							}
						}
					}
					else
					{
						AudioModuleDefinition audioModuleDefinition2 = AudioModuleDefinition.FromJSON(audioLoadout, dictionary4);
						if (audioModuleDefinition2 != null)
						{
							audioLoadout.moduleDefinitions.Add(audioModuleDefinition2);
						}
					}
				}
			}
		}
		if (jsonDictionary.GetBool("activate"))
		{
			audioLoadout.Activate(null);
		}
		return audioLoadout;
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x0002CF6C File Offset: 0x0002B16C
	public static AudioLoadout FromUGC(JSON.Dictionary jsonDictionary, string ugcId)
	{
		AudioLoadout audioLoadout2;
		try
		{
			AudioLoadout audioLoadout = AudioLoadout.FromJSON(jsonDictionary);
			if (audioLoadout == null)
			{
				audioLoadout2 = null;
			}
			else
			{
				audioLoadout.Id = string.Format("{0}-{1}", ugcId, audioLoadout.Id);
				audioLoadout2 = audioLoadout;
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("AudioLoadout.FromUGC: Encountered an unexpected error loading UGC loadout:");
			global::Metro.Debug.Log(ex.Message);
			global::Metro.Debug.Log(ex.StackTrace);
			audioLoadout2 = null;
		}
		return audioLoadout2;
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x060006EF RID: 1775 RVA: 0x0002CFD8 File Offset: 0x0002B1D8
	private bool AreHarmoniesRandomized
	{
		get
		{
			for (AudioLoadout audioLoadout = this; audioLoadout != null; audioLoadout = audioLoadout.baseLoadout)
			{
				if (audioLoadout.areHarmoniesRandomized != null)
				{
					return audioLoadout.areHarmoniesRandomized.GetBool(this);
				}
			}
			return false;
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0002D00C File Offset: 0x0002B20C
	private int[] HarmonySequenceAssignments
	{
		get
		{
			if (this.harmonySequenceAssignments == null)
			{
				for (AudioLoadout audioLoadout = this; audioLoadout != null; audioLoadout = audioLoadout.baseLoadout)
				{
					if (audioLoadout.harmonySequenceAssignmentsAttribute != null)
					{
						this.harmonySequenceAssignments = audioLoadout.harmonySequenceAssignmentsAttribute.GetIntArray(this);
						break;
					}
				}
			}
			return this.harmonySequenceAssignments;
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0002D051 File Offset: 0x0002B251
	public bool PedalingBass
	{
		get
		{
			return this.pedalingBassAttribute == null || this.pedalingBassAttribute.GetBool(this);
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0002D06C File Offset: 0x0002B26C
	private int[] HarmonyOrder
	{
		get
		{
			if (this.harmonyOrder == null)
			{
				for (AudioLoadout audioLoadout = this; audioLoadout != null; audioLoadout = audioLoadout.baseLoadout)
				{
					if (audioLoadout.harmonyOrderAttribute != null)
					{
						this.harmonyOrder = audioLoadout.harmonyOrderAttribute.GetIntArray(this);
						break;
					}
				}
			}
			return this.harmonyOrder;
		}
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0002D0B1 File Offset: 0x0002B2B1
	private void RandomizeHarmonies()
	{
		if (this.harmonies != null)
		{
			this.harmonies.Shuffle<AudioHarmony>();
		}
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0002D0C8 File Offset: 0x0002B2C8
	private void CreateHarmonies()
	{
		List<AudioHarmonyDefinition> list;
		if (this.baseLoadout == null)
		{
			list = this.harmonyDefinitions;
		}
		else
		{
			list = new List<AudioHarmonyDefinition>();
			for (AudioLoadout audioLoadout = this; audioLoadout != null; audioLoadout = audioLoadout.baseLoadout)
			{
				if (audioLoadout.harmonyDefinitions != null)
				{
					for (int i = 0; i < audioLoadout.harmonyDefinitions.Count; i++)
					{
						AudioHarmonyDefinition audioHarmonyDefinition = audioLoadout.harmonyDefinitions[i];
						while (list.Count <= audioHarmonyDefinition.WeekIndex)
						{
							list.Add(null);
						}
						if (list[audioHarmonyDefinition.WeekIndex] == null)
						{
							list[audioHarmonyDefinition.WeekIndex] = audioHarmonyDefinition;
						}
					}
				}
			}
		}
		if (list == null)
		{
			return;
		}
		this.harmonies = new List<AudioHarmony>(list.Count);
		for (int j = 0; j < list.Count; j++)
		{
			AudioHarmonyDefinition audioHarmonyDefinition2 = list[j];
			if (audioHarmonyDefinition2 == null)
			{
				global::Metro.Debug.LogWarning("AudioLoadout: Loadout {0} missing harmony for week {1}.", new object[] { this.Id, j });
				this.harmonies.Add(null);
			}
			else
			{
				this.harmonies.Add(audioHarmonyDefinition2.CreateHarmony(this));
			}
		}
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0002D1D8 File Offset: 0x0002B3D8
	private void CreateModules()
	{
		List<AudioModuleDefinition> list;
		if (this.baseLoadout == null)
		{
			list = this.moduleDefinitions;
		}
		else
		{
			list = new List<AudioModuleDefinition>();
			for (AudioLoadout audioLoadout = this; audioLoadout != null; audioLoadout = audioLoadout.baseLoadout)
			{
				if (audioLoadout.moduleDefinitions != null)
				{
					for (int i = 0; i < audioLoadout.moduleDefinitions.Count; i++)
					{
						AudioModuleDefinition audioModuleDefinition = audioLoadout.moduleDefinitions[i];
						bool flag = false;
						if (audioModuleDefinition.Id != null)
						{
							for (int j = 0; j < list.Count; j++)
							{
								if (list[j].Id == audioModuleDefinition.Id)
								{
									flag = true;
									break;
								}
							}
						}
						if (!flag)
						{
							list.Add(audioModuleDefinition);
						}
					}
				}
			}
		}
		if (list == null)
		{
			return;
		}
		list.Sort((AudioModuleDefinition x, AudioModuleDefinition y) => x.Order - y.Order);
		bool flag2 = false;
		int num = 0;
		while (!flag2 && num < list.Count)
		{
			flag2 = list[num].IsSolo(this);
			num++;
		}
		this.modules = new List<IAudioModule>();
		for (int k = 0; k < list.Count; k++)
		{
			AudioModuleDefinition audioModuleDefinition2 = list[k];
			if ((!flag2 || audioModuleDefinition2.IsSolo(this)) && !audioModuleDefinition2.IsMute(this))
			{
				IAudioModule audioModule = audioModuleDefinition2.CreateModule(this);
				if (audioModule != null)
				{
					this.modules.Add(audioModule);
				}
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			AudioModuleDefinition audioModuleDefinition3 = list[l];
			SubPulseModule pulse = AudioSystem.Instance.Database.GetPulse(audioModuleDefinition3.GetInt(this, "pulse", 1));
			if ((audioModuleDefinition3.Filter.Type & AudioEventType.PeepEmbarks) != AudioEventType.None)
			{
				int @int = audioModuleDefinition3.GetInt(this, "Rhythm", 0);
				if (pulse != null && @int > 0)
				{
					this.PeepPulsePeriod = (float)@int / (float)pulse.Steps.Length;
					this.PeepPulseRhythm = @int;
					this.PeepPulseStepCount = pulse.Steps.Length;
				}
			}
			int int2 = audioModuleDefinition3.GetInt(this, "step", 0);
			if (!(pulse == null) && int2 != -1)
			{
				AudioEventType type = audioModuleDefinition3.Filter.Type;
				if (type == AudioEventType.None)
				{
					global::Metro.Debug.Log("AudioLoadout: Module {0}.{1} has no filter type specified.", new object[] { this.Id, audioModuleDefinition3.Id });
				}
				else
				{
					StationType stationType;
					if ((type & (AudioEventType.PeepAppears | AudioEventType.PeepArrives | AudioEventType.PeepEmbarks)) != AudioEventType.None)
					{
						stationType = audioModuleDefinition3.Filter.PeepType;
					}
					else
					{
						if ((type & (AudioEventType.StationSpawn | AudioEventType.StationMutate)) == AudioEventType.None)
						{
							goto IL_02E7;
						}
						stationType = audioModuleDefinition3.Filter.StationType;
					}
					int num2 = 0;
					if (audioModuleDefinition3.Type == AudioModuleType.Arpeggio)
					{
						num2 = audioModuleDefinition3.GetInt(this, "Flam_Limit", 3);
					}
					if (stationType == StationType.NONE)
					{
						stationType = StationType.CIRCLE | StationType.TRIANGLE | StationType.SQUARE | StationType.CROSS | StationType.DIAMOND | StationType.EGG | StationType.GEM | StationType.PENTAGON | StationType.STAR | StationType.WEDGE;
					}
					this.noteTimings.Add(new AudioLoadout.NoteTiming(type, stationType, audioModuleDefinition3.Filter.IsTransfer, int2, pulse.Steps.Length, num2));
				}
			}
			IL_02E7:;
		}
	}

	// Token: 0x04000412 RID: 1042
	private AudioLoadout baseLoadout;

	// Token: 0x04000413 RID: 1043
	private bool isActive;

	// Token: 0x04000414 RID: 1044
	private List<AudioLoadout.NoteTiming> noteTimings = new List<AudioLoadout.NoteTiming>();

	// Token: 0x04000415 RID: 1045
	private Dictionary<string, global::Attribute> constants;

	// Token: 0x04000416 RID: 1046
	private List<AudioHarmonyDefinition> harmonyDefinitions = new List<AudioHarmonyDefinition>();

	// Token: 0x04000417 RID: 1047
	private List<AudioModuleDefinition> moduleDefinitions = new List<AudioModuleDefinition>();

	// Token: 0x04000418 RID: 1048
	private List<AudioHarmony> harmonies;

	// Token: 0x04000419 RID: 1049
	private global::Attribute areHarmoniesRandomized;

	// Token: 0x0400041A RID: 1050
	private int[] harmonySequenceAssignments;

	// Token: 0x0400041B RID: 1051
	private global::Attribute harmonySequenceAssignmentsAttribute;

	// Token: 0x0400041C RID: 1052
	private int[] harmonyOrder;

	// Token: 0x0400041D RID: 1053
	private global::Attribute harmonyOrderAttribute;

	// Token: 0x0400041E RID: 1054
	private List<IAudioModule> modules;

	// Token: 0x0400041F RID: 1055
	public global::Attribute pedalingBassAttribute;

	// Token: 0x020000CF RID: 207
	private class NoteTiming
	{
		// Token: 0x060006F6 RID: 1782 RVA: 0x0002D4DF File Offset: 0x0002B6DF
		public NoteTiming(AudioEventType eventType, StationType stationType, bool isTransfer, int pulseStep, int pulseFrequency, int arpeggioFlamCount = 0)
		{
			this.eventType = eventType;
			this.stationType = stationType;
			this.isTransfer = isTransfer;
			this.pulseStep = pulseStep;
			this.pulseFrequency = pulseFrequency;
			this.arpeggioFlamCount = arpeggioFlamCount;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0002D51B File Offset: 0x0002B71B
		public void Reset()
		{
			this.noteCount = 0;
			this.lastPulseIndex = -1;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002D52B File Offset: 0x0002B72B
		public bool IsApplicableTo(AudioEventType eventType, StationType stationType, bool isTransfer)
		{
			return (this.eventType & eventType) != AudioEventType.None && (this.stationType == StationType.NONE || (this.stationType & stationType) != StationType.NONE) && (!this.isTransfer || isTransfer);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0002D55C File Offset: 0x0002B75C
		public float GetTiming(int pulseIndex)
		{
			if (this.lastPulseIndex != pulseIndex)
			{
				this.noteCount = 0;
				this.lastPulseIndex = pulseIndex;
			}
			int num = this.pulseStep;
			if (this.arpeggioFlamCount > 0)
			{
				num += this.noteCount % this.arpeggioFlamCount;
				this.noteCount++;
			}
			return (float)num / (float)this.pulseFrequency;
		}

		// Token: 0x04000420 RID: 1056
		private AudioEventType eventType;

		// Token: 0x04000421 RID: 1057
		private StationType stationType;

		// Token: 0x04000422 RID: 1058
		private bool isTransfer;

		// Token: 0x04000423 RID: 1059
		private int pulseStep;

		// Token: 0x04000424 RID: 1060
		private int pulseFrequency;

		// Token: 0x04000425 RID: 1061
		private int arpeggioFlamCount;

		// Token: 0x04000426 RID: 1062
		private int noteCount;

		// Token: 0x04000427 RID: 1063
		private int lastPulseIndex = -1;
	}
}
