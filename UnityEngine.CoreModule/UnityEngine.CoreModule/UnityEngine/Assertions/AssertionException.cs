using System;

namespace UnityEngine.Assertions
{
	// Token: 0x020002AB RID: 683
	public class AssertionException : Exception
	{
		// Token: 0x060009F2 RID: 2546 RVA: 0x0001751A File Offset: 0x0001571A
		public AssertionException(string message, string userMessage)
			: base(message)
		{
			this.m_UserMessage = userMessage;
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0001752C File Offset: 0x0001572C
		public override string Message
		{
			get
			{
				string text = base.Message;
				bool flag = this.m_UserMessage != null;
				if (flag)
				{
					text = this.m_UserMessage + "\n" + text;
				}
				return text;
			}
		}

		// Token: 0x0400089D RID: 2205
		private string m_UserMessage;
	}
}
