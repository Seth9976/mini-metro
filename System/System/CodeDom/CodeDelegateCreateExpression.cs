using System;

namespace System.CodeDom
{
	/// <summary>Represents an expression that creates a delegate.</summary>
	// Token: 0x02000239 RID: 569
	[Serializable]
	public class CodeDelegateCreateExpression : CodeExpression
	{
		/// <summary>Gets or sets the data type of the delegate.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the delegate.</returns>
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0003F240 File Offset: 0x0003D440
		public CodeTypeReference DelegateType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._delegateType) == null)
				{
					codeTypeReference = (this._delegateType = new CodeTypeReference(""));
				}
				return codeTypeReference;
			}
		}

		/// <summary>Gets or sets the object that contains the event-handler method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object containing the event-handler method.</returns>
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0003F26A File Offset: 0x0003D46A
		public CodeExpression TargetObject { get; }

		/// <summary>Gets or sets the name of the event handler method.</summary>
		/// <returns>The name of the event handler method.</returns>
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0003F272 File Offset: 0x0003D472
		public string MethodName
		{
			get
			{
				return this._methodName ?? string.Empty;
			}
		}

		// Token: 0x040009BF RID: 2495
		private CodeTypeReference _delegateType;

		// Token: 0x040009C0 RID: 2496
		private string _methodName;
	}
}
