using System;
using System.Collections.Generic;
using Metro;

// Token: 0x02000148 RID: 328
public class ScenarioDatabase
{
	// Token: 0x170003E1 RID: 993
	public ScenarioDefinition this[string key]
	{
		get
		{
			if (!this.scenarios.ContainsKey(key))
			{
				return null;
			}
			return this.scenarios[key];
		}
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x00052448 File Offset: 0x00050648
	public bool Load()
	{
		Debug.Log("ScenarioDatabase: Loading scenarios.");
		List<string> list = new List<string>();
		if (!Main.IsDemo)
		{
			list.Add("Scenarios/tutorial");
		}
		foreach (string text in list)
		{
			Debug.Log("ScenarioDatabase: Loading scenario '{0}'.", new object[] { text });
			JSON.Dictionary dictionary = JSON.Load(text) as JSON.Dictionary;
			if (dictionary == null)
			{
				Debug.Log("ScenarioDatabase: Failed to load JSON.");
			}
			else
			{
				ScenarioDefinition scenarioDefinition = ScenarioDefinition.FromJSON(dictionary);
				if (scenarioDefinition == null)
				{
					Debug.Log("ScenarioDatabase: Failed to parse JSON.");
				}
				else
				{
					this.scenarios.Add(scenarioDefinition.Id, scenarioDefinition);
				}
			}
		}
		return true;
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x00052510 File Offset: 0x00050710
	private ScenarioDatabase()
	{
	}

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x06000E0B RID: 3595 RVA: 0x00052523 File Offset: 0x00050723
	public static ScenarioDatabase Instance
	{
		get
		{
			if (ScenarioDatabase.instance == null)
			{
				ScenarioDatabase.instance = new ScenarioDatabase();
			}
			return ScenarioDatabase.instance;
		}
	}

	// Token: 0x04000780 RID: 1920
	private Dictionary<string, ScenarioDefinition> scenarios = new Dictionary<string, ScenarioDefinition>();

	// Token: 0x04000781 RID: 1921
	private static ScenarioDatabase instance;
}
