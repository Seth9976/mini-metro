using System;
using System.Collections;

namespace System.Security.AccessControl
{
	/// <summary>Provides the ability to iterate through the access control entries (ACEs) in an access control list (ACL). </summary>
	// Token: 0x020003EE RID: 1006
	public sealed class AceEnumerator : IEnumerator
	{
		// Token: 0x06002266 RID: 8806 RVA: 0x0008CD5F File Offset: 0x0008AF5F
		internal AceEnumerator(GenericAcl owner)
		{
			this.owner = owner;
		}

		/// <summary>Gets the current element in the <see cref="T:System.Security.AccessControl.GenericAce" /> collection. This property gets the type-friendly version of the object. </summary>
		/// <returns>The current element in the <see cref="T:System.Security.AccessControl.GenericAce" /> collection.</returns>
		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06002267 RID: 8807 RVA: 0x0008CD75 File Offset: 0x0008AF75
		public GenericAce Current
		{
			get
			{
				if (this.current >= 0)
				{
					return this.owner[this.current];
				}
				return null;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x0008CD93 File Offset: 0x0008AF93
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Security.AccessControl.GenericAce" /> collection.</summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06002269 RID: 8809 RVA: 0x0008CD9B File Offset: 0x0008AF9B
		public bool MoveNext()
		{
			if (this.current + 1 == this.owner.Count)
			{
				return false;
			}
			this.current++;
			return true;
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the <see cref="T:System.Security.AccessControl.GenericAce" /> collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x0600226A RID: 8810 RVA: 0x0008CDC3 File Offset: 0x0008AFC3
		public void Reset()
		{
			this.current = -1;
		}

		// Token: 0x0400113A RID: 4410
		private GenericAcl owner;

		// Token: 0x0400113B RID: 4411
		private int current = -1;
	}
}
