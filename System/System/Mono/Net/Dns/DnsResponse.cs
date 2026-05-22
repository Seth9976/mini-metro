using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Mono.Net.Dns
{
	// Token: 0x0200009D RID: 157
	internal class DnsResponse : DnsPacket
	{
		// Token: 0x0600024A RID: 586 RVA: 0x00008BB9 File Offset: 0x00006DB9
		public DnsResponse(byte[] buffer, int length)
			: base(buffer, length)
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00008BCC File Offset: 0x00006DCC
		private ReadOnlyCollection<DnsResourceRecord> GetRRs(int count)
		{
			if (count <= 0)
			{
				return DnsResponse.EmptyRR;
			}
			List<DnsResourceRecord> list = new List<DnsResourceRecord>(count);
			for (int i = 0; i < count; i++)
			{
				list.Add(DnsResourceRecord.CreateFromBuffer(this, this.position, ref this.offset));
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00008C14 File Offset: 0x00006E14
		private ReadOnlyCollection<DnsQuestion> GetQuestions(int count)
		{
			if (count <= 0)
			{
				return DnsResponse.EmptyQS;
			}
			List<DnsQuestion> list = new List<DnsQuestion>(count);
			for (int i = 0; i < count; i++)
			{
				DnsQuestion dnsQuestion = new DnsQuestion();
				this.offset = dnsQuestion.Init(this, this.offset);
				list.Add(dnsQuestion);
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00008C64 File Offset: 0x00006E64
		public ReadOnlyCollection<DnsQuestion> GetQuestions()
		{
			if (this.question == null)
			{
				this.question = this.GetQuestions((int)base.Header.QuestionCount);
			}
			return this.question;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00008C8B File Offset: 0x00006E8B
		public ReadOnlyCollection<DnsResourceRecord> GetAnswers()
		{
			if (this.answer == null)
			{
				this.GetQuestions();
				this.answer = this.GetRRs((int)base.Header.AnswerCount);
			}
			return this.answer;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00008CB9 File Offset: 0x00006EB9
		public ReadOnlyCollection<DnsResourceRecord> GetAuthority()
		{
			if (this.authority == null)
			{
				this.GetQuestions();
				this.GetAnswers();
				this.authority = this.GetRRs((int)base.Header.AuthorityCount);
			}
			return this.authority;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00008CEE File Offset: 0x00006EEE
		public ReadOnlyCollection<DnsResourceRecord> GetAdditional()
		{
			if (this.additional == null)
			{
				this.GetQuestions();
				this.GetAnswers();
				this.GetAuthority();
				this.additional = this.GetRRs((int)base.Header.AdditionalCount);
			}
			return this.additional;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00008D2C File Offset: 0x00006F2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.Header);
			stringBuilder.Append("Question:\r\n");
			foreach (DnsQuestion dnsQuestion in this.GetQuestions())
			{
				stringBuilder.AppendFormat("\t{0}\r\n", dnsQuestion);
			}
			stringBuilder.Append("Answer(s):\r\n");
			foreach (DnsResourceRecord dnsResourceRecord in this.GetAnswers())
			{
				stringBuilder.AppendFormat("\t{0}\r\n", dnsResourceRecord);
			}
			stringBuilder.Append("Authority:\r\n");
			foreach (DnsResourceRecord dnsResourceRecord2 in this.GetAuthority())
			{
				stringBuilder.AppendFormat("\t{0}\r\n", dnsResourceRecord2);
			}
			stringBuilder.Append("Additional:\r\n");
			foreach (DnsResourceRecord dnsResourceRecord3 in this.GetAdditional())
			{
				stringBuilder.AppendFormat("\t{0}\r\n", dnsResourceRecord3);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400026D RID: 621
		private static readonly ReadOnlyCollection<DnsResourceRecord> EmptyRR = new ReadOnlyCollection<DnsResourceRecord>(new DnsResourceRecord[0]);

		// Token: 0x0400026E RID: 622
		private static readonly ReadOnlyCollection<DnsQuestion> EmptyQS = new ReadOnlyCollection<DnsQuestion>(new DnsQuestion[0]);

		// Token: 0x0400026F RID: 623
		private ReadOnlyCollection<DnsQuestion> question;

		// Token: 0x04000270 RID: 624
		private ReadOnlyCollection<DnsResourceRecord> answer;

		// Token: 0x04000271 RID: 625
		private ReadOnlyCollection<DnsResourceRecord> authority;

		// Token: 0x04000272 RID: 626
		private ReadOnlyCollection<DnsResourceRecord> additional;

		// Token: 0x04000273 RID: 627
		private int offset = 12;
	}
}
