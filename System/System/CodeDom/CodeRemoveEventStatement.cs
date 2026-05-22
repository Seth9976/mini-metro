using System;

namespace System.CodeDom
{
	/// <summary>Represents a statement that removes an event handler.</summary>
	// Token: 0x0200025A RID: 602
	[Serializable]
	public class CodeRemoveEventStatement : CodeStatement
	{
		/// <summary>Gets or sets the event to remove a listener from.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeEventReferenceExpression" /> that indicates the event to remove a listener from.</returns>
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x0003FC24 File Offset: 0x0003DE24
		public CodeEventReferenceExpression Event
		{
			get
			{
				CodeEventReferenceExpression codeEventReferenceExpression;
				if ((codeEventReferenceExpression = this._eventRef) == null)
				{
					codeEventReferenceExpression = (this._eventRef = new CodeEventReferenceExpression());
				}
				return codeEventReferenceExpression;
			}
		}

		/// <summary>Gets or sets the event handler to remove.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the event handler to remove.</returns>
		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0003FC49 File Offset: 0x0003DE49
		public CodeExpression Listener { get; }

		// Token: 0x04000A03 RID: 2563
		private CodeEventReferenceExpression _eventRef;
	}
}
