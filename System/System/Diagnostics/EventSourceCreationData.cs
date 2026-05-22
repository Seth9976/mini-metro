using System;

namespace System.Diagnostics
{
	/// <summary>Represents the configuration settings used to create an event log source on the local computer or a remote computer.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001D1 RID: 465
	public class EventSourceCreationData
	{
		// Token: 0x06000AFD RID: 2813 RVA: 0x000358C4 File Offset: 0x00033AC4
		internal EventSourceCreationData(string source, string logName, string machineName)
		{
			this._source = source;
			if (logName == null || logName.Length == 0)
			{
				this._logName = "Application";
			}
			else
			{
				this._logName = logName;
			}
			this._machineName = machineName;
		}

		/// <summary>Gets or sets the number of categories in the category resource file.</summary>
		/// <returns>The number of categories in the category resource file. The default value is zero.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is set to a negative value or to a value larger than <see cref="F:System.UInt16.MaxValue" />. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x000358F9 File Offset: 0x00033AF9
		public int CategoryCount
		{
			get
			{
				return this._categoryCount;
			}
		}

		/// <summary>Gets or sets the path of the resource file that contains category strings for the source.</summary>
		/// <returns>The path of the category resource file. The default is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00035901 File Offset: 0x00033B01
		public string CategoryResourceFile
		{
			get
			{
				return this._categoryResourceFile;
			}
		}

		/// <summary>Gets or sets the name of the event log to which the source writes entries.</summary>
		/// <returns>The name of the event log. This can be Application, System, or a custom log name. The default value is "Application."</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00035909 File Offset: 0x00033B09
		public string LogName
		{
			get
			{
				return this._logName;
			}
		}

		/// <summary>Gets or sets the name of the computer on which to register the event source.</summary>
		/// <returns>The name of the system on which to register the event source. The default is the local computer (".").</returns>
		/// <exception cref="T:System.ArgumentException">The computer name is invalid. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00035911 File Offset: 0x00033B11
		public string MachineName
		{
			get
			{
				return this._machineName;
			}
		}

		/// <summary>Gets or sets the path of the message resource file that contains message formatting strings for the source.</summary>
		/// <returns>The path of the message resource file. The default is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00035919 File Offset: 0x00033B19
		public string MessageResourceFile
		{
			get
			{
				return this._messageResourceFile;
			}
		}

		/// <summary>Gets or sets the path of the resource file that contains message parameter strings for the source.</summary>
		/// <returns>The path of the parameter resource file. The default is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x00035921 File Offset: 0x00033B21
		public string ParameterResourceFile
		{
			get
			{
				return this._parameterResourceFile;
			}
		}

		/// <summary>Gets or sets the name to register with the event log as an event source.</summary>
		/// <returns>The name to register with the event log as a source of entries. The default is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00035929 File Offset: 0x00033B29
		public string Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x04000813 RID: 2067
		private string _source;

		// Token: 0x04000814 RID: 2068
		private string _logName;

		// Token: 0x04000815 RID: 2069
		private string _machineName;

		// Token: 0x04000816 RID: 2070
		private string _messageResourceFile;

		// Token: 0x04000817 RID: 2071
		private string _parameterResourceFile;

		// Token: 0x04000818 RID: 2072
		private string _categoryResourceFile;

		// Token: 0x04000819 RID: 2073
		private int _categoryCount;
	}
}
