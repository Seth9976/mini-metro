using System;
using System.Collections.Generic;

namespace Unity.Cloud.UserReporting.Client
{
	// Token: 0x0200037B RID: 891
	public class NullUserReportingPlatform : IUserReportingPlatform
	{
		// Token: 0x060024A3 RID: 9379 RVA: 0x000E3074 File Offset: 0x000E1274
		public T DeserializeJson<T>(string json)
		{
			return default(T);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000E308A File Offset: 0x000E128A
		public IDictionary<string, string> GetDeviceMetadata()
		{
			return new Dictionary<string, string>();
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x00004B87 File Offset: 0x00002D87
		public void ModifyUserReport(UserReport userReport)
		{
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x00004B87 File Offset: 0x00002D87
		public void OnEndOfFrame(UserReportingClient client)
		{
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000E3091 File Offset: 0x000E1291
		public void Post(string endpoint, string contentType, byte[] content, Action<float, float> progressCallback, Action<bool, byte[]> callback)
		{
			progressCallback(1f, 1f);
			callback(true, content);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000DFACC File Offset: 0x000DDCCC
		public void RunTask(Func<object> task, Action<object> callback)
		{
			callback(task());
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x00004B87 File Offset: 0x00002D87
		public void SendAnalyticsEvent(string eventName, Dictionary<string, object> eventData)
		{
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000E30AD File Offset: 0x000E12AD
		public string SerializeJson(object instance)
		{
			return string.Empty;
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000E30B4 File Offset: 0x000E12B4
		public void TakeScreenshot(int frameNumber, int maximumWidth, int maximumHeight, object source, Action<int, byte[]> callback)
		{
			callback(frameNumber, new byte[0]);
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x00004B87 File Offset: 0x00002D87
		public void Update(UserReportingClient client)
		{
		}
	}
}
