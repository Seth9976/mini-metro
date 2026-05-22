using System;
using UnityEngine;

// Token: 0x0200033D RID: 829
public class FramerateMonitor : UserReportingMonitor
{
	// Token: 0x060022CB RID: 8907 RVA: 0x000DD8CE File Offset: 0x000DBACE
	public FramerateMonitor()
	{
		this.MaximumDurationInSeconds = 10f;
		this.MinimumFramerate = 15f;
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x000DD8EC File Offset: 0x000DBAEC
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		if (1f / deltaTime < this.MinimumFramerate)
		{
			this.duration += deltaTime;
		}
		else
		{
			this.duration = 0f;
		}
		if (this.duration > this.MaximumDurationInSeconds)
		{
			this.duration = 0f;
			base.Trigger();
		}
	}

	// Token: 0x040017C0 RID: 6080
	private float duration;

	// Token: 0x040017C1 RID: 6081
	public float MaximumDurationInSeconds;

	// Token: 0x040017C2 RID: 6082
	public float MinimumFramerate;
}
