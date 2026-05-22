using System;

namespace UnityEngine
{
	// Token: 0x020000D4 RID: 212
	public interface ILogHandler
	{
		// Token: 0x06000410 RID: 1040
		void LogFormat(LogType logType, Object context, string format, params object[] args);

		// Token: 0x06000411 RID: 1041
		void LogException(Exception exception, Object context);
	}
}
