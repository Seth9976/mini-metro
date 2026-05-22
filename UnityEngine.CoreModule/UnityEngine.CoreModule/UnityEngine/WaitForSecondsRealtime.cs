using System;

namespace UnityEngine
{
	// Token: 0x0200013E RID: 318
	public class WaitForSecondsRealtime : CustomYieldInstruction
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00010A3D File Offset: 0x0000EC3D
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00010A45 File Offset: 0x0000EC45
		public float waitTime { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00010A50 File Offset: 0x0000EC50
		public override bool keepWaiting
		{
			get
			{
				bool flag = this.m_WaitUntilTime < 0f;
				if (flag)
				{
					this.m_WaitUntilTime = Time.realtimeSinceStartup + this.waitTime;
				}
				bool flag2 = Time.realtimeSinceStartup < this.m_WaitUntilTime;
				bool flag3 = !flag2;
				if (flag3)
				{
					this.Reset();
				}
				return flag2;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00010AA7 File Offset: 0x0000ECA7
		public WaitForSecondsRealtime(float time)
		{
			this.waitTime = time;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00010AC4 File Offset: 0x0000ECC4
		public override void Reset()
		{
			this.m_WaitUntilTime = -1f;
		}

		// Token: 0x040004FB RID: 1275
		private float m_WaitUntilTime = -1f;
	}
}
