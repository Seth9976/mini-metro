using System;
using Unity;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single capturing group. </summary>
	// Token: 0x02000175 RID: 373
	[Serializable]
	public class Group : Capture
	{
		// Token: 0x06000797 RID: 1943 RVA: 0x000220F2 File Offset: 0x000202F2
		internal Group(string text, int[] caps, int capcount, string name)
			: base(text, (capcount == 0) ? 0 : caps[(capcount - 1) * 2], (capcount == 0) ? 0 : caps[capcount * 2 - 1])
		{
			this._caps = caps;
			this._capcount = capcount;
			this.<Name>k__BackingField = name;
		}

		/// <summary>Gets a value indicating whether the match is successful.</summary>
		/// <returns>true if the match is successful; otherwise, false.</returns>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0002212B File Offset: 0x0002032B
		public bool Success
		{
			get
			{
				return this._capcount != 0;
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal Group()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040005DB RID: 1499
		internal static readonly Group s_emptyGroup = new Group(string.Empty, Array.Empty<int>(), 0, string.Empty);

		// Token: 0x040005DC RID: 1500
		internal readonly int[] _caps;

		// Token: 0x040005DD RID: 1501
		internal int _capcount;

		// Token: 0x040005DE RID: 1502
		internal CaptureCollection _capcoll;
	}
}
