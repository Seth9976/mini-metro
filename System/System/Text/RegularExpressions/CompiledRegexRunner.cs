using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000173 RID: 371
	internal sealed class CompiledRegexRunner : RegexRunner
	{
		// Token: 0x06000791 RID: 1937 RVA: 0x0002202E File Offset: 0x0002022E
		public void SetDelegates(Action<RegexRunner> go, Func<RegexRunner, bool> firstChar, Action<RegexRunner> trackCount)
		{
			this._goMethod = go;
			this._findFirstCharMethod = firstChar;
			this._initTrackCountMethod = trackCount;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00022045 File Offset: 0x00020245
		protected override void Go()
		{
			this._goMethod(this);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00022053 File Offset: 0x00020253
		protected override bool FindFirstChar()
		{
			return this._findFirstCharMethod(this);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00022061 File Offset: 0x00020261
		protected override void InitTrackCount()
		{
			this._initTrackCountMethod(this);
		}

		// Token: 0x040005D5 RID: 1493
		private Action<RegexRunner> _goMethod;

		// Token: 0x040005D6 RID: 1494
		private Func<RegexRunner, bool> _findFirstCharMethod;

		// Token: 0x040005D7 RID: 1495
		private Action<RegexRunner> _initTrackCountMethod;
	}
}
