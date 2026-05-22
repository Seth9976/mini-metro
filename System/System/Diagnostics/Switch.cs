using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Threading;

namespace System.Diagnostics
{
	/// <summary>Provides an abstract base class to create new debugging and tracing switches.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001A3 RID: 419
	public abstract class Switch
	{
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00030EF8 File Offset: 0x0002F0F8
		private object IntializedLock
		{
			get
			{
				if (this.m_intializedLock == null)
				{
					object obj = new object();
					Interlocked.CompareExchange<object>(ref this.m_intializedLock, obj, null);
				}
				return this.m_intializedLock;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Switch" /> class.</summary>
		/// <param name="displayName">The name of the switch. </param>
		/// <param name="description">The description for the switch. </param>
		// Token: 0x060009DB RID: 2523 RVA: 0x00030F27 File Offset: 0x0002F127
		protected Switch(string displayName, string description)
			: this(displayName, description, "0")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Switch" /> class, specifying the display name, description, and default value for the switch. </summary>
		/// <param name="displayName">The name of the switch. </param>
		/// <param name="description">The description of the switch. </param>
		/// <param name="defaultSwitchValue">The default value for the switch.</param>
		// Token: 0x060009DC RID: 2524 RVA: 0x00030F38 File Offset: 0x0002F138
		protected Switch(string displayName, string description, string defaultSwitchValue)
		{
			if (displayName == null)
			{
				displayName = string.Empty;
			}
			this.displayName = displayName;
			this.description = description;
			List<WeakReference> list = Switch.switches;
			lock (list)
			{
				Switch._pruneCachedSwitches();
				Switch.switches.Add(new WeakReference(this));
			}
			this.defaultValue = defaultSwitchValue;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00030FB8 File Offset: 0x0002F1B8
		private static void _pruneCachedSwitches()
		{
			List<WeakReference> list = Switch.switches;
			lock (list)
			{
				if (Switch.s_LastCollectionCount != GC.CollectionCount(2))
				{
					List<WeakReference> list2 = new List<WeakReference>(Switch.switches.Count);
					for (int i = 0; i < Switch.switches.Count; i++)
					{
						if ((Switch)Switch.switches[i].Target != null)
						{
							list2.Add(Switch.switches[i]);
						}
					}
					if (list2.Count < Switch.switches.Count)
					{
						Switch.switches.Clear();
						Switch.switches.AddRange(list2);
						Switch.switches.TrimExcess();
					}
					Switch.s_LastCollectionCount = GC.CollectionCount(2);
				}
			}
		}

		/// <summary>Gets a name used to identify the switch.</summary>
		/// <returns>The name used to identify the switch. The default value is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0003108C File Offset: 0x0002F28C
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
		}

		/// <summary>Gets or sets the current setting for this switch.</summary>
		/// <returns>The current setting for this switch. The default is zero.</returns>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00031094 File Offset: 0x0002F294
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x000310B4 File Offset: 0x0002F2B4
		protected int SwitchSetting
		{
			get
			{
				if (!this.initialized && this.InitializeWithStatus())
				{
					this.OnSwitchSettingChanged();
				}
				return this.switchSetting;
			}
			set
			{
				bool flag = false;
				object intializedLock = this.IntializedLock;
				lock (intializedLock)
				{
					this.initialized = true;
					if (this.switchSetting != value)
					{
						this.switchSetting = value;
						flag = true;
					}
				}
				if (flag)
				{
					this.OnSwitchSettingChanged();
				}
			}
		}

		/// <summary>Gets or sets the value of the switch.</summary>
		/// <returns>A string representing the value of the switch.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The value is null.-or-The value does not consist solely of an optional negative sign followed by a sequence of digits ranging from 0 to 9.-or-The value represents a number less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00031114 File Offset: 0x0002F314
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x00031124 File Offset: 0x0002F324
		protected string Value
		{
			get
			{
				this.Initialize();
				return this.switchValueString;
			}
			set
			{
				this.Initialize();
				this.switchValueString = value;
				try
				{
					this.OnValueChanged();
				}
				catch (ArgumentException ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("The config value for Switch '{0}' was invalid.", new object[] { this.DisplayName }), ex);
				}
				catch (FormatException ex2)
				{
					throw new ConfigurationErrorsException(SR.GetString("The config value for Switch '{0}' was invalid.", new object[] { this.DisplayName }), ex2);
				}
				catch (OverflowException ex3)
				{
					throw new ConfigurationErrorsException(SR.GetString("The config value for Switch '{0}' was invalid.", new object[] { this.DisplayName }), ex3);
				}
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000311D4 File Offset: 0x0002F3D4
		private void Initialize()
		{
			this.InitializeWithStatus();
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000311E0 File Offset: 0x0002F3E0
		private bool InitializeWithStatus()
		{
			if (!this.initialized)
			{
				object intializedLock = this.IntializedLock;
				lock (intializedLock)
				{
					if (this.initialized || this.initializing)
					{
						return false;
					}
					this.initializing = true;
					if (this.switchSettings == null && !this.InitializeConfigSettings())
					{
						this.initialized = true;
						this.initializing = false;
						return false;
					}
					if (this.switchSettings != null)
					{
						SwitchElement switchElement = this.switchSettings[this.displayName];
						if (switchElement != null)
						{
							string value = switchElement.Value;
							if (value != null)
							{
								this.Value = value;
							}
							else
							{
								this.Value = this.defaultValue;
							}
							try
							{
								TraceUtils.VerifyAttributes(switchElement.Attributes, this.GetSupportedAttributes(), this);
							}
							catch (ConfigurationException)
							{
								this.initialized = false;
								this.initializing = false;
								throw;
							}
							this.attributes = new StringDictionary();
							this.attributes.ReplaceHashtable(switchElement.Attributes);
						}
						else
						{
							this.switchValueString = this.defaultValue;
							this.OnValueChanged();
						}
					}
					else
					{
						this.switchValueString = this.defaultValue;
						this.OnValueChanged();
					}
					this.initialized = true;
					this.initializing = false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00031358 File Offset: 0x0002F558
		private bool InitializeConfigSettings()
		{
			if (this.switchSettings != null)
			{
				return true;
			}
			if (!DiagnosticsConfiguration.CanInitialize())
			{
				return false;
			}
			this.switchSettings = DiagnosticsConfiguration.SwitchSettings;
			return true;
		}

		/// <summary>Gets the custom attributes supported by the switch.</summary>
		/// <returns>A string array that contains the names of the custom attributes supported by the switch, or null if there no custom attributes are supported.</returns>
		// Token: 0x060009E6 RID: 2534 RVA: 0x00002882 File Offset: 0x00000A82
		protected internal virtual string[] GetSupportedAttributes()
		{
			return null;
		}

		/// <summary>Invoked when the <see cref="P:System.Diagnostics.Switch.SwitchSetting" /> property is changed.</summary>
		// Token: 0x060009E7 RID: 2535 RVA: 0x0000306C File Offset: 0x0000126C
		protected virtual void OnSwitchSettingChanged()
		{
		}

		/// <summary>Invoked when the <see cref="P:System.Diagnostics.Switch.Value" /> property is changed.</summary>
		// Token: 0x060009E8 RID: 2536 RVA: 0x00031379 File Offset: 0x0002F579
		protected virtual void OnValueChanged()
		{
			this.SwitchSetting = int.Parse(this.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x04000740 RID: 1856
		private SwitchElementsCollection switchSettings;

		// Token: 0x04000741 RID: 1857
		private readonly string description;

		// Token: 0x04000742 RID: 1858
		private readonly string displayName;

		// Token: 0x04000743 RID: 1859
		private int switchSetting;

		// Token: 0x04000744 RID: 1860
		private volatile bool initialized;

		// Token: 0x04000745 RID: 1861
		private bool initializing;

		// Token: 0x04000746 RID: 1862
		private volatile string switchValueString = string.Empty;

		// Token: 0x04000747 RID: 1863
		private StringDictionary attributes;

		// Token: 0x04000748 RID: 1864
		private string defaultValue;

		// Token: 0x04000749 RID: 1865
		private object m_intializedLock;

		// Token: 0x0400074A RID: 1866
		private static List<WeakReference> switches = new List<WeakReference>();

		// Token: 0x0400074B RID: 1867
		private static int s_LastCollectionCount;
	}
}
