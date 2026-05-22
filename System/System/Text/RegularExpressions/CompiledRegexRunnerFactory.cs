using System;
using System.Reflection.Emit;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000174 RID: 372
	internal sealed class CompiledRegexRunnerFactory : RegexRunnerFactory
	{
		// Token: 0x06000795 RID: 1941 RVA: 0x0002206F File Offset: 0x0002026F
		public CompiledRegexRunnerFactory(DynamicMethod go, DynamicMethod firstChar, DynamicMethod trackCount)
		{
			this._goMethod = go;
			this._findFirstCharMethod = firstChar;
			this._initTrackCountMethod = trackCount;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0002208C File Offset: 0x0002028C
		protected internal override RegexRunner CreateInstance()
		{
			CompiledRegexRunner compiledRegexRunner = new CompiledRegexRunner();
			compiledRegexRunner.SetDelegates((Action<RegexRunner>)this._goMethod.CreateDelegate(typeof(Action<RegexRunner>)), (Func<RegexRunner, bool>)this._findFirstCharMethod.CreateDelegate(typeof(Func<RegexRunner, bool>)), (Action<RegexRunner>)this._initTrackCountMethod.CreateDelegate(typeof(Action<RegexRunner>)));
			return compiledRegexRunner;
		}

		// Token: 0x040005D8 RID: 1496
		private readonly DynamicMethod _goMethod;

		// Token: 0x040005D9 RID: 1497
		private readonly DynamicMethod _findFirstCharMethod;

		// Token: 0x040005DA RID: 1498
		private readonly DynamicMethod _initTrackCountMethod;
	}
}
