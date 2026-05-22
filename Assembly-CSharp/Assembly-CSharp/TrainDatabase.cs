using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000161 RID: 353
public class TrainDatabase
{
	// Token: 0x1700049D RID: 1181
	public TrainDefinition this[string key]
	{
		get
		{
			if (this.trains.ContainsKey(key))
			{
				return this.trains[key];
			}
			return null;
		}
	}

	// Token: 0x1700049E RID: 1182
	// (get) Token: 0x06001028 RID: 4136 RVA: 0x0005D32B File Offset: 0x0005B52B
	public TrainDefinition DefaultTrain
	{
		get
		{
			return this.defaultTrain;
		}
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x0005D333 File Offset: 0x0005B533
	private TrainDatabase()
	{
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x0005D348 File Offset: 0x0005B548
	private bool Load()
	{
		foreach (string text in new List<string> { "Trains/default", "Trains/small" })
		{
			object obj = JSON.Load(text);
			if (obj != null)
			{
				TrainDefinition trainDefinition = TrainDefinition.FromJSON(obj);
				if (trainDefinition != null)
				{
					this.trains.Add(trainDefinition.Id, trainDefinition);
					if (this.defaultTrain == null)
					{
						this.defaultTrain = trainDefinition;
					}
				}
			}
		}
		return true;
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x0005D3E0 File Offset: 0x0005B5E0
	public static TrainDatabase InstantiateWithUgc(List<string> ugcPaths)
	{
		if (TrainDatabase.instance == null)
		{
			TrainDatabase.instance = new TrainDatabase();
			TrainDatabase.instance.Load();
			for (int i = 0; i < ugcPaths.Count; i++)
			{
				string text = ugcPaths[i];
				string text2 = string.Format("{0}/{1}", text, "trains.json");
				string fileName = Path.GetFileName(text);
				if (File.Exists(text2))
				{
					TrainDefinition trainDefinition = TrainDefinition.FromUGC(JSON.LoadFromString(File.ReadAllText(text2)), fileName);
					if (trainDefinition == null)
					{
						global::Metro.Debug.Log("TrainDatabase: Failed to parse UGC trains definition in {0}.", new object[] { fileName });
					}
					else if (!TrainDatabase.instance.trains.TryAdd(trainDefinition.Id, trainDefinition))
					{
						global::UnityEngine.Debug.LogErrorFormat("ThemeDatabase: Duplicate trainDefinition Id '{0}' in {1}.", new object[] { trainDefinition.Id, text2 });
					}
				}
			}
		}
		return TrainDatabase.instance;
	}

	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x0600102C RID: 4140 RVA: 0x0005D4B5 File Offset: 0x0005B6B5
	public static TrainDatabase Instance
	{
		get
		{
			if (TrainDatabase.instance == null)
			{
				TrainDatabase.instance = new TrainDatabase();
				TrainDatabase.instance.Load();
			}
			return TrainDatabase.instance;
		}
	}

	// Token: 0x040008A3 RID: 2211
	private Dictionary<string, TrainDefinition> trains = new Dictionary<string, TrainDefinition>();

	// Token: 0x040008A4 RID: 2212
	private TrainDefinition defaultTrain;

	// Token: 0x040008A5 RID: 2213
	private static TrainDatabase instance;
}
