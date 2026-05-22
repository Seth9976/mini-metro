using System;
using System.Runtime.InteropServices;
using Metro;
using UnityEngine;

// Token: 0x020002F5 RID: 757
public class StonePlatform : Platform
{
	// Token: 0x06001FEB RID: 8171 RVA: 0x000D1490 File Offset: 0x000CF690
	public override bool Start()
	{
		this.lastReportedPlayTime = Time.realtimeSinceStartup;
		base.LeaderboardState = PlatformLeaderboardState.NotSupported;
		base.HistogramPlatformId = "steam";
		base.Start();
		IntPtr intPtr = IntPtr.Zero;
		intPtr = Marshal.GetFunctionPointerForDelegate<OriginAPI.LogDelegate>(new OriginAPI.LogDelegate(global::Metro.Debug.Log));
		int num = 0;
		try
		{
			num = StoneAPI.Start(intPtr);
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("StonePlatform: Exception when calling StoneAPI.\n{0}", new object[] { ex });
			num = -1;
		}
		if (num == 0)
		{
			global::Metro.Debug.Log("StonePlatform: Started successfully.");
			this.started = true;
		}
		else
		{
			global::Metro.Debug.Log("StonePlatform: Failed to initialise, exiting.");
			this.started = false;
			Main.Instance.Exit();
		}
		return this.started;
	}

	// Token: 0x06001FEC RID: 8172 RVA: 0x000D1544 File Offset: 0x000CF744
	public override void Stop()
	{
		if (!this.started)
		{
			return;
		}
		int num = (int)((Time.realtimeSinceStartup - this.lastReportedPlayTime) / 60f);
		if (num > 0)
		{
			StoneAPI.ReportPlayTime(num);
			this.lastReportedPlayTime = Time.realtimeSinceStartup;
		}
		this.started = false;
	}

	// Token: 0x06001FED RID: 8173 RVA: 0x000D158C File Offset: 0x000CF78C
	public override void Update()
	{
		if (!this.started)
		{
			return;
		}
		if (!StoneAPI.IsStoneRunning())
		{
			this.Stop();
			Main.Instance.Exit();
			return;
		}
		if (Time.realtimeSinceStartup - this.lastReportedPlayTime > 600f)
		{
			StoneAPI.ReportPlayTime(10);
			this.lastReportedPlayTime += 600f;
		}
	}

	// Token: 0x06001FEE RID: 8174 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool SupportsUgc()
	{
		return true;
	}

	// Token: 0x04001583 RID: 5507
	private float lastReportedPlayTime;

	// Token: 0x04001584 RID: 5508
	private bool started;
}
