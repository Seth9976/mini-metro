using System;

namespace UnityEngine
{
	// Token: 0x020000D3 RID: 211
	public interface ILogger : ILogHandler
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000409 RID: 1033
		ILogHandler logHandler { get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600040A RID: 1034
		bool logEnabled { get; }

		// Token: 0x0600040B RID: 1035
		bool IsLogTypeAllowed(LogType logType);

		// Token: 0x0600040C RID: 1036
		void Log(LogType logType, object message);

		// Token: 0x0600040D RID: 1037
		void Log(LogType logType, object message, Object context);

		// Token: 0x0600040E RID: 1038
		void LogError(string tag, object message);

		// Token: 0x0600040F RID: 1039
		void LogFormat(LogType logType, string format, params object[] args);
	}
}
