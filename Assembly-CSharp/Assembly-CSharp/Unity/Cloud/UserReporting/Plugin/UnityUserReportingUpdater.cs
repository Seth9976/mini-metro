using System;
using System.Collections;
using UnityEngine;

namespace Unity.Cloud.UserReporting.Plugin
{
	// Token: 0x02000363 RID: 867
	public class UnityUserReportingUpdater : IEnumerator
	{
		// Token: 0x060023EB RID: 9195 RVA: 0x000E051C File Offset: 0x000DE71C
		public UnityUserReportingUpdater()
		{
			this.waitForEndOfFrame = new WaitForEndOfFrame();
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x000E052F File Offset: 0x000DE72F
		// (set) Token: 0x060023ED RID: 9197 RVA: 0x000E0537 File Offset: 0x000DE737
		public object Current { get; private set; }

		// Token: 0x060023EE RID: 9198 RVA: 0x000E0540 File Offset: 0x000DE740
		public bool MoveNext()
		{
			if (this.step == 0)
			{
				UnityUserReporting.CurrentClient.Update();
				this.Current = null;
				this.step = 1;
				return true;
			}
			if (this.step == 1)
			{
				this.Current = this.waitForEndOfFrame;
				this.step = 2;
				return true;
			}
			if (this.step == 2)
			{
				UnityUserReporting.CurrentClient.UpdateOnEndOfFrame();
				this.Current = null;
				this.step = 3;
				return false;
			}
			return false;
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000E05B1 File Offset: 0x000DE7B1
		public void Reset()
		{
			this.step = 0;
		}

		// Token: 0x04001869 RID: 6249
		private int step;

		// Token: 0x0400186A RID: 6250
		private WaitForEndOfFrame waitForEndOfFrame;
	}
}
