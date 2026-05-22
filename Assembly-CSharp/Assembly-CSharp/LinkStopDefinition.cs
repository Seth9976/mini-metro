using System;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x0200012D RID: 301
public class LinkStopDefinition
{
	// Token: 0x17000375 RID: 885
	// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0004BD49 File Offset: 0x00049F49
	// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x0004BD51 File Offset: 0x00049F51
	public string Tag { get; set; }

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0004BD5A File Offset: 0x00049F5A
	public LinkStopConfiguration GetConfig(int index)
	{
		return this.configs[index];
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x0004BD68 File Offset: 0x00049F68
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Tag);
		for (int i = 0; i < 2; i++)
		{
			writer.Write((int)this.configs[i].Direction);
			writer.Write(this.configs[i].Platform);
		}
		return true;
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x0004BDBC File Offset: 0x00049FBC
	public static LinkStopDefinition FromStream(BinaryReader reader)
	{
		LinkStopDefinition linkStopDefinition = new LinkStopDefinition();
		linkStopDefinition.Tag = reader.ReadString();
		for (int i = 0; i < 2; i++)
		{
			linkStopDefinition.configs[i] = new LinkStopConfiguration((CardinalDirection)reader.ReadInt32(), reader.ReadInt32());
		}
		return linkStopDefinition;
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x0004BE08 File Offset: 0x0004A008
	public static LinkStopDefinition FromJSON(JSON.Dictionary dictionary)
	{
		LinkStopDefinition linkStopDefinition = new LinkStopDefinition();
		linkStopDefinition.Tag = dictionary.GetString("station");
		JSON.Array array = dictionary.GetArray("stops");
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Dictionary dictionary2 = array.GetDictionary(i);
			linkStopDefinition.configs[i] = new LinkStopConfiguration((CardinalDirection)Enum.Parse(typeof(CardinalDirection), dictionary2.GetString("direction")), dictionary2.GetInt("platform", 0));
		}
		return linkStopDefinition;
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x0004BE90 File Offset: 0x0004A090
	public static LinkStopDefinition FromUGC(JSON.Dictionary dictionary, CityDefinition city, bool linkFirstOrLast, bool inPreview)
	{
		LinkStopDefinition linkStopDefinition = new LinkStopDefinition();
		string @string = dictionary.GetString("station");
		if (@string == null)
		{
			global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Link is missing \"station\" id reference.");
			return null;
		}
		bool flag = false;
		if (!inPreview)
		{
			for (int i = 0; i < city.StationCount; i++)
			{
				if (city.GetStation(i).Tag.Equals(@string))
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			for (int j = 0; j < city.PreviewStations.Count; j++)
			{
				if (city.PreviewStations[j].Tag.Equals(@string))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Failed to find station with id {0}.", new object[] { @string });
			return null;
		}
		linkStopDefinition.Tag = @string;
		JSON.Array array = dictionary.GetArray("stops");
		if (array == null)
		{
			global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Link dictionary is missing valid \"stops\" array.");
			return null;
		}
		if (linkFirstOrLast)
		{
			if (array.Count < 1)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: The first and last links' \"stops\" array must have one stop dictionary.");
				return null;
			}
			if (array.Count > 1)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: The first and last links' \"stops\" array only needs one dictionary.");
			}
		}
		else
		{
			if (array.Count < 2)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Link \"stops\" array must have two stop dictionaries.");
				return null;
			}
			if (array.Count > 2)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Link \"stops\" array has more than two stops. Only the first two are read.");
			}
		}
		for (int k = 0; k < Mathf.Min(array.Count, 2); k++)
		{
			JSON.Dictionary dictionary2 = array.GetDictionary(k);
			if (dictionary2 == null)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Failed to read stop dictionary.");
				return null;
			}
			string string2 = dictionary2.GetString("direction");
			if (string2 == null)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Stop dictionary must contain a \"direction\". Valid directions are \"NORTH\", \"SOUTH\", \"EAST\", \"WEST\", \"NORTHWEST\", \"NORTHEAST\", \"SOUTHWEST\", and \"SOUTHEAST\".");
				return null;
			}
			try
			{
				CardinalDirection cardinalDirection = (CardinalDirection)Enum.Parse(typeof(CardinalDirection), string2);
				int @int = dictionary2.GetInt("platform", 0);
				if (@int > 3 || @int < -3)
				{
					global::Metro.Debug.Log("LinkStopDefinition.FromUGC: Stop \"platform\" values should be within the range +3 to -3.");
				}
				linkStopDefinition.configs[k] = new LinkStopConfiguration(cardinalDirection, @int);
			}
			catch (ArgumentException)
			{
				global::Metro.Debug.Log("LinkStopDefinition.FromUGC: {0} is not a valid direction. Valid directions are \"NORTH\", \"SOUTH\", \"EAST\", \"WEST\", \"NORTHWEST\", \"NORTHEAST\", \"SOUTHWEST\", and \"SOUTHEAST\".", new object[] { string2 });
				return null;
			}
		}
		return linkStopDefinition;
	}

	// Token: 0x040006CD RID: 1741
	private LinkStopConfiguration[] configs = new LinkStopConfiguration[2];
}
