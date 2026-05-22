using System;
using System.Globalization;

namespace UnityEngine
{
	// Token: 0x020000D5 RID: 213
	public class Logger : ILogger, ILogHandler
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x00009534 File Offset: 0x00007734
		public Logger(ILogHandler logHandler)
		{
			this.logHandler = logHandler;
			this.logEnabled = true;
			this.filterLogType = LogType.Log;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00009556 File Offset: 0x00007756
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x0000955E File Offset: 0x0000775E
		public ILogHandler logHandler { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00009567 File Offset: 0x00007767
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x0000956F File Offset: 0x0000776F
		public bool logEnabled { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00009578 File Offset: 0x00007778
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00009580 File Offset: 0x00007780
		public LogType filterLogType { get; set; }

		// Token: 0x06000419 RID: 1049 RVA: 0x0000958C File Offset: 0x0000778C
		public bool IsLogTypeAllowed(LogType logType)
		{
			bool logEnabled = this.logEnabled;
			if (logEnabled)
			{
				bool flag = logType == LogType.Exception;
				if (flag)
				{
					return true;
				}
				bool flag2 = this.filterLogType != LogType.Exception;
				if (flag2)
				{
					return logType <= this.filterLogType;
				}
			}
			return false;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000095D8 File Offset: 0x000077D8
		private static string GetString(object message)
		{
			bool flag = message == null;
			string text;
			if (flag)
			{
				text = "Null";
			}
			else
			{
				IFormattable formattable = message as IFormattable;
				bool flag2 = formattable != null;
				if (flag2)
				{
					text = formattable.ToString(null, CultureInfo.InvariantCulture);
				}
				else
				{
					text = message.ToString();
				}
			}
			return text;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00009624 File Offset: 0x00007824
		public void Log(LogType logType, object message)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, null, "{0}", new object[] { Logger.GetString(message) });
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00009660 File Offset: 0x00007860
		public void Log(LogType logType, object message, Object context)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, context, "{0}", new object[] { Logger.GetString(message) });
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000969C File Offset: 0x0000789C
		public void LogError(string tag, object message)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Error);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Error, null, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000096DC File Offset: 0x000078DC
		public void LogException(Exception exception, Object context)
		{
			bool logEnabled = this.logEnabled;
			if (logEnabled)
			{
				this.logHandler.LogException(exception, context);
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00009704 File Offset: 0x00007904
		public void LogFormat(LogType logType, string format, params object[] args)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, null, format, args);
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00009730 File Offset: 0x00007930
		public void LogFormat(LogType logType, Object context, string format, params object[] args)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, context, format, args);
			}
		}
	}
}
