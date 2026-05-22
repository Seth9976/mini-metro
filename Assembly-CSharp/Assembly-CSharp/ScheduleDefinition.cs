using System;
using System.Collections.Generic;
using System.IO;
using Metro;

// Token: 0x0200014C RID: 332
public class ScheduleDefinition
{
	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00053015 File Offset: 0x00051215
	// (set) Token: 0x06000E6E RID: 3694 RVA: 0x0005301D File Offset: 0x0005121D
	public int NumDays { get; set; }

	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00053026 File Offset: 0x00051226
	// (set) Token: 0x06000E70 RID: 3696 RVA: 0x0005302E File Offset: 0x0005122E
	public float Randomness { get; set; }

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00053037 File Offset: 0x00051237
	// (set) Token: 0x06000E72 RID: 3698 RVA: 0x0005303F File Offset: 0x0005123F
	public List<StationType> Types { get; set; }

	// Token: 0x06000E73 RID: 3699 RVA: 0x00053048 File Offset: 0x00051248
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.NumDays);
		writer.Write(this.Randomness);
		writer.Write(this.Types.Count);
		for (int i = 0; i < this.Types.Count; i++)
		{
			writer.Write((int)this.Types[i]);
		}
		return true;
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x000530A8 File Offset: 0x000512A8
	public static ScheduleDefinition FromStream(BinaryReader reader)
	{
		ScheduleDefinition scheduleDefinition = new ScheduleDefinition();
		scheduleDefinition.NumDays = reader.ReadInt32();
		scheduleDefinition.Randomness = reader.ReadSingle();
		int num = reader.ReadInt32();
		scheduleDefinition.Types = new List<StationType>(num);
		for (int i = 0; i < num; i++)
		{
			scheduleDefinition.Types.Add((StationType)reader.ReadInt32());
		}
		return scheduleDefinition;
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x00053104 File Offset: 0x00051304
	public static ScheduleDefinition FromJSON(JSON.Dictionary dictionary)
	{
		ScheduleDefinition scheduleDefinition = new ScheduleDefinition();
		int num = 7;
		if (dictionary.ContainsKey("numDays"))
		{
			num = dictionary.GetInt("numDays", 0);
		}
		scheduleDefinition.NumDays = num;
		float num2 = 0f;
		if (dictionary.ContainsKey("randomness"))
		{
			num2 = dictionary.GetFloat("randomness", 0f);
		}
		scheduleDefinition.Randomness = num2;
		List<StationType> list = new List<StationType>();
		JSON.Array array = dictionary.GetArray("types");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				list.Add(StationTypes.Parse(array.GetString(i)));
			}
		}
		scheduleDefinition.Types = list;
		return scheduleDefinition;
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x000531B0 File Offset: 0x000513B0
	public static ScheduleDefinition FromUGC(JSON.Dictionary dictionary)
	{
		ScheduleDefinition scheduleDefinition = new ScheduleDefinition();
		int num = 7;
		if (dictionary.ContainsKey("numDays"))
		{
			num = dictionary.GetInt("numDays", 7);
		}
		if (num < 1)
		{
			Debug.Log("ScheduleDefinition.FromUGC: numDays cannot be less than 1.");
			num = 1;
		}
		scheduleDefinition.NumDays = num;
		float num2 = 0f;
		if (dictionary.ContainsKey("randomness"))
		{
			num2 = dictionary.GetFloat("randomness", 0f);
		}
		if (num2 < 0f)
		{
			Debug.Log("ScheduleDefinition.FromUGC: randomness cannot be less than 0.");
			num2 = 0f;
		}
		if (num2 >= 1f)
		{
			Debug.Log("ScheduleDefinition.FromUGC: randomness cannot be greater than 1.");
			num2 = 1f;
		}
		scheduleDefinition.Randomness = num2;
		List<StationType> list = new List<StationType>();
		JSON.Array array = dictionary.GetArray("types");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				StationType stationType = StationTypes.Parse(array.GetString(i));
				if (stationType.Equals(StationType.NONE))
				{
					Debug.Log("ScheduleDefinition.FromUGC: {0} is not a valid station type for a schedule. Defaulted to CIRCLE.", new object[] { array.GetString(i) });
					stationType = StationType.CIRCLE;
				}
				list.Add(stationType);
			}
		}
		if (list.Count < 1)
		{
			Debug.Log("ScheduleDefinition.FromUGC: Failed to find any station types.");
			return null;
		}
		scheduleDefinition.Types = list;
		return scheduleDefinition;
	}
}
