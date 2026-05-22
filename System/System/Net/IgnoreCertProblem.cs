using System;

namespace System.Net
{
	// Token: 0x0200046E RID: 1134
	internal enum IgnoreCertProblem
	{
		// Token: 0x0400120C RID: 4620
		not_time_valid = 1,
		// Token: 0x0400120D RID: 4621
		ctl_not_time_valid,
		// Token: 0x0400120E RID: 4622
		not_time_nested = 4,
		// Token: 0x0400120F RID: 4623
		invalid_basic_constraints = 8,
		// Token: 0x04001210 RID: 4624
		all_not_time_valid = 7,
		// Token: 0x04001211 RID: 4625
		allow_unknown_ca = 16,
		// Token: 0x04001212 RID: 4626
		wrong_usage = 32,
		// Token: 0x04001213 RID: 4627
		invalid_name = 64,
		// Token: 0x04001214 RID: 4628
		invalid_policy = 128,
		// Token: 0x04001215 RID: 4629
		end_rev_unknown = 256,
		// Token: 0x04001216 RID: 4630
		ctl_signer_rev_unknown = 512,
		// Token: 0x04001217 RID: 4631
		ca_rev_unknown = 1024,
		// Token: 0x04001218 RID: 4632
		root_rev_unknown = 2048,
		// Token: 0x04001219 RID: 4633
		all_rev_unknown = 3840,
		// Token: 0x0400121A RID: 4634
		none = 4095
	}
}
