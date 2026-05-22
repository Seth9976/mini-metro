using System;
using System.Collections.Generic;
using Metro;

// Token: 0x02000162 RID: 354
public class TrainDefinition
{
	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x0600102D RID: 4141 RVA: 0x0005D4D8 File Offset: 0x0005B6D8
	// (set) Token: 0x0600102E RID: 4142 RVA: 0x0005D4E0 File Offset: 0x0005B6E0
	public string Id { get; set; }

	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x0600102F RID: 4143 RVA: 0x0005D4E9 File Offset: 0x0005B6E9
	// (set) Token: 0x06001030 RID: 4144 RVA: 0x0005D4F1 File Offset: 0x0005B6F1
	public int Capacity { get; private set; }

	// Token: 0x06001031 RID: 4145 RVA: 0x0005D4FC File Offset: 0x0005B6FC
	public LocomotiveDefinition GetLocomotiveDefinition(AssetType type, bool alsoSearchDefault = true)
	{
		for (int i = 0; i < this.locomotives.Count; i++)
		{
			if (this.locomotives[i].Type == type)
			{
				return this.locomotives[i];
			}
		}
		if (alsoSearchDefault)
		{
			return TrainDatabase.Instance["default"].GetLocomotiveDefinition(type, false);
		}
		return null;
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x0005D55C File Offset: 0x0005B75C
	public static TrainDefinition FromJSON(object jsonDictionary)
	{
		if (jsonDictionary is JSON.Dictionary)
		{
			JSON.Dictionary dictionary = jsonDictionary as JSON.Dictionary;
			TrainDefinition trainDefinition = new TrainDefinition();
			trainDefinition.Id = dictionary.GetString("id");
			trainDefinition.Capacity = dictionary.GetInt("capacity", 0);
			JSON.Array array = dictionary.GetArray("locomotives");
			if (array != null)
			{
				for (int i = 0; i < array.Count; i++)
				{
					LocomotiveDefinition locomotiveDefinition = LocomotiveDefinition.FromJSON(trainDefinition, array.GetDictionary(i));
					if (locomotiveDefinition != null)
					{
						trainDefinition.locomotives.Add(locomotiveDefinition);
					}
				}
			}
			return trainDefinition;
		}
		return null;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x0005D5E4 File Offset: 0x0005B7E4
	public static TrainDefinition FromUGC(object jsonDictionary, string ugcId)
	{
		if (jsonDictionary is JSON.Dictionary)
		{
			try
			{
				JSON.Dictionary dictionary = jsonDictionary as JSON.Dictionary;
				TrainDefinition trainDefinition = new TrainDefinition();
				trainDefinition.Id = string.Format("{0}-{1}", ugcId, dictionary.GetString("id"));
				trainDefinition.Capacity = dictionary.GetInt("capacity", 6);
				if (trainDefinition.Capacity < 1)
				{
					Debug.Log("TrainDefinition.FromUGC: Train capacity must be greater than 0.");
					trainDefinition.Capacity = 1;
				}
				JSON.Array array = dictionary.GetArray("locomotives");
				if (array == null)
				{
					Debug.Log("TrainDefinition.FromUGC: Failed to find a valid \"locomotives\" array.");
				}
				for (int i = 0; i < array.Count; i++)
				{
					LocomotiveDefinition locomotiveDefinition = LocomotiveDefinition.FromUGC(trainDefinition, array.GetDictionary(i));
					if (locomotiveDefinition != null)
					{
						if (trainDefinition.GetLocomotiveDefinition(locomotiveDefinition.Type, false) != null)
						{
							Debug.Log("TrainDefinition.FromUGC: Attempting to add duplicate locomotive definition for {0}.", new object[] { locomotiveDefinition.Type });
						}
						else
						{
							trainDefinition.locomotives.Add(locomotiveDefinition);
						}
					}
				}
				if (trainDefinition.locomotives.Count < 3)
				{
					Debug.Log("TrainDefinition.FromUGC: Did not find locomotive definitions for all train types. Valid types are \"Locomotive\", \"Shinkansen\", and \"Tram\".");
				}
				return trainDefinition;
			}
			catch (Exception ex)
			{
				Debug.Log("TrainDefinition.FromUGC: Encountered an unexpected error loading UGC trains:");
				Debug.Log(ex.Message);
				Debug.Log(ex.StackTrace);
			}
		}
		return null;
	}

	// Token: 0x040008A6 RID: 2214
	private List<LocomotiveDefinition> locomotives = new List<LocomotiveDefinition>();
}
