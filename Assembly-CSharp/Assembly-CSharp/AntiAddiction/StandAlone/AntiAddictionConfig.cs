using System;

namespace AntiAddiction.StandAlone
{
	// Token: 0x0200038A RID: 906
	public class AntiAddictionConfig
	{
		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x000E4635 File Offset: 0x000E2835
		// (set) Token: 0x0600252A RID: 9514 RVA: 0x000E463D File Offset: 0x000E283D
		public bool useSdkRealName { get; set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x000E4646 File Offset: 0x000E2846
		// (set) Token: 0x0600252C RID: 9516 RVA: 0x000E464E File Offset: 0x000E284E
		public bool useSdkPaymentLimit { get; set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x000E4657 File Offset: 0x000E2857
		// (set) Token: 0x0600252E RID: 9518 RVA: 0x000E465F File Offset: 0x000E285F
		public bool useSdkOnlineTimeLimit { get; set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x000E4668 File Offset: 0x000E2868
		// (set) Token: 0x06002530 RID: 9520 RVA: 0x000E4670 File Offset: 0x000E2870
		public bool showSwitchAccountButton { get; set; }

		// Token: 0x06002531 RID: 9521 RVA: 0x000E4679 File Offset: 0x000E2879
		private AntiAddictionConfig(AntiAddictionConfig.Builder builder)
		{
			this.useSdkRealName = builder.useSdkRealName;
			this.useSdkPaymentLimit = builder.useSdkPaymentLimit;
			this.useSdkOnlineTimeLimit = builder.useSdkOnlineTimeLimit;
			this.showSwitchAccountButton = builder.showSwitchAccountButton;
		}

		// Token: 0x0200038B RID: 907
		public class Builder
		{
			// Token: 0x17000943 RID: 2371
			// (get) Token: 0x06002532 RID: 9522 RVA: 0x000E46B1 File Offset: 0x000E28B1
			// (set) Token: 0x06002533 RID: 9523 RVA: 0x000E46B9 File Offset: 0x000E28B9
			internal bool useSdkRealName { get; set; }

			// Token: 0x17000944 RID: 2372
			// (get) Token: 0x06002534 RID: 9524 RVA: 0x000E46C2 File Offset: 0x000E28C2
			// (set) Token: 0x06002535 RID: 9525 RVA: 0x000E46CA File Offset: 0x000E28CA
			internal bool useSdkPaymentLimit { get; set; }

			// Token: 0x17000945 RID: 2373
			// (get) Token: 0x06002536 RID: 9526 RVA: 0x000E46D3 File Offset: 0x000E28D3
			// (set) Token: 0x06002537 RID: 9527 RVA: 0x000E46DB File Offset: 0x000E28DB
			internal bool useSdkOnlineTimeLimit { get; set; }

			// Token: 0x17000946 RID: 2374
			// (get) Token: 0x06002538 RID: 9528 RVA: 0x000E46E4 File Offset: 0x000E28E4
			// (set) Token: 0x06002539 RID: 9529 RVA: 0x000E46EC File Offset: 0x000E28EC
			internal bool showSwitchAccountButton { get; set; }

			// Token: 0x0600253A RID: 9530 RVA: 0x000E46F5 File Offset: 0x000E28F5
			public AntiAddictionConfig.Builder UseSdkRealName(bool useSdkRealName)
			{
				this.useSdkRealName = useSdkRealName;
				return this;
			}

			// Token: 0x0600253B RID: 9531 RVA: 0x000E46FF File Offset: 0x000E28FF
			public AntiAddictionConfig.Builder UseSdkPaymentLimit(bool useSdkPaymentLimit)
			{
				this.useSdkPaymentLimit = useSdkPaymentLimit;
				return this;
			}

			// Token: 0x0600253C RID: 9532 RVA: 0x000E4709 File Offset: 0x000E2909
			public AntiAddictionConfig.Builder UseSdkOnlineTimeLimit(bool useSdkOnlineTimeLimit)
			{
				this.useSdkOnlineTimeLimit = useSdkOnlineTimeLimit;
				return this;
			}

			// Token: 0x0600253D RID: 9533 RVA: 0x000E4713 File Offset: 0x000E2913
			public AntiAddictionConfig.Builder ShowSwitchAccountButton(bool showSwitchAccountButton)
			{
				this.showSwitchAccountButton = showSwitchAccountButton;
				return this;
			}

			// Token: 0x0600253E RID: 9534 RVA: 0x000E471D File Offset: 0x000E291D
			public AntiAddictionConfig Build()
			{
				return new AntiAddictionConfig(this);
			}
		}
	}
}
