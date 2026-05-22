using System;
using System.Collections.Generic;
using System.Text;

namespace PlayFab
{
	// Token: 0x02000020 RID: 32
	public class PlayFabError
	{
		// Token: 0x06000340 RID: 832 RVA: 0x00012A79 File Offset: 0x00010C79
		public override string ToString()
		{
			return this.GenerateErrorReport();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00012A84 File Offset: 0x00010C84
		public string GenerateErrorReport()
		{
			if (PlayFabError._tempSb == null)
			{
				PlayFabError._tempSb = new StringBuilder();
			}
			PlayFabError._tempSb.Length = 0;
			if (string.IsNullOrEmpty(this.ErrorMessage))
			{
				PlayFabError._tempSb.Append(this.ApiEndpoint).Append(": ").Append("Http Code: ")
					.Append(this.HttpCode.ToString())
					.Append("\nHttp Status: ")
					.Append(this.HttpStatus)
					.Append("\nError: ")
					.Append(this.Error.ToString())
					.Append("\n");
			}
			else
			{
				PlayFabError._tempSb.Append(this.ApiEndpoint).Append(": ").Append(this.ErrorMessage);
			}
			if (this.ErrorDetails != null)
			{
				foreach (KeyValuePair<string, List<string>> keyValuePair in this.ErrorDetails)
				{
					foreach (string text in keyValuePair.Value)
					{
						PlayFabError._tempSb.Append("\n").Append(keyValuePair.Key).Append(": ")
							.Append(text);
					}
				}
			}
			return PlayFabError._tempSb.ToString();
		}

		// Token: 0x040002EB RID: 747
		public string ApiEndpoint;

		// Token: 0x040002EC RID: 748
		public int HttpCode;

		// Token: 0x040002ED RID: 749
		public string HttpStatus;

		// Token: 0x040002EE RID: 750
		public PlayFabErrorCode Error;

		// Token: 0x040002EF RID: 751
		public string ErrorMessage;

		// Token: 0x040002F0 RID: 752
		public Dictionary<string, List<string>> ErrorDetails;

		// Token: 0x040002F1 RID: 753
		public object CustomData;

		// Token: 0x040002F2 RID: 754
		public uint? RetryAfterSeconds;

		// Token: 0x040002F3 RID: 755
		[ThreadStatic]
		private static StringBuilder _tempSb;
	}
}
