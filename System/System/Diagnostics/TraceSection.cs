using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020001AF RID: 431
	internal class TraceSection : ConfigurationElement
	{
		// Token: 0x06000A29 RID: 2601 RVA: 0x00031D40 File Offset: 0x0002FF40
		static TraceSection()
		{
			TraceSection._properties.Add(TraceSection._propListeners);
			TraceSection._properties.Add(TraceSection._propAutoFlush);
			TraceSection._properties.Add(TraceSection._propIndentSize);
			TraceSection._properties.Add(TraceSection._propUseGlobalLock);
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00031E12 File Offset: 0x00030012
		[ConfigurationProperty("autoflush", DefaultValue = false)]
		public bool AutoFlush
		{
			get
			{
				return (bool)base[TraceSection._propAutoFlush];
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00031E24 File Offset: 0x00030024
		[ConfigurationProperty("indentsize", DefaultValue = 4)]
		public int IndentSize
		{
			get
			{
				return (int)base[TraceSection._propIndentSize];
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00031E36 File Offset: 0x00030036
		[ConfigurationProperty("listeners")]
		public ListenerElementsCollection Listeners
		{
			get
			{
				return (ListenerElementsCollection)base[TraceSection._propListeners];
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00031E48 File Offset: 0x00030048
		[ConfigurationProperty("useGlobalLock", DefaultValue = true)]
		public bool UseGlobalLock
		{
			get
			{
				return (bool)base[TraceSection._propUseGlobalLock];
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00031E5A File Offset: 0x0003005A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TraceSection._properties;
			}
		}

		// Token: 0x04000779 RID: 1913
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400077A RID: 1914
		private static readonly ConfigurationProperty _propListeners = new ConfigurationProperty("listeners", typeof(ListenerElementsCollection), new ListenerElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x0400077B RID: 1915
		private static readonly ConfigurationProperty _propAutoFlush = new ConfigurationProperty("autoflush", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400077C RID: 1916
		private static readonly ConfigurationProperty _propIndentSize = new ConfigurationProperty("indentsize", typeof(int), 4, ConfigurationPropertyOptions.None);

		// Token: 0x0400077D RID: 1917
		private static readonly ConfigurationProperty _propUseGlobalLock = new ConfigurationProperty("useGlobalLock", typeof(bool), true, ConfigurationPropertyOptions.None);
	}
}
