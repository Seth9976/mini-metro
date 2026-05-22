using System;

namespace System.CodeDom
{
	/// <summary>Represents an expression that raises an event.</summary>
	// Token: 0x0200023A RID: 570
	[Serializable]
	public class CodeDelegateInvokeExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDelegateInvokeExpression" /> class.</summary>
		// Token: 0x06000DA3 RID: 3491 RVA: 0x0003F283 File Offset: 0x0003D483
		public CodeDelegateInvokeExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDelegateInvokeExpression" /> class using the specified target object and parameters.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the target object. </param>
		/// <param name="parameters">An array of <see cref="T:System.CodeDom.CodeExpression" /> objects that indicate the parameters. </param>
		// Token: 0x06000DA4 RID: 3492 RVA: 0x0003F296 File Offset: 0x0003D496
		public CodeDelegateInvokeExpression(CodeExpression targetObject, params CodeExpression[] parameters)
		{
			this.TargetObject = targetObject;
			this.Parameters.AddRange(parameters);
		}

		/// <summary>Gets or sets the event to invoke.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the event to invoke.</returns>
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0003F2BC File Offset: 0x0003D4BC
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0003F2C4 File Offset: 0x0003D4C4
		public CodeExpression TargetObject { get; set; }

		/// <summary>Gets or sets the parameters to pass to the event handling methods attached to the event.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the parameters to pass to the event handling methods attached to the event.</returns>
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0003F2CD File Offset: 0x0003D4CD
		public CodeExpressionCollection Parameters { get; } = new CodeExpressionCollection();
	}
}
