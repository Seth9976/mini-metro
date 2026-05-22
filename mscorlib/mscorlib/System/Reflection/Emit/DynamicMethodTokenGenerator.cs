using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000658 RID: 1624
	internal class DynamicMethodTokenGenerator : TokenGenerator
	{
		// Token: 0x060031E8 RID: 12776 RVA: 0x000BA0CF File Offset: 0x000B82CF
		public DynamicMethodTokenGenerator(DynamicMethod m)
		{
			this.m = m;
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x000BA0DE File Offset: 0x000B82DE
		public int GetToken(string str)
		{
			return this.m.AddRef(str);
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x000B1041 File Offset: 0x000AF241
		public int GetToken(MethodBase method, Type[] opt_param_types)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000BA0DE File Offset: 0x000B82DE
		public int GetToken(MemberInfo member, bool create_open_instance)
		{
			return this.m.AddRef(member);
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x000BA0DE File Offset: 0x000B82DE
		public int GetToken(SignatureHelper helper)
		{
			return this.m.AddRef(helper);
		}

		// Token: 0x04001A1B RID: 6683
		private DynamicMethod m;
	}
}
