using System;
using Unity.Cloud.UserReporting.Plugin;
using UnityEngine;

// Token: 0x0200033E RID: 830
public class UserReportingConfigureOnly : MonoBehaviour
{
	// Token: 0x060022CD RID: 8909 RVA: 0x000DD948 File Offset: 0x000DBB48
	private void Start()
	{
		if (UnityUserReporting.CurrentClient == null)
		{
			UnityUserReporting.Configure();
		}
	}
}
