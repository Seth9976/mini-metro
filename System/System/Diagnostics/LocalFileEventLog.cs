using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020001D3 RID: 467
	internal class LocalFileEventLog : EventLogImpl
	{
		// Token: 0x06000B0D RID: 2829 RVA: 0x00035C60 File Offset: 0x00033E60
		public LocalFileEventLog(EventLog coreEventLog)
			: base(coreEventLog)
		{
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0000306C File Offset: 0x0000126C
		public override void BeginInit()
		{
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00035C69 File Offset: 0x00033E69
		public override void Close()
		{
			if (this.file_watcher != null)
			{
				this.file_watcher.EnableRaisingEvents = false;
				this.file_watcher = null;
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00035C88 File Offset: 0x00033E88
		public override void CreateEventSource(EventSourceCreationData sourceData)
		{
			string text = this.FindLogStore(sourceData.LogName);
			if (!Directory.Exists(text))
			{
				base.ValidateCustomerLogName(sourceData.LogName, sourceData.MachineName);
				Directory.CreateDirectory(text);
				Directory.CreateDirectory(Path.Combine(text, sourceData.LogName));
				if (this.RunningOnUnix)
				{
					LocalFileEventLog.ModifyAccessPermissions(text, "777");
					LocalFileEventLog.ModifyAccessPermissions(text, "+t");
				}
			}
			Directory.CreateDirectory(Path.Combine(text, sourceData.Source));
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00035D05 File Offset: 0x00033F05
		public override void Dispose(bool disposing)
		{
			this.Close();
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00035D0D File Offset: 0x00033F0D
		public override void DisableNotification()
		{
			if (this.file_watcher == null)
			{
				return;
			}
			this.file_watcher.EnableRaisingEvents = false;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00035D24 File Offset: 0x00033F24
		public override void EnableNotification()
		{
			if (this.file_watcher == null)
			{
				string text = this.FindLogStore(base.CoreEventLog.Log);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				this.file_watcher = new FileSystemWatcher();
				this.file_watcher.Path = text;
				this.file_watcher.Created += delegate(object o, FileSystemEventArgs e)
				{
					LocalFileEventLog localFileEventLog = this;
					lock (localFileEventLog)
					{
						if (this._notifying)
						{
							return;
						}
						this._notifying = true;
					}
					Thread.Sleep(100);
					try
					{
						while (this.GetLatestIndex() > this.last_notification_index)
						{
							try
							{
								EventLog coreEventLog = base.CoreEventLog;
								int num = this.last_notification_index;
								this.last_notification_index = num + 1;
								coreEventLog.OnEntryWritten(this.GetEntry(num));
							}
							catch (Exception)
							{
							}
						}
					}
					finally
					{
						localFileEventLog = this;
						lock (localFileEventLog)
						{
							this._notifying = false;
						}
					}
				};
			}
			this.last_notification_index = this.GetLatestIndex();
			this.file_watcher.EnableRaisingEvents = true;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0000306C File Offset: 0x0000126C
		public override void EndInit()
		{
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00035DA0 File Offset: 0x00033FA0
		public override bool Exists(string logName, string machineName)
		{
			return Directory.Exists(this.FindLogStore(logName));
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00035DAE File Offset: 0x00033FAE
		[MonoTODO("Use MessageTable from PE for lookup")]
		protected override string FormatMessage(string source, uint eventID, string[] replacementStrings)
		{
			return string.Join(", ", replacementStrings);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00035DBC File Offset: 0x00033FBC
		protected override int GetEntryCount()
		{
			string text = this.FindLogStore(base.CoreEventLog.Log);
			if (!Directory.Exists(text))
			{
				return 0;
			}
			return Directory.GetFiles(text, "*.log").Length;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00035DF4 File Offset: 0x00033FF4
		protected override EventLogEntry GetEntry(int index)
		{
			string text = Path.Combine(this.FindLogStore(base.CoreEventLog.Log), (index + 1).ToString(CultureInfo.InvariantCulture) + ".log");
			EventLogEntry eventLogEntry;
			using (TextReader textReader = File.OpenText(text))
			{
				int num = int.Parse(Path.GetFileNameWithoutExtension(text), CultureInfo.InvariantCulture);
				uint num2 = uint.Parse(textReader.ReadLine().Substring(12), CultureInfo.InvariantCulture);
				EventLogEntryType eventLogEntryType = (EventLogEntryType)Enum.Parse(typeof(EventLogEntryType), textReader.ReadLine().Substring(11));
				string text2 = textReader.ReadLine().Substring(8);
				string text3 = textReader.ReadLine().Substring(10);
				short num3 = short.Parse(text3, CultureInfo.InvariantCulture);
				string text4 = "(" + text3 + ")";
				DateTime dateTime = DateTime.ParseExact(textReader.ReadLine().Substring(15), "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
				DateTime lastWriteTime = File.GetLastWriteTime(text);
				int num4 = int.Parse(textReader.ReadLine().Substring(20));
				List<string> list = new List<string>();
				StringBuilder stringBuilder = new StringBuilder();
				while (list.Count < num4)
				{
					char c = (char)textReader.Read();
					if (c == '\0')
					{
						list.Add(stringBuilder.ToString());
						stringBuilder.Length = 0;
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				string[] array = list.ToArray();
				string text5 = this.FormatMessage(text2, num2, array);
				int eventID = EventLog.GetEventID((long)((ulong)num2));
				byte[] array2 = Convert.FromBase64String(textReader.ReadToEnd());
				eventLogEntry = new EventLogEntry(text4, num3, num, eventID, text2, text5, null, Environment.MachineName, eventLogEntryType, dateTime, lastWriteTime, array2, array, (long)((ulong)num2));
			}
			return eventLogEntry;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00035FC8 File Offset: 0x000341C8
		protected override string[] GetLogNames(string machineName)
		{
			if (!Directory.Exists(this.EventLogStore))
			{
				return new string[0];
			}
			string[] directories = Directory.GetDirectories(this.EventLogStore, "*");
			string[] array = new string[directories.Length];
			for (int i = 0; i < directories.Length; i++)
			{
				array[i] = Path.GetFileName(directories[i]);
			}
			return array;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00036020 File Offset: 0x00034220
		public override string LogNameFromSourceName(string source, string machineName)
		{
			if (!Directory.Exists(this.EventLogStore))
			{
				return string.Empty;
			}
			string text = this.FindSourceDirectory(source);
			if (text == null)
			{
				return string.Empty;
			}
			return new DirectoryInfo(text).Parent.Name;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00036061 File Offset: 0x00034261
		public override bool SourceExists(string source, string machineName)
		{
			return Directory.Exists(this.EventLogStore) && this.FindSourceDirectory(source) != null;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0003607C File Offset: 0x0003427C
		public override void WriteEntry(string[] replacementStrings, EventLogEntryType type, uint instanceID, short category, byte[] rawData)
		{
			object obj = LocalFileEventLog.lockObject;
			lock (obj)
			{
				string text = Path.Combine(this.FindLogStore(base.CoreEventLog.Log), (this.GetLatestIndex() + 1).ToString(CultureInfo.InvariantCulture) + ".log");
				try
				{
					using (TextWriter textWriter = File.CreateText(text))
					{
						textWriter.WriteLine("InstanceID: {0}", instanceID.ToString(CultureInfo.InvariantCulture));
						textWriter.WriteLine("EntryType: {0}", (int)type);
						textWriter.WriteLine("Source: {0}", base.CoreEventLog.Source);
						textWriter.WriteLine("Category: {0}", category.ToString(CultureInfo.InvariantCulture));
						textWriter.WriteLine("TimeGenerated: {0}", DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture));
						textWriter.WriteLine("ReplacementStrings: {0}", replacementStrings.Length.ToString(CultureInfo.InvariantCulture));
						StringBuilder stringBuilder = new StringBuilder();
						foreach (string text2 in replacementStrings)
						{
							stringBuilder.Append(text2);
							stringBuilder.Append('\0');
						}
						textWriter.Write(stringBuilder.ToString());
						textWriter.Write(Convert.ToBase64String(rawData));
					}
				}
				catch (IOException)
				{
					File.Delete(text);
				}
			}
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00036230 File Offset: 0x00034430
		private string FindSourceDirectory(string source)
		{
			string text = null;
			string[] directories = Directory.GetDirectories(this.EventLogStore, "*");
			for (int i = 0; i < directories.Length; i++)
			{
				string[] directories2 = Directory.GetDirectories(directories[i], "*");
				for (int j = 0; j < directories2.Length; j++)
				{
					if (string.Compare(Path.GetFileName(directories2[j]), source, true, CultureInfo.InvariantCulture) == 0)
					{
						text = directories2[j];
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x000362A0 File Offset: 0x000344A0
		private bool RunningOnUnix
		{
			get
			{
				int platform = (int)Environment.OSVersion.Platform;
				return platform == 4 || platform == 128 || platform == 6;
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000362CC File Offset: 0x000344CC
		private string FindLogStore(string logName)
		{
			if (!Directory.Exists(this.EventLogStore))
			{
				return Path.Combine(this.EventLogStore, logName);
			}
			string[] directories = Directory.GetDirectories(this.EventLogStore, "*");
			for (int i = 0; i < directories.Length; i++)
			{
				if (string.Compare(Path.GetFileName(directories[i]), logName, true, CultureInfo.InvariantCulture) == 0)
				{
					return directories[i];
				}
			}
			return Path.Combine(this.EventLogStore, logName);
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00036338 File Offset: 0x00034538
		private string EventLogStore
		{
			get
			{
				string environmentVariable = Environment.GetEnvironmentVariable("MONO_EVENTLOG_TYPE");
				if (environmentVariable != null && environmentVariable.Length > "local".Length + 1)
				{
					return environmentVariable.Substring("local".Length + 1);
				}
				if (this.RunningOnUnix)
				{
					return "/var/lib/mono/eventlog";
				}
				return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "mono\\eventlog");
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0003639C File Offset: 0x0003459C
		private int GetLatestIndex()
		{
			int num = 0;
			string[] files = Directory.GetFiles(this.FindLogStore(base.CoreEventLog.Log), "*.log");
			for (int i = 0; i < files.Length; i++)
			{
				try
				{
					int num2 = int.Parse(Path.GetFileNameWithoutExtension(files[i]), CultureInfo.InvariantCulture);
					if (num2 > num)
					{
						num = num2;
					}
				}
				catch
				{
				}
			}
			return num;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00036408 File Offset: 0x00034608
		private static void ModifyAccessPermissions(string path, string permissions)
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = "chmod";
			processStartInfo.RedirectStandardOutput = true;
			processStartInfo.RedirectStandardError = true;
			processStartInfo.UseShellExecute = false;
			processStartInfo.Arguments = string.Format("{0} \"{1}\"", permissions, path);
			Process process = null;
			try
			{
				process = Process.Start(processStartInfo);
			}
			catch (Exception ex)
			{
				throw new SecurityException("Access permissions could not be modified.", ex);
			}
			process.WaitForExit();
			if (process.ExitCode != 0)
			{
				process.Close();
				throw new SecurityException("Access permissions could not be modified.");
			}
			process.Close();
		}

		// Token: 0x04000835 RID: 2101
		private static readonly object lockObject = new object();

		// Token: 0x04000836 RID: 2102
		private FileSystemWatcher file_watcher;

		// Token: 0x04000837 RID: 2103
		private int last_notification_index;

		// Token: 0x04000838 RID: 2104
		private bool _notifying;
	}
}
