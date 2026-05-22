using System;
using System.Collections.Generic;

// Token: 0x02000149 RID: 329
public class ScenarioDefinition
{
	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0005253B File Offset: 0x0005073B
	// (set) Token: 0x06000E0D RID: 3597 RVA: 0x00052543 File Offset: 0x00050743
	public string Id { get; private set; }

	// Token: 0x06000E0E RID: 3598 RVA: 0x0005254C File Offset: 0x0005074C
	public ScenarioDefinition(string id)
	{
		this.Id = id;
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00052566 File Offset: 0x00050766
	public int EventCount
	{
		get
		{
			return this.events.Count;
		}
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x00052573 File Offset: 0x00050773
	public ScenarioEvent GetEvent(int eventIndex)
	{
		return this.events[eventIndex];
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x00052584 File Offset: 0x00050784
	public static ScenarioDefinition FromJSON(JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("id");
		if (@string == null)
		{
			return null;
		}
		ScenarioDefinition scenarioDefinition = new ScenarioDefinition(@string);
		JSON.Array array = jsonDictionary.GetArray("events");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				ScenarioEvent scenarioEvent = ScenarioEvent.FromJSON(array.GetDictionary(i));
				if (scenarioEvent != null)
				{
					scenarioDefinition.events.Add(scenarioEvent);
				}
			}
		}
		return scenarioDefinition;
	}

	// Token: 0x04000783 RID: 1923
	private List<ScenarioEvent> events = new List<ScenarioEvent>();
}
