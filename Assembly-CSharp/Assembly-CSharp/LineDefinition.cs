using System;
using System.Collections.Generic;
using System.IO;
using Metro;

// Token: 0x02000110 RID: 272
public class LineDefinition
{
	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06000B38 RID: 2872 RVA: 0x000438C1 File Offset: 0x00041AC1
	// (set) Token: 0x06000B39 RID: 2873 RVA: 0x000438C9 File Offset: 0x00041AC9
	public int LineIndex { get; set; }

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000438D2 File Offset: 0x00041AD2
	public bool IsLoop
	{
		get
		{
			return this.isLoop;
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000438DA File Offset: 0x00041ADA
	public List<LinkStopDefinition> Links
	{
		get
		{
			return this.links;
		}
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x000438E4 File Offset: 0x00041AE4
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.LineIndex);
		writer.Write(this.links.Count);
		for (int i = 0; i < this.links.Count; i++)
		{
			this.links[i].ToStream(writer);
		}
		return true;
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x00043938 File Offset: 0x00041B38
	public static LineDefinition FromStream(BinaryReader reader)
	{
		LineDefinition lineDefinition = new LineDefinition();
		lineDefinition.LineIndex = reader.ReadInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			lineDefinition.links.Add(LinkStopDefinition.FromStream(reader));
		}
		return lineDefinition;
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x0004397C File Offset: 0x00041B7C
	public static LineDefinition FromJSON(int index, JSON.Dictionary dictionary)
	{
		if (dictionary == null)
		{
			return null;
		}
		LineDefinition lineDefinition = new LineDefinition();
		lineDefinition.LineIndex = (dictionary.ContainsKey("index") ? dictionary.GetInt("index", 0) : index);
		JSON.Array array = dictionary.GetArray("links");
		for (int i = 0; i < array.Count; i++)
		{
			LinkStopDefinition linkStopDefinition = LinkStopDefinition.FromJSON(array.GetDictionary(i));
			if (linkStopDefinition != null)
			{
				lineDefinition.links.Add(linkStopDefinition);
			}
		}
		return lineDefinition;
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x000439F0 File Offset: 0x00041BF0
	public static LineDefinition FromUGC(int index, JSON.Dictionary dictionary, CityDefinition city, bool inPreview)
	{
		if (dictionary == null)
		{
			return null;
		}
		LineDefinition lineDefinition = new LineDefinition();
		lineDefinition.LineIndex = index;
		int @int = dictionary.GetInt("index", index);
		if (inPreview && @int >= 0 && @int < city.LineCount)
		{
			lineDefinition.LineIndex = @int;
		}
		lineDefinition.isLoop = dictionary.GetBool("loop");
		JSON.Array array = dictionary.GetArray("links");
		if (array == null)
		{
			if (inPreview)
			{
				Debug.Log("LineDefinition.FromUGC: Failed to parse preview line \"links\" array for preview line {0}.", new object[] { index });
			}
			else
			{
				Debug.Log("LineDefinition.FromUGC: Failed to parse permanent line \"links\" array for permanent line {0}.", new object[] { index });
			}
			return null;
		}
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Dictionary dictionary2 = array.GetDictionary(i);
			if (dictionary2 == null)
			{
				if (inPreview)
				{
					Debug.Log("LineDefinition.FromUGC: Failed to load link dictionary {0} on preview line {1}.", new object[] { i, index });
				}
				else
				{
					Debug.Log("LineDefinition.FromUGC: Failed to load link dictionary {0} on permanent line {1}.", new object[] { i, index });
				}
				return null;
			}
			LinkStopDefinition linkStopDefinition = LinkStopDefinition.FromUGC(dictionary2, city, i == 0 || i == array.Count - 1, inPreview);
			if (linkStopDefinition == null)
			{
				if (inPreview)
				{
					Debug.Log("LineDefinition.FromUGC: Failed to parse link {0} on preview line {1}.", new object[] { i, index });
				}
				else
				{
					Debug.Log("LineDefinition.FromUGC: Failed to parse link {0} on permanent line {1}.", new object[] { i, index });
				}
				return null;
			}
			lineDefinition.links.Add(linkStopDefinition);
		}
		if (!inPreview && lineDefinition.IsLoop && !lineDefinition.links[0].Tag.Equals(lineDefinition.links[lineDefinition.links.Count - 1].Tag))
		{
			Debug.Log("LineDefinition.FromUGC: Line {0} loops, but the first and last link don't connect to the same station. Make sure the first and last link have the same \"station\" value, or you may see trains teleport across ends of the line.", new object[] { index });
		}
		return lineDefinition;
	}

	// Token: 0x0400063D RID: 1597
	private List<LinkStopDefinition> links = new List<LinkStopDefinition>();

	// Token: 0x0400063E RID: 1598
	private bool isLoop;
}
