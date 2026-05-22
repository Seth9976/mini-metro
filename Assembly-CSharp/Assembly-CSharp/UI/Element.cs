using System;

namespace UI
{
	// Token: 0x020003AC RID: 940
	public class Element : FContainer
	{
		// Token: 0x060026B6 RID: 9910 RVA: 0x000ED434 File Offset: 0x000EB634
		public Element()
		{
			this.AudioProfile = UIAudioProfile.Generic;
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleThemeChanged(Theme theme)
		{
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x000ED443 File Offset: 0x000EB643
		// (set) Token: 0x060026B9 RID: 9913 RVA: 0x000ED44B File Offset: 0x000EB64B
		public bool IsLocked
		{
			get
			{
				return this.isLocked;
			}
			set
			{
				this.isLocked = value;
				this.HandleLockChanged();
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x000ED45A File Offset: 0x000EB65A
		// (set) Token: 0x060026BB RID: 9915 RVA: 0x000ED462 File Offset: 0x000EB662
		public bool IsAudioSuppressed { get; set; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x000ED46B File Offset: 0x000EB66B
		// (set) Token: 0x060026BD RID: 9917 RVA: 0x000ED47D File Offset: 0x000EB67D
		public UIAudioProfile AudioProfile
		{
			get
			{
				if (this.IsAudioSuppressed)
				{
					return UIAudioProfile.Back;
				}
				return this.audioProfile;
			}
			set
			{
				this.audioProfile = value;
			}
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000ED486 File Offset: 0x000EB686
		public override string ToString()
		{
			return string.Format("[Element: Type={0}]", base.GetType());
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandleLockChanged()
		{
		}

		// Token: 0x04001A45 RID: 6725
		private bool isLocked;

		// Token: 0x04001A47 RID: 6727
		private UIAudioProfile audioProfile;
	}
}
