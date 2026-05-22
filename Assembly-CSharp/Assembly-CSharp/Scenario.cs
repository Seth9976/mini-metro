using System;

// Token: 0x02000147 RID: 327
public class Scenario
{
	// Token: 0x170003DF RID: 991
	// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00052348 File Offset: 0x00050548
	public ScenarioDefinition Definition
	{
		get
		{
			return this.definition;
		}
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x00052350 File Offset: 0x00050550
	public Scenario(ScenarioDefinition definition)
	{
		this.definition = definition;
		this.nextEventIndex = 0;
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x00052371 File Offset: 0x00050571
	public void Restart()
	{
		this.nextEventIndex = 0;
		this.nextEventTime = -1f;
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x00052388 File Offset: 0x00050588
	public void Update(Game game)
	{
		if (this.nextEventTime == -1f)
		{
			this.nextEventTime = game.City.Clock.Time;
		}
		while (this.nextEventIndex < this.definition.EventCount)
		{
			ScenarioEvent @event = this.definition.GetEvent(this.nextEventIndex);
			if (!game.RunEvent(@event, this.nextEventTime))
			{
				break;
			}
			this.nextEventIndex++;
			this.nextEventTime = game.City.Clock.Time;
		}
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06000E07 RID: 3591 RVA: 0x00052412 File Offset: 0x00050612
	public bool AnyEventsRemaining
	{
		get
		{
			return this.nextEventIndex < this.definition.EventCount;
		}
	}

	// Token: 0x0400077D RID: 1917
	private ScenarioDefinition definition;

	// Token: 0x0400077E RID: 1918
	private int nextEventIndex;

	// Token: 0x0400077F RID: 1919
	private float nextEventTime = -1f;
}
