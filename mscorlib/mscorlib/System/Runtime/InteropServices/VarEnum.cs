using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates how to marshal the array elements when an array is marshaled from managed to unmanaged code as a <see cref="F:System.Runtime.InteropServices.UnmanagedType.SafeArray" />. </summary>
	// Token: 0x02000533 RID: 1331
	[ComVisible(true)]
	[Serializable]
	public enum VarEnum
	{
		/// <summary>Indicates that a value was not specified.</summary>
		// Token: 0x040015FF RID: 5631
		VT_EMPTY,
		/// <summary>Indicates a null value, similar to a null value in SQL.</summary>
		// Token: 0x04001600 RID: 5632
		VT_NULL,
		/// <summary>Indicates a short integer.</summary>
		// Token: 0x04001601 RID: 5633
		VT_I2,
		/// <summary>Indicates a long integer.</summary>
		// Token: 0x04001602 RID: 5634
		VT_I4,
		/// <summary>Indicates a float value.</summary>
		// Token: 0x04001603 RID: 5635
		VT_R4,
		/// <summary>Indicates a double value.</summary>
		// Token: 0x04001604 RID: 5636
		VT_R8,
		/// <summary>Indicates a currency value.</summary>
		// Token: 0x04001605 RID: 5637
		VT_CY,
		/// <summary>Indicates a DATE value.</summary>
		// Token: 0x04001606 RID: 5638
		VT_DATE,
		/// <summary>Indicates a BSTR string.</summary>
		// Token: 0x04001607 RID: 5639
		VT_BSTR,
		/// <summary>Indicates an IDispatch pointer.</summary>
		// Token: 0x04001608 RID: 5640
		VT_DISPATCH,
		/// <summary>Indicates an SCODE.</summary>
		// Token: 0x04001609 RID: 5641
		VT_ERROR,
		/// <summary>Indicates a Boolean value.</summary>
		// Token: 0x0400160A RID: 5642
		VT_BOOL,
		/// <summary>Indicates a VARIANT far pointer.</summary>
		// Token: 0x0400160B RID: 5643
		VT_VARIANT,
		/// <summary>Indicates an IUnknown pointer.</summary>
		// Token: 0x0400160C RID: 5644
		VT_UNKNOWN,
		/// <summary>Indicates a decimal value.</summary>
		// Token: 0x0400160D RID: 5645
		VT_DECIMAL,
		/// <summary>Indicates a char value.</summary>
		// Token: 0x0400160E RID: 5646
		VT_I1 = 16,
		/// <summary>Indicates a byte.</summary>
		// Token: 0x0400160F RID: 5647
		VT_UI1,
		/// <summary>Indicates an unsignedshort.</summary>
		// Token: 0x04001610 RID: 5648
		VT_UI2,
		/// <summary>Indicates an unsignedlong.</summary>
		// Token: 0x04001611 RID: 5649
		VT_UI4,
		/// <summary>Indicates a 64-bit integer.</summary>
		// Token: 0x04001612 RID: 5650
		VT_I8,
		/// <summary>Indicates an 64-bit unsigned integer.</summary>
		// Token: 0x04001613 RID: 5651
		VT_UI8,
		/// <summary>Indicates an integer value.</summary>
		// Token: 0x04001614 RID: 5652
		VT_INT,
		/// <summary>Indicates an unsigned integer value.</summary>
		// Token: 0x04001615 RID: 5653
		VT_UINT,
		/// <summary>Indicates a C style void.</summary>
		// Token: 0x04001616 RID: 5654
		VT_VOID,
		/// <summary>Indicates an HRESULT.</summary>
		// Token: 0x04001617 RID: 5655
		VT_HRESULT,
		/// <summary>Indicates a pointer type.</summary>
		// Token: 0x04001618 RID: 5656
		VT_PTR,
		/// <summary>Indicates a SAFEARRAY. Not valid in a VARIANT.</summary>
		// Token: 0x04001619 RID: 5657
		VT_SAFEARRAY,
		/// <summary>Indicates a C style array.</summary>
		// Token: 0x0400161A RID: 5658
		VT_CARRAY,
		/// <summary>Indicates a user defined type.</summary>
		// Token: 0x0400161B RID: 5659
		VT_USERDEFINED,
		/// <summary>Indicates a null-terminated string.</summary>
		// Token: 0x0400161C RID: 5660
		VT_LPSTR,
		/// <summary>Indicates a wide string terminated by null.</summary>
		// Token: 0x0400161D RID: 5661
		VT_LPWSTR,
		/// <summary>Indicates a user defined type.</summary>
		// Token: 0x0400161E RID: 5662
		VT_RECORD = 36,
		/// <summary>Indicates a FILETIME value.</summary>
		// Token: 0x0400161F RID: 5663
		VT_FILETIME = 64,
		/// <summary>Indicates length prefixed bytes.</summary>
		// Token: 0x04001620 RID: 5664
		VT_BLOB,
		/// <summary>Indicates that the name of a stream follows.</summary>
		// Token: 0x04001621 RID: 5665
		VT_STREAM,
		/// <summary>Indicates that the name of a storage follows.</summary>
		// Token: 0x04001622 RID: 5666
		VT_STORAGE,
		/// <summary>Indicates that a stream contains an object.</summary>
		// Token: 0x04001623 RID: 5667
		VT_STREAMED_OBJECT,
		/// <summary>Indicates that a storage contains an object.</summary>
		// Token: 0x04001624 RID: 5668
		VT_STORED_OBJECT,
		/// <summary>Indicates that a blob contains an object.</summary>
		// Token: 0x04001625 RID: 5669
		VT_BLOB_OBJECT,
		/// <summary>Indicates the clipboard format.</summary>
		// Token: 0x04001626 RID: 5670
		VT_CF,
		/// <summary>Indicates a class ID.</summary>
		// Token: 0x04001627 RID: 5671
		VT_CLSID,
		/// <summary>Indicates a simple, counted array.</summary>
		// Token: 0x04001628 RID: 5672
		VT_VECTOR = 4096,
		/// <summary>Indicates a SAFEARRAY pointer.</summary>
		// Token: 0x04001629 RID: 5673
		VT_ARRAY = 8192,
		/// <summary>Indicates that a value is a reference.</summary>
		// Token: 0x0400162A RID: 5674
		VT_BYREF = 16384
	}
}
