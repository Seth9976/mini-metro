using System;

namespace System
{
	/// <summary>Supports a value type that can be assigned null. This class cannot be inherited.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200011E RID: 286
	public static class Nullable
	{
		/// <summary>Returns the underlying type argument of the specified nullable type.</summary>
		/// <returns>The type argument of the <paramref name="nullableType" /> parameter, if the <paramref name="nullableType" /> parameter is a closed generic nullable type; otherwise, null. </returns>
		/// <param name="nullableType">A <see cref="T:System.Type" /> object that describes a closed generic nullable type. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="nullableType" /> is null.</exception>
		// Token: 0x0600096F RID: 2415 RVA: 0x0002942A File Offset: 0x0002762A
		public static Type GetUnderlyingType(Type nullableType)
		{
			if (nullableType == null)
			{
				throw new ArgumentNullException("nullableType");
			}
			if (nullableType.IsGenericType && !nullableType.IsGenericTypeDefinition && nullableType.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				return nullableType.GetGenericArguments()[0];
			}
			return null;
		}
	}
}
