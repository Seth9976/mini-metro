using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the performance counter element in the System.Net configuration file that determines whether networking performance counters are enabled. This class cannot be inherited.</summary>
	// Token: 0x020005A0 RID: 1440
	public sealed class PerformanceCountersElement : ConfigurationElement
	{
		// Token: 0x06002654 RID: 9812 RVA: 0x00098A11 File Offset: 0x00096C11
		static PerformanceCountersElement()
		{
			PerformanceCountersElement.properties.Add(PerformanceCountersElement.enabledProp);
		}

		/// <summary>Gets or sets whether performance counters are enabled.</summary>
		/// <returns>true if performance counters are enabled; otherwise, false.</returns>
		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x00098A4B File Offset: 0x00096C4B
		// (set) Token: 0x06002656 RID: 9814 RVA: 0x00098A5D File Offset: 0x00096C5D
		[ConfigurationProperty("enabled", DefaultValue = "False")]
		public bool Enabled
		{
			get
			{
				return (bool)base[PerformanceCountersElement.enabledProp];
			}
			set
			{
				base[PerformanceCountersElement.enabledProp] = value;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x00098A70 File Offset: 0x00096C70
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PerformanceCountersElement.properties;
			}
		}

		// Token: 0x040018B9 RID: 6329
		private static ConfigurationProperty enabledProp = new ConfigurationProperty("enabled", typeof(bool), false);

		// Token: 0x040018BA RID: 6330
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
