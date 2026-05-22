using System;

namespace System.CodeDom
{
	/// <summary>Represents a statement that attaches an event-handler delegate to an event.</summary>
	// Token: 0x02000226 RID: 550
	[Serializable]
	public class CodeAttachEventStatement : CodeStatement
	{
		/// <summary>Gets or sets the event to attach an event-handler delegate to.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeEventReferenceExpression" /> that indicates the event to attach an event handler to.</returns>
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0003EDF0 File Offset: 0x0003CFF0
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

		/// <summary>Gets or sets the new event-handler delegate to attach to the event.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the new event handler to attach.</returns>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0003EE15 File Offset: 0x0003D015
		public CodeExpression Listener { get; }

		// Token: 0x0400098F RID: 2447
		private CodeEventReferenceExpression _eventRef;
	}
}
