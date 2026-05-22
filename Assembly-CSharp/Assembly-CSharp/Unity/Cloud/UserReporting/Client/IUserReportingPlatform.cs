using System;
using System.Collections.Generic;

namespace Unity.Cloud.UserReporting.Client
{
	// Token: 0x02000379 RID: 889
	public interface IUserReportingPlatform
	{
		// Token: 0x06002499 RID: 9369
		T DeserializeJson<T>(string json);

		// Token: 0x0600249A RID: 9370
		IDictionary<string, string> GetDeviceMetadata();

		// Token: 0x0600249B RID: 9371
		void ModifyUserReport(UserReport userReport);

		// Token: 0x0600249C RID: 9372
		void OnEndOfFrame(UserReportingClient client);

		// Token: 0x0600249D RID: 9373
		void Post(string endpoint, string contentType, byte[] content, Action<float, float> progressCallback, Action<bool, byte[]> callback);

		// Token: 0x0600249E RID: 9374
		void RunTask(Func<object> task, Action<object> callback);

		// Token: 0x0600249F RID: 9375
		void SendAnalyticsEvent(string eventName, Dictionary<string, object> eventData);

		// Token: 0x060024A0 RID: 9376
		string SerializeJson(object instance);

		// Token: 0x060024A1 RID: 9377
		void TakeScreenshot(int frameNumber, int maximumWidth, int maximumHeight, object source, Action<int, byte[]> callback);

		// Token: 0x060024A2 RID: 9378
		void Update(UserReportingClient client);
	}
}
