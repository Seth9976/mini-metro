using System;
using System.Collections.Generic;

// Token: 0x020000C8 RID: 200
public class AudioHarmonyDefinition
{
	// Token: 0x1700017A RID: 378
	// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0002BD6D File Offset: 0x00029F6D
	// (set) Token: 0x060006B3 RID: 1715 RVA: 0x0002BD75 File Offset: 0x00029F75
	public int WeekIndex { get; private set; }

	// Token: 0x060006B4 RID: 1716 RVA: 0x0002BD7E File Offset: 0x00029F7E
	public AudioHarmony CreateHarmony(AudioLoadout loadout)
	{
		return new AudioHarmony(this.GetSequences(loadout), this.GetBassSequence(loadout), this.GetScreenSequences(loadout));
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0002BD9C File Offset: 0x00029F9C
	public static AudioHarmonyDefinition FromJSON(AudioLoadout loadout, int defaultWeekIndex, JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		AudioHarmonyDefinition audioHarmonyDefinition = new AudioHarmonyDefinition(loadout)
		{
			WeekIndex = defaultWeekIndex
		};
		JSON.Array array = jsonDictionary.GetArray("sequences");
		if (array != null)
		{
			audioHarmonyDefinition.sequenceAttributes = new List<global::Attribute>(array.Count);
			for (int i = 0; i < array.Count; i++)
			{
				audioHarmonyDefinition.sequenceAttributes.Add(global::Attribute.FromJSON(array[i]));
			}
		}
		if (jsonDictionary.ContainsKey("bass"))
		{
			audioHarmonyDefinition.bassAttribute = global::Attribute.FromJSON(jsonDictionary["bass"]);
		}
		if (jsonDictionary.ContainsKey("screens"))
		{
			JSON.Dictionary dictionary = jsonDictionary.GetDictionary("screens");
			if (dictionary != null)
			{
				audioHarmonyDefinition.screenSequenceAttributes = new Dictionary<GameScreen, global::Attribute>();
				foreach (string text in dictionary.Keys)
				{
					GameScreen gameScreen = (GameScreen)Enum.Parse(typeof(GameScreen), text);
					audioHarmonyDefinition.screenSequenceAttributes[gameScreen] = global::Attribute.FromJSON(dictionary[text]);
				}
			}
		}
		return audioHarmonyDefinition;
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x0002BEC4 File Offset: 0x0002A0C4
	private List<string[]> GetSequences(AudioLoadout loadout)
	{
		if (this.sequenceAttributes != null)
		{
			List<string[]> list = new List<string[]>(this.sequenceAttributes.Count);
			for (int i = 0; i < this.sequenceAttributes.Count; i++)
			{
				list.Add(this.sequenceAttributes[i].GetStringArray(loadout));
			}
			return list;
		}
		AudioHarmonyDefinition baseDefinition = this.BaseDefinition;
		if (baseDefinition != null)
		{
			return baseDefinition.GetSequences(loadout);
		}
		return null;
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0002BF2D File Offset: 0x0002A12D
	private string[] GetBassSequence(AudioLoadout loadout)
	{
		if (this.bassAttribute != null)
		{
			return this.bassAttribute.GetStringArray(loadout);
		}
		if (this.BaseDefinition != null)
		{
			return this.BaseDefinition.GetBassSequence(loadout);
		}
		return null;
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0002BF5C File Offset: 0x0002A15C
	private Dictionary<GameScreen, string[]> GetScreenSequences(AudioLoadout loadout)
	{
		Dictionary<GameScreen, string[]> dictionary = new Dictionary<GameScreen, string[]>();
		for (AudioHarmonyDefinition audioHarmonyDefinition = this; audioHarmonyDefinition != null; audioHarmonyDefinition = audioHarmonyDefinition.BaseDefinition)
		{
			if (audioHarmonyDefinition.screenSequenceAttributes != null)
			{
				foreach (GameScreen gameScreen in audioHarmonyDefinition.screenSequenceAttributes.Keys)
				{
					if (!dictionary.ContainsKey(gameScreen))
					{
						dictionary[gameScreen] = audioHarmonyDefinition.screenSequenceAttributes[gameScreen].GetStringArray(loadout);
					}
				}
			}
		}
		return dictionary;
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0002BFEC File Offset: 0x0002A1EC
	private AudioHarmonyDefinition BaseDefinition
	{
		get
		{
			AudioLoadout baseLoadout = this.parentLoadout.BaseLoadout;
			if (baseLoadout != null)
			{
				return baseLoadout.GetHarmonyDefinition(this.WeekIndex);
			}
			return null;
		}
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0002C016 File Offset: 0x0002A216
	private AudioHarmonyDefinition(AudioLoadout loadout)
	{
		this.parentLoadout = loadout;
	}

	// Token: 0x040003F8 RID: 1016
	private AudioLoadout parentLoadout;

	// Token: 0x040003FA RID: 1018
	private List<global::Attribute> sequenceAttributes;

	// Token: 0x040003FB RID: 1019
	private global::Attribute bassAttribute;

	// Token: 0x040003FC RID: 1020
	private Dictionary<GameScreen, global::Attribute> screenSequenceAttributes;
}
