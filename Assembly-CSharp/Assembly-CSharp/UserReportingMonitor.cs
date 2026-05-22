using System;
using Unity.Cloud.UserReporting;
using Unity.Cloud.UserReporting.Plugin;
using UnityEngine;

// Token: 0x0200033F RID: 831
public class UserReportingMonitor : MonoBehaviour
{
	// Token: 0x060022CF RID: 8911 RVA: 0x000DD958 File Offset: 0x000DBB58
	public UserReportingMonitor()
	{
		this.IsEnabled = true;
		this.IsHiddenWithoutDimension = true;
		Type type = base.GetType();
		this.MonitorName = type.Name;
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x000DD948 File Offset: 0x000DBB48
	private void Start()
	{
		if (UnityUserReporting.CurrentClient == null)
		{
			UnityUserReporting.Configure();
		}
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x000DD98C File Offset: 0x000DBB8C
	public void Trigger()
	{
		if (!this.IsEnabledAfterTrigger)
		{
			this.IsEnabled = false;
		}
		UnityUserReporting.CurrentClient.TakeScreenshot(2048, 2048, delegate(UserReportScreenshot s)
		{
		});
		UnityUserReporting.CurrentClient.TakeScreenshot(512, 512, delegate(UserReportScreenshot s)
		{
		});
		UnityUserReporting.CurrentClient.CreateUserReport(delegate(UserReport br)
		{
			if (string.IsNullOrEmpty(br.ProjectIdentifier))
			{
				Debug.LogWarning("The user report's project identifier is not set. Please setup cloud services using the Services tab or manually specify a project identifier when calling UnityUserReporting.Configure().");
			}
			br.Summary = this.Summary;
			br.DeviceMetadata.Add(new UserReportNamedValue("Monitor", this.MonitorName));
			string text = "Unknown";
			string text2 = "0.0";
			foreach (UserReportNamedValue userReportNamedValue in br.DeviceMetadata)
			{
				if (userReportNamedValue.Name == "Platform")
				{
					text = userReportNamedValue.Value;
				}
				if (userReportNamedValue.Name == "Version")
				{
					text2 = userReportNamedValue.Value;
				}
			}
			br.Dimensions.Add(new UserReportNamedValue("Monitor.Platform.Version", string.Format("{0}.{1}.{2}", this.MonitorName, text, text2)));
			br.Dimensions.Add(new UserReportNamedValue("Monitor", this.MonitorName));
			br.IsHiddenWithoutDimension = this.IsHiddenWithoutDimension;
			UnityUserReporting.CurrentClient.SendUserReport(br, delegate(bool success, UserReport br2)
			{
				this.Triggered();
			});
		});
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void Triggered()
	{
	}

	// Token: 0x040017C3 RID: 6083
	public bool IsEnabled;

	// Token: 0x040017C4 RID: 6084
	public bool IsEnabledAfterTrigger;

	// Token: 0x040017C5 RID: 6085
	public bool IsHiddenWithoutDimension;

	// Token: 0x040017C6 RID: 6086
	public string MonitorName;

	// Token: 0x040017C7 RID: 6087
	public string Summary;
}
