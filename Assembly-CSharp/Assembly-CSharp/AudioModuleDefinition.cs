using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000D6 RID: 214
public class AudioModuleDefinition
{
	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000713 RID: 1811 RVA: 0x0002D84B File Offset: 0x0002BA4B
	// (set) Token: 0x06000714 RID: 1812 RVA: 0x0002D853 File Offset: 0x0002BA53
	public string Id { get; private set; }

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000715 RID: 1813 RVA: 0x0002D85C File Offset: 0x0002BA5C
	// (set) Token: 0x06000716 RID: 1814 RVA: 0x0002D864 File Offset: 0x0002BA64
	public int Order { get; private set; }

	// Token: 0x06000717 RID: 1815 RVA: 0x0002D86D File Offset: 0x0002BA6D
	public bool IsMute(AudioLoadout loadout)
	{
		return this.GetBool(loadout, "mute", false);
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0002D87C File Offset: 0x0002BA7C
	public bool IsSolo(AudioLoadout loadout)
	{
		return this.GetBool(loadout, "solo", false);
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0002D88B File Offset: 0x0002BA8B
	public bool IsImportant(AudioLoadout loadout)
	{
		return this.GetBool(loadout, "important", false);
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0002D89C File Offset: 0x0002BA9C
	public IAudioModule CreateModule(AudioLoadout loadout)
	{
		IAudioModule audioModule = null;
		Playback playback = null;
		switch (this.Type)
		{
		case AudioModuleType.SimpleSound:
			audioModule = new SimpleSound(this.Filter, this.GetString(loadout, "sample", null), this.IsImportant(loadout), this.GetFloat(loadout, "gain", 1f), this.GetFloat(loadout, "pan", -1f), this.GetString(loadout, "name", null), this.GetFloat(loadout, "pitch", 1f));
			break;
		case AudioModuleType.SimpleLoop:
			audioModule = new SimpleLoop(this.Filter, this.GetString(loadout, "sample", null), this.IsImportant(loadout), this.GetInt(loadout, "channels", 1), (double)this.GetFloat(loadout, "fadeTime", 1f), this.GetFloat(loadout, "gain", 1f), this.GetFloat(loadout, "pan", -1f), this.GetString(loadout, "name", ""), this.GetFloat(loadout, "pitch", 1f));
			break;
		case AudioModuleType.Metronome:
			playback = new Metronome(this.Filter, this.GetStringArray(loadout, "samples", null), this.IsImportant(loadout), this.GetFloat(loadout, "gain", 1f), this.Id);
			break;
		case AudioModuleType.Accompaniment:
			playback = new Accompaniment(this.Filter, this.IsImportant(loadout))
			{
				ChordTone_Pulse = this.GetInt(loadout, "ChordTone_Pulse", 12),
				Chord_Gain = this.GetFloat(loadout, "Chord_Gain", 0f),
				PlayChords_GameOver = this.GetBool(loadout, "PlayChords_GameOver", true),
				PlayChords_WeekOver = this.GetBool(loadout, "PlayChords_WeekOver", true),
				Bass_Gain = this.GetFloat(loadout, "Bass_Gain", 0f)
			};
			break;
		case AudioModuleType.TrainArrives:
			playback = new TrainArrives(this.Filter)
			{
				Dynamic_Range = this.GetFloatArray(loadout, "Dynamic_Range", null),
				Event_Limit = this.GetInt(loadout, "Event_Limit", 0),
				Pitch = this.GetFloat(loadout, "Pitch", 1f),
				Pitch_Var = this.GetFloat(loadout, "Pitch_Var", 0f)
			};
			break;
		case AudioModuleType.TrainEngine:
		{
			TrainEngine trainEngine = new TrainEngine(this.Filter, (double)this.GetFloat(loadout, "fadeTime", 0f), this.GetFloat(loadout, "pitch", 1f));
			TrainEngine.Engines = this.GetStringArray(loadout, "Engines", null);
			trainEngine.Dynamic_Range = this.GetFloatArray(loadout, "Dynamic_Range", null);
			trainEngine.AssignEngineByLine = this.GetBool(loadout, "AssignEngineByLine", false);
			playback = trainEngine;
			break;
		}
		case AudioModuleType.PeepImpatient:
			playback = new PeepImpatient(this.Filter)
			{
				Event_Limit = this.GetInt(loadout, "Event_Limit", 1),
				Gain = this.GetFloat(loadout, "Gain", 1f),
				Pitch = this.GetFloat(loadout, "Pitch", 1f),
				Pitch_Var = this.GetFloat(loadout, "Pitch_Var", 0f)
			};
			break;
		case AudioModuleType.LineLoop:
		{
			LineLoop lineLoop = new LineLoop(this.Filter, this.IsImportant(loadout), this.GetIntArray(loadout, "Rhythms", null), this.GetFloat(loadout, "pitchVar", 0f));
			Playback.FadeIn_Times = this.GetFloatArray(loadout, "FadeIn_Times", null);
			lineLoop.Dynamic_Range = this.GetFloatArray(loadout, "Dynamic_Range", null);
			lineLoop.Swing = (double)this.GetFloat(loadout, "Swing", 0f);
			lineLoop.Swing_Range = this.GetIntArray(loadout, "Swing_Range", null);
			lineLoop.Steps_Double = this.GetIntArray(loadout, "Steps_Double", null);
			lineLoop.Steps_5BarTriplet = this.GetIntArray(loadout, "Steps_5BarTriplet", null);
			lineLoop.Steps_DottedWhole = this.GetIntArray(loadout, "Steps_DottedWhole", null);
			lineLoop.Steps_4BarTriplet = this.GetIntArray(loadout, "Steps_4BarTriplet", null);
			lineLoop.Steps_Whole = this.GetIntArray(loadout, "Steps_Whole", null);
			lineLoop.Steps_DottedHalf = this.GetIntArray(loadout, "Steps_DottedHalf", null);
			lineLoop.Steps_2BarTriplet = this.GetIntArray(loadout, "Steps_2BarTriplet", null);
			lineLoop.Steps_Half = this.GetIntArray(loadout, "Steps_Half", null);
			lineLoop.Steps_1BarTriplet = this.GetIntArray(loadout, "Steps_1BarTriplet", null);
			lineLoop.Steps_Quarter = this.GetIntArray(loadout, "Steps_Quarter", null);
			lineLoop.Steps_2BarQuintuplet = this.GetIntArray(loadout, "Steps_2BarQuintuplet", null);
			lineLoop.Steps_3BarQuintuplet = this.GetIntArray(loadout, "Steps_3BarQuintuplet", null);
			lineLoop.Steps_4BarQuintuplet = this.GetIntArray(loadout, "Steps_4BarQuintuplet", null);
			lineLoop.Steps_2BarSeptuplet = this.GetIntArray(loadout, "Steps_2BarSeptuplet", null);
			lineLoop.Steps_3BarSeptuplet = this.GetIntArray(loadout, "Steps_3BarSeptuplet", null);
			lineLoop.Steps_4BarSeptuplet = this.GetIntArray(loadout, "Steps_4BarSeptuplet", null);
			lineLoop.EmptyStations_Mute = this.GetBool(loadout, "EmptyStations_Mute", false);
			lineLoop.EmptyStations_DuckPrev = this.GetBool(loadout, "EmptyStations_DuckPrev", false);
			Playback.Transpositions = this.GetIntArray(loadout, "Transpositions", null);
			lineLoop.Octave_Chance = this.GetFloat(loadout, "Octave_Chance", 0f);
			Playback.VoiceLimit_FadeTime = (double)this.GetFloat(loadout, "VoiceLimit_FadeTime", 0f);
			Playback.VoiceLimit_Static = this.GetInt(loadout, "VoiceLimit_Static", -1);
			playback = lineLoop;
			break;
		}
		case AudioModuleType.LineCreated:
			playback = new LineCreated(this.Filter, this.IsImportant(loadout), this.GetFloat(loadout, "gain", 0f), (double)this.GetFloat(loadout, "fadeTime", 0f));
			break;
		case AudioModuleType.StationAdded:
			playback = new StationAdded(this.Filter, this.IsImportant(loadout))
			{
				Gain = this.GetFloat(loadout, "Gain", 0f),
				Scenario = this.Id
			};
			break;
		case AudioModuleType.StationCountdown:
			playback = new StationCountdown(this.Filter, this.IsImportant(loadout), this.GetStringArray(loadout, "samples", null))
			{
				Fade_Length = this.GetInt(loadout, "Fade_Length", 0),
				GainSeq = this.GetFloatArray(loadout, "gainSequence", null)
			};
			break;
		case AudioModuleType.Arpeggio:
			playback = new Arpeggio(this.Filter, this.GetString(loadout, "prefix", null), this.GetFloat(loadout, "gain", 1f), this.GetInt(loadout, "step", -1), this.GetFloat(loadout, "pitchVar", 0f), this.GetString(loadout, "scenario", null))
			{
				Flam_Limit = this.GetInt(loadout, "Flam_Limit", 0),
				Rhythm = this.GetInt(loadout, "Rhythm", 0)
			};
			break;
		case AudioModuleType.Beat:
			playback = new Beat(this.Filter, this.IsImportant(loadout), this.GetFloat(loadout, "gain", 1f), this.GetString(loadout, "Sample", "perc_kick"))
			{
				StartingWeekIndex = this.GetInt(loadout, "StartingWeekIndex", 0),
				FadeInLength = this.GetInt(loadout, "FadeInLength", 0),
				Rhythms = this.GetIntArray(loadout, "Rhythms", new int[] { 12 }),
				Rhythms_Double = this.GetIntArray(loadout, "Rhythms_Double", new int[] { 12 })
			};
			break;
		case AudioModuleType.MenuLine:
		{
			MenuScreenPan menuScreenPan = null;
			string @string = this.GetString(loadout, "panScreen", null);
			if (@string != null)
			{
				Vector2 zero = Vector2.zero;
				float[] floatArray = this.GetFloatArray(loadout, "panScreenOffset", null);
				if (floatArray != null && floatArray.Length == 2)
				{
					zero.x = floatArray[0];
					zero.y = floatArray[1];
				}
				menuScreenPan = new MenuScreenPan((MenuOption)Enum.Parse(typeof(MenuOption), @string), zero, this.GetFloat(loadout, "panListenerRadius", -1f), this.GetFloat(loadout, "panFalloffRadius", -1f));
			}
			Playback playback2 = new MenuLinePlayback(this.Filter, this.IsImportant(loadout), this.GetFloat(loadout, "gain", 1f), menuScreenPan, this.GetInt(loadout, "index", -1));
			Playback.Transpositions = this.GetIntArray(loadout, "Transpositions", null);
			playback = playback2;
			break;
		}
		}
		if (audioModule == null && playback != null)
		{
			audioModule = this.CreatePulsedModule(loadout, playback);
		}
		return audioModule;
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x0600071B RID: 1819 RVA: 0x0002E0CC File Offset: 0x0002C2CC
	public AudioModuleType Type
	{
		get
		{
			global::Attribute attribute = this.GetAttribute("type");
			if (attribute == null)
			{
				return AudioModuleType.None;
			}
			return (AudioModuleType)Enum.Parse(typeof(AudioModuleType), attribute.GetString(this.parentLoadout));
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x0600071C RID: 1820 RVA: 0x0002E10C File Offset: 0x0002C30C
	public AudioEventFilter Filter
	{
		get
		{
			if (this.filter.Type != AudioEventType.None)
			{
				return this.filter;
			}
			AudioModuleDefinition baseDefinition = this.BaseDefinition;
			if (baseDefinition != null)
			{
				return baseDefinition.Filter;
			}
			return this.filter;
		}
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x0002E144 File Offset: 0x0002C344
	public bool GetBool(AudioLoadout loadout, string name, bool defaultValue = false)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetBool(loadout);
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x0002E168 File Offset: 0x0002C368
	public int GetInt(AudioLoadout loadout, string name, int defaultValue = 0)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetInt(loadout);
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x0002E18C File Offset: 0x0002C38C
	public int[] GetIntArray(AudioLoadout loadout, string name, int[] defaultValue = null)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetIntArray(loadout);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x0002E1B0 File Offset: 0x0002C3B0
	public float GetFloat(AudioLoadout loadout, string name, float defaultValue = 0f)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetFloat(loadout);
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0002E1D4 File Offset: 0x0002C3D4
	public float[] GetFloatArray(AudioLoadout loadout, string name, float[] defaultValue = null)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetFloatArray(loadout);
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x0002E1F8 File Offset: 0x0002C3F8
	public string GetString(AudioLoadout loadout, string name, string defaultValue = null)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetString(loadout);
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x0002E21C File Offset: 0x0002C41C
	public string[] GetStringArray(AudioLoadout loadout, string name, string[] defaultValue = null)
	{
		global::Attribute attribute = this.GetAttribute(name);
		if (attribute == null)
		{
			return defaultValue;
		}
		return attribute.GetStringArray(loadout);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x0002E240 File Offset: 0x0002C440
	private global::Attribute GetAttribute(string name)
	{
		if (this.attributes.ContainsKey(name))
		{
			return this.attributes[name];
		}
		AudioModuleDefinition baseDefinition = this.BaseDefinition;
		if (baseDefinition != null)
		{
			return baseDefinition.GetAttribute(name);
		}
		return null;
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06000725 RID: 1829 RVA: 0x0002E27C File Offset: 0x0002C47C
	private AudioModuleDefinition BaseDefinition
	{
		get
		{
			if (!string.IsNullOrEmpty(this.Id) && this.Id.Length > 0)
			{
				AudioLoadout baseLoadout = this.parentLoadout.BaseLoadout;
				if (baseLoadout != null)
				{
					return baseLoadout.GetModuleDefinition(this.Id);
				}
			}
			return null;
		}
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0002E2C4 File Offset: 0x0002C4C4
	private IAudioModule CreatePulsedModule(AudioLoadout loadout, Playback playback)
	{
		PulsedAudioModule pulsedAudioModule = new GameObject
		{
			transform = 
			{
				parent = loadout.GameObject.transform
			}
		}.AddComponent<PulsedAudioModule>();
		pulsedAudioModule.Playback = playback;
		int @int = this.GetInt(loadout, "pulse", 1);
		bool @bool = this.GetBool(loadout, "staticPulse", false);
		pulsedAudioModule.Pulse = ((!@bool) ? AudioSystem.Instance.Database.GetPulse(@int) : AudioSystem.Instance.Database.GetStaticPulse(@int));
		return pulsedAudioModule;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0002E340 File Offset: 0x0002C540
	public static AudioModuleDefinition FromJSON(AudioLoadout loadout, JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		AudioModuleDefinition audioModuleDefinition = new AudioModuleDefinition(loadout);
		foreach (string text in jsonDictionary.Keys)
		{
			if (text == "id")
			{
				audioModuleDefinition.Id = jsonDictionary.GetString("id");
			}
			else if (text == "filter")
			{
				audioModuleDefinition.filter = AudioEventFilter.FromJSON(jsonDictionary.GetDictionary("filter"));
			}
			else if (text == "order")
			{
				audioModuleDefinition.Order = jsonDictionary.GetInt("order", 0);
			}
			else
			{
				global::Attribute attribute = global::Attribute.FromJSON(jsonDictionary[text]);
				if (attribute != null)
				{
					audioModuleDefinition.attributes[text] = attribute;
				}
			}
		}
		return audioModuleDefinition;
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x0002E424 File Offset: 0x0002C624
	private AudioModuleDefinition(AudioLoadout loadout)
	{
		this.parentLoadout = loadout;
		this.Order = int.MaxValue;
	}

	// Token: 0x04000448 RID: 1096
	private AudioLoadout parentLoadout;

	// Token: 0x04000449 RID: 1097
	private AudioEventFilter filter;

	// Token: 0x0400044A RID: 1098
	private Dictionary<string, global::Attribute> attributes = new Dictionary<string, global::Attribute>();
}
