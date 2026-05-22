using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004B8 RID: 1208
	[Serializable]
	internal sealed class MemberHolder
	{
		// Token: 0x060026CB RID: 9931 RVA: 0x0009A281 File Offset: 0x00098481
		internal MemberHolder(Type type, StreamingContext ctx)
		{
			this._memberType = type;
			this._context = ctx;
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x0009A297 File Offset: 0x00098497
		public override int GetHashCode()
		{
			return this._memberType.GetHashCode();
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x0009A2A4 File Offset: 0x000984A4
		public override bool Equals(object obj)
		{
			MemberHolder memberHolder = obj as MemberHolder;
			return memberHolder != null && memberHolder._memberType == this._memberType && memberHolder._context.State == this._context.State;
		}

		// Token: 0x04001344 RID: 4932
		internal readonly Type _memberType;

		// Token: 0x04001345 RID: 4933
		internal readonly StreamingContext _context;
	}
}
