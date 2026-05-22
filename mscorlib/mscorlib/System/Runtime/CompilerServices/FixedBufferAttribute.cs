using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates that a field should be treated as containing a fixed number of elements of the specified primitive type. This class cannot be inherited. </summary>
	// Token: 0x02000583 RID: 1411
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public sealed class FixedBufferAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.FixedBufferAttribute" /> class. </summary>
		/// <param name="elementType">The type of the elements contained in the buffer.</param>
		/// <param name="length">The number of elements in the buffer.</param>
		// Token: 0x06002B59 RID: 11097 RVA: 0x000AA3D1 File Offset: 0x000A85D1
		public FixedBufferAttribute(Type elementType, int length)
		{
			this.ElementType = elementType;
			this.Length = length;
		}

		/// <summary>Gets the type of the elements contained in the fixed buffer. </summary>
		/// <returns>The type of the elements.</returns>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000AA3E7 File Offset: 0x000A85E7
		public Type ElementType { get; }

		/// <summary>Gets the number of elements in the fixed buffer. </summary>
		/// <returns>The number of elements in the fixed buffer.</returns>
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06002B5B RID: 11099 RVA: 0x000AA3EF File Offset: 0x000A85EF
		public int Length { get; }
	}
}
