using System;

namespace UnityEngine.Yoga
{
	// Token: 0x02000007 RID: 7
	internal class YogaConfig
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000207C File Offset: 0x0000027C
		private YogaConfig(IntPtr ygConfig)
		{
			this._ygConfig = ygConfig;
			bool flag = this._ygConfig == IntPtr.Zero;
			if (flag)
			{
				throw new InvalidOperationException("Failed to allocate native memory");
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020B8 File Offset: 0x000002B8
		public YogaConfig()
			: this(Native.YGConfigNew())
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020C8 File Offset: 0x000002C8
		protected override void Finalize()
		{
			try
			{
				bool flag = this.Handle != YogaConfig.Default.Handle;
				if (flag)
				{
					Native.YGConfigFree(this.Handle);
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002118 File Offset: 0x00000318
		internal IntPtr Handle
		{
			get
			{
				return this._ygConfig;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002130 File Offset: 0x00000330
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000214D File Offset: 0x0000034D
		public bool UseWebDefaults
		{
			get
			{
				return Native.YGConfigGetUseWebDefaults(this._ygConfig);
			}
			set
			{
				Native.YGConfigSetUseWebDefaults(this._ygConfig, value);
			}
		}

		// Token: 0x17000003 RID: 3
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000215D File Offset: 0x0000035D
		public float PointScaleFactor
		{
			set
			{
				Native.YGConfigSetPointScaleFactor(this._ygConfig, value);
			}
		}

		// Token: 0x0400000A RID: 10
		internal static readonly YogaConfig Default = new YogaConfig(Native.YGConfigGetDefault());

		// Token: 0x0400000B RID: 11
		private IntPtr _ygConfig;

		// Token: 0x0400000C RID: 12
		private Logger _logger;
	}
}
