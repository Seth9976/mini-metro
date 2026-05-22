using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.Diagnostics
{
	/// <summary>Specifies a set of values that are used when you start a process.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001BD RID: 445
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[StructLayout(0)]
	public sealed class ProcessStartInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ProcessStartInfo" /> class without specifying a file name with which to start the process.</summary>
		// Token: 0x06000A7E RID: 2686 RVA: 0x00033E14 File Offset: 0x00032014
		public ProcessStartInfo()
		{
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00033E23 File Offset: 0x00032023
		internal ProcessStartInfo(Process parent)
		{
			this.weakParentProcess = new WeakReference(parent);
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00033E3E File Offset: 0x0003203E
		public Collection<string> ArgumentList
		{
			get
			{
				if (this._argumentList == null)
				{
					this._argumentList = new Collection<string>();
				}
				return this._argumentList;
			}
		}

		/// <summary>Gets or sets the verb to use when opening the application or document specified by the <see cref="P:System.Diagnostics.ProcessStartInfo.FileName" /> property.</summary>
		/// <returns>The action to take with the file that the process opens. The default is an empty string (""), which signifies no action.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001F1 RID: 497
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00033E59 File Offset: 0x00032059
		[DefaultValue("")]
		[MonitoringDescription("The verb to apply to the document specified by the FileName property.")]
		[TypeConverter("System.Diagnostics.Design.VerbConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string Verb
		{
			set
			{
				this.verb = value;
			}
		}

		/// <summary>Gets or sets the set of command-line arguments to use when starting the application.</summary>
		/// <returns>File type–specific arguments that the system can associate with the application specified in the <see cref="P:System.Diagnostics.ProcessStartInfo.FileName" /> property. The default is an empty string (""). On Windows Vista and earlier versions of the Windows operating system, the length of the arguments added to the length of the full path to the process must be less than 2080. On Windows 7 and later versions, the length must be less than 32699.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00033E62 File Offset: 0x00032062
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x00033E78 File Offset: 0x00032078
		[SettingsBindable(true)]
		[MonitoringDescription("Command line arguments that will be passed to the application specified by the FileName property.")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string Arguments
		{
			get
			{
				if (this.arguments == null)
				{
					return string.Empty;
				}
				return this.arguments;
			}
			set
			{
				this.arguments = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to start the process in a new window.</summary>
		/// <returns>true if the process should be started without creating a new window to contain it; otherwise, false. The default is false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001F3 RID: 499
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00033E81 File Offset: 0x00032081
		[DefaultValue(false)]
		[MonitoringDescription("Whether to start the process without creating a new window to contain it.")]
		[NotifyParentProperty(true)]
		public bool CreateNoWindow
		{
			set
			{
				this.createNoWindow = value;
			}
		}

		/// <summary>Gets search paths for files, directories for temporary files, application-specific options, and other similar information.</summary>
		/// <returns>A string dictionary that provides environment variables that apply to this process and child processes. The default is null.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00033E8C File Offset: 0x0003208C
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
		[MonitoringDescription("Set of environment variables that apply to this process and child processes.")]
		[Editor("System.Diagnostics.Design.StringDictionaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public StringDictionary EnvironmentVariables
		{
			get
			{
				if (this.environmentVariables == null)
				{
					this.environmentVariables = new CaseSensitiveStringDictionary();
					if (this.weakParentProcess == null || !this.weakParentProcess.IsAlive || ((Component)this.weakParentProcess.Target).Site == null || !((Component)this.weakParentProcess.Target).Site.DesignMode)
					{
						foreach (object obj in Environment.GetEnvironmentVariables())
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							this.environmentVariables.Add((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
						}
					}
				}
				return this.environmentVariables;
			}
		}

		/// <summary>Gets or sets a value indicating whether the input for an application is read from the <see cref="P:System.Diagnostics.Process.StandardInput" /> stream.</summary>
		/// <returns>true if input should be read from <see cref="P:System.Diagnostics.Process.StandardInput" />; otherwise, false. The default is false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00033F64 File Offset: 0x00032164
		[MonitoringDescription("Whether the process command input is read from the Process instance's StandardInput member.")]
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		public bool RedirectStandardInput
		{
			get
			{
				return this.redirectStandardInput;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the output of an application is written to the <see cref="P:System.Diagnostics.Process.StandardOutput" /> stream.</summary>
		/// <returns>true if output should be written to <see cref="P:System.Diagnostics.Process.StandardOutput" />; otherwise, false. The default is false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00033F6C File Offset: 0x0003216C
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x00033F74 File Offset: 0x00032174
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		[MonitoringDescription("Whether the process output is written to the Process instance's StandardOutput member.")]
		public bool RedirectStandardOutput
		{
			get
			{
				return this.redirectStandardOutput;
			}
			set
			{
				this.redirectStandardOutput = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the error output of an application is written to the <see cref="P:System.Diagnostics.Process.StandardError" /> stream.</summary>
		/// <returns>true if error output should be written to <see cref="P:System.Diagnostics.Process.StandardError" />; otherwise, false. The default is false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00033F7D File Offset: 0x0003217D
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00033F85 File Offset: 0x00032185
		[DefaultValue(false)]
		[MonitoringDescription("Whether the process's error output is written to the Process instance's StandardError member.")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardError
		{
			get
			{
				return this.redirectStandardError;
			}
			set
			{
				this.redirectStandardError = value;
			}
		}

		/// <summary>Gets or sets the preferred encoding for error output.</summary>
		/// <returns>An object that represents the preferred encoding for error output. The default is null.</returns>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00033F8E File Offset: 0x0003218E
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x00033F96 File Offset: 0x00032196
		public Encoding StandardErrorEncoding
		{
			get
			{
				return this.standardErrorEncoding;
			}
			set
			{
				this.standardErrorEncoding = value;
			}
		}

		/// <summary>Gets or sets the preferred encoding for standard output.</summary>
		/// <returns>An object that represents the preferred encoding for standard output. The default is null.</returns>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00033F9F File Offset: 0x0003219F
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00033FA7 File Offset: 0x000321A7
		public Encoding StandardOutputEncoding
		{
			get
			{
				return this.standardOutputEncoding;
			}
			set
			{
				this.standardOutputEncoding = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the operating system shell to start the process.</summary>
		/// <returns>true if the shell should be used when starting the process; false if the process should be created directly from the executable file. The default is true.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00033FB0 File Offset: 0x000321B0
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00033FB8 File Offset: 0x000321B8
		[NotifyParentProperty(true)]
		[MonitoringDescription("Whether to use the operating system shell to start the process.")]
		[DefaultValue(true)]
		public bool UseShellExecute
		{
			get
			{
				return this.useShellExecute;
			}
			set
			{
				this.useShellExecute = value;
			}
		}

		/// <summary>Gets or sets the user name to be used when starting the process.</summary>
		/// <returns>The user name to use when starting the process.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00033FC1 File Offset: 0x000321C1
		[NotifyParentProperty(true)]
		public string UserName
		{
			get
			{
				if (this.userName == null)
				{
					return string.Empty;
				}
				return this.userName;
			}
		}

		/// <summary>Gets or sets a secure string that contains the user password to use when starting the process.</summary>
		/// <returns>The user password to use when starting the process.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00033FD7 File Offset: 0x000321D7
		public SecureString Password
		{
			get
			{
				return this.password;
			}
		}

		/// <summary>Gets or sets a value that identifies the domain to use when starting the process. </summary>
		/// <returns>The Active Directory domain to use when starting the process. The domain property is primarily of interest to users within enterprise environments that use Active Directory.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00033FDF File Offset: 0x000321DF
		[NotifyParentProperty(true)]
		public string Domain
		{
			get
			{
				if (this.domain == null)
				{
					return string.Empty;
				}
				return this.domain;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the Windows user profile is to be loaded from the registry. </summary>
		/// <returns>true if the Windows user profile should be loaded; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00033FF5 File Offset: 0x000321F5
		[NotifyParentProperty(true)]
		public bool LoadUserProfile
		{
			get
			{
				return this.loadUserProfile;
			}
		}

		/// <summary>Gets or sets the application or document to start.</summary>
		/// <returns>The name of the application to start, or the name of a document of a file type that is associated with an application and that has a default open action available to it. The default is an empty string ("").</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00033FFD File Offset: 0x000321FD
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x00034013 File Offset: 0x00032213
		[DefaultValue("")]
		[Editor("System.Diagnostics.Design.StartFileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[MonitoringDescription("The name of the application, document or URL to start.")]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		[SettingsBindable(true)]
		public string FileName
		{
			get
			{
				if (this.fileName == null)
				{
					return string.Empty;
				}
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		/// <summary>When the <see cref="P:System.Diagnostics.ProcessStartInfo.UseShellExecute" /> property is false, gets or sets the working directory for the process to be started. When <see cref="P:System.Diagnostics.ProcessStartInfo.UseShellExecute" /> is true, gets or sets the directory that contains the process to be started.</summary>
		/// <returns>When <see cref="P:System.Diagnostics.ProcessStartInfo.UseShellExecute" /> is true, the fully qualified name of the directory that contains the process to be started. When the <see cref="P:System.Diagnostics.ProcessStartInfo.UseShellExecute" /> property is false, the working directory for the process to be started. The default is an empty string ("").</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0003401C File Offset: 0x0003221C
		[Editor("System.Diagnostics.Design.WorkingDirectoryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue("")]
		[MonitoringDescription("The initial working directory for the process.")]
		[SettingsBindable(true)]
		public string WorkingDirectory
		{
			get
			{
				if (this.directory == null)
				{
					return string.Empty;
				}
				return this.directory;
			}
		}

		/// <summary>Gets or sets the window state to use when the process is started.</summary>
		/// <returns>One of the enumeration values that indicates whether the process is started in a window that is maximized, minimized, normal (neither maximized nor minimized), or not visible. The default is Normal.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The window style is not one of the <see cref="T:System.Diagnostics.ProcessWindowStyle" /> enumeration members. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000201 RID: 513
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x00034032 File Offset: 0x00032232
		[MonitoringDescription("How the main window should be created when the process starts.")]
		[NotifyParentProperty(true)]
		[DefaultValue(ProcessWindowStyle.Normal)]
		public ProcessWindowStyle WindowStyle
		{
			set
			{
				if (!Enum.IsDefined(typeof(ProcessWindowStyle), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ProcessWindowStyle));
				}
				this.windowStyle = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00034068 File Offset: 0x00032268
		internal bool HaveEnvVars
		{
			get
			{
				return this.environmentVariables != null;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00034073 File Offset: 0x00032273
		public Encoding StandardInputEncoding { get; }

		// Token: 0x040007CE RID: 1998
		private string fileName;

		// Token: 0x040007CF RID: 1999
		private string arguments;

		// Token: 0x040007D0 RID: 2000
		private string directory;

		// Token: 0x040007D1 RID: 2001
		private string verb;

		// Token: 0x040007D2 RID: 2002
		private ProcessWindowStyle windowStyle;

		// Token: 0x040007D3 RID: 2003
		private bool errorDialog;

		// Token: 0x040007D4 RID: 2004
		private IntPtr errorDialogParentHandle;

		// Token: 0x040007D5 RID: 2005
		private bool useShellExecute = true;

		// Token: 0x040007D6 RID: 2006
		private string userName;

		// Token: 0x040007D7 RID: 2007
		private string domain;

		// Token: 0x040007D8 RID: 2008
		private SecureString password;

		// Token: 0x040007D9 RID: 2009
		private string passwordInClearText;

		// Token: 0x040007DA RID: 2010
		private bool loadUserProfile;

		// Token: 0x040007DB RID: 2011
		private bool redirectStandardInput;

		// Token: 0x040007DC RID: 2012
		private bool redirectStandardOutput;

		// Token: 0x040007DD RID: 2013
		private bool redirectStandardError;

		// Token: 0x040007DE RID: 2014
		private Encoding standardOutputEncoding;

		// Token: 0x040007DF RID: 2015
		private Encoding standardErrorEncoding;

		// Token: 0x040007E0 RID: 2016
		private bool createNoWindow;

		// Token: 0x040007E1 RID: 2017
		private WeakReference weakParentProcess;

		// Token: 0x040007E2 RID: 2018
		internal StringDictionary environmentVariables;

		// Token: 0x040007E3 RID: 2019
		private static readonly string[] empty = new string[0];

		// Token: 0x040007E4 RID: 2020
		private Collection<string> _argumentList;

		// Token: 0x040007E5 RID: 2021
		private IDictionary<string, string> environment;
	}
}
