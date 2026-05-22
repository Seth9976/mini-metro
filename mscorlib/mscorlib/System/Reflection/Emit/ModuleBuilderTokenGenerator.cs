using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200066E RID: 1646
	internal class ModuleBuilderTokenGenerator : TokenGenerator
	{
		// Token: 0x060033B5 RID: 13237 RVA: 0x000BF353 File Offset: 0x000BD553
		public ModuleBuilderTokenGenerator(ModuleBuilder mb)
		{
			this.mb = mb;
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x000BF362 File Offset: 0x000BD562
		public int GetToken(string str)
		{
			return this.mb.GetToken(str);
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x000BF370 File Offset: 0x000BD570
		public int GetToken(MemberInfo member, bool create_open_instance)
		{
			return this.mb.GetToken(member, create_open_instance);
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x000BF37F File Offset: 0x000BD57F
		public int GetToken(MethodBase method, Type[] opt_param_types)
		{
			return this.mb.GetToken(method, opt_param_types);
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x000BF38E File Offset: 0x000BD58E
		public int GetToken(SignatureHelper helper)
		{
			return this.mb.GetToken(helper);
		}

		// Token: 0x04001ABC RID: 6844
		private ModuleBuilder mb;
	}
}
