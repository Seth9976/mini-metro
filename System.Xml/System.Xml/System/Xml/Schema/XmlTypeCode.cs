using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the W3C XML Schema Definition Language (XSD) schema types.</summary>
	// Token: 0x020002B2 RID: 690
	public enum XmlTypeCode
	{
		/// <summary>No type information.</summary>
		// Token: 0x04000DD3 RID: 3539
		None,
		/// <summary>An item such as a node or atomic value.</summary>
		// Token: 0x04000DD4 RID: 3540
		Item,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DD5 RID: 3541
		Node,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DD6 RID: 3542
		Document,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DD7 RID: 3543
		Element,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DD8 RID: 3544
		Attribute,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DD9 RID: 3545
		Namespace,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DDA RID: 3546
		ProcessingInstruction,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DDB RID: 3547
		Comment,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000DDC RID: 3548
		Text,
		/// <summary>Any atomic value of a union.</summary>
		// Token: 0x04000DDD RID: 3549
		AnyAtomicType,
		/// <summary>An untyped atomic value.</summary>
		// Token: 0x04000DDE RID: 3550
		UntypedAtomic,
		/// <summary>A W3C XML Schema xs:string type.</summary>
		// Token: 0x04000DDF RID: 3551
		String,
		/// <summary>A W3C XML Schema xs:boolean type.</summary>
		// Token: 0x04000DE0 RID: 3552
		Boolean,
		/// <summary>A W3C XML Schema xs:decimal type.</summary>
		// Token: 0x04000DE1 RID: 3553
		Decimal,
		/// <summary>A W3C XML Schema xs:float type.</summary>
		// Token: 0x04000DE2 RID: 3554
		Float,
		/// <summary>A W3C XML Schema xs:double type.</summary>
		// Token: 0x04000DE3 RID: 3555
		Double,
		/// <summary>A W3C XML Schema xs:Duration type.</summary>
		// Token: 0x04000DE4 RID: 3556
		Duration,
		/// <summary>A W3C XML Schema xs:dateTime type.</summary>
		// Token: 0x04000DE5 RID: 3557
		DateTime,
		/// <summary>A W3C XML Schema xs:time type.</summary>
		// Token: 0x04000DE6 RID: 3558
		Time,
		/// <summary>A W3C XML Schema xs:date type.</summary>
		// Token: 0x04000DE7 RID: 3559
		Date,
		/// <summary>A W3C XML Schema xs:gYearMonth type.</summary>
		// Token: 0x04000DE8 RID: 3560
		GYearMonth,
		/// <summary>A W3C XML Schema xs:gYear type.</summary>
		// Token: 0x04000DE9 RID: 3561
		GYear,
		/// <summary>A W3C XML Schema xs:gMonthDay type.</summary>
		// Token: 0x04000DEA RID: 3562
		GMonthDay,
		/// <summary>A W3C XML Schema xs:gDay type.</summary>
		// Token: 0x04000DEB RID: 3563
		GDay,
		/// <summary>A W3C XML Schema xs:gMonth type.</summary>
		// Token: 0x04000DEC RID: 3564
		GMonth,
		/// <summary>A W3C XML Schema xs:hexBinary type.</summary>
		// Token: 0x04000DED RID: 3565
		HexBinary,
		/// <summary>A W3C XML Schema xs:base64Binary type.</summary>
		// Token: 0x04000DEE RID: 3566
		Base64Binary,
		/// <summary>A W3C XML Schema xs:anyURI type.</summary>
		// Token: 0x04000DEF RID: 3567
		AnyUri,
		/// <summary>A W3C XML Schema xs:QName type.</summary>
		// Token: 0x04000DF0 RID: 3568
		QName,
		/// <summary>A W3C XML Schema xs:NOTATION type.</summary>
		// Token: 0x04000DF1 RID: 3569
		Notation,
		/// <summary>A W3C XML Schema xs:normalizedString type.</summary>
		// Token: 0x04000DF2 RID: 3570
		NormalizedString,
		/// <summary>A W3C XML Schema xs:token type.</summary>
		// Token: 0x04000DF3 RID: 3571
		Token,
		/// <summary>A W3C XML Schema xs:language type.</summary>
		// Token: 0x04000DF4 RID: 3572
		Language,
		/// <summary>A W3C XML Schema xs:NMTOKEN type.</summary>
		// Token: 0x04000DF5 RID: 3573
		NmToken,
		/// <summary>A W3C XML Schema xs:Name type.</summary>
		// Token: 0x04000DF6 RID: 3574
		Name,
		/// <summary>A W3C XML Schema xs:NCName type.</summary>
		// Token: 0x04000DF7 RID: 3575
		NCName,
		/// <summary>A W3C XML Schema xs:ID type.</summary>
		// Token: 0x04000DF8 RID: 3576
		Id,
		/// <summary>A W3C XML Schema xs:IDREF type.</summary>
		// Token: 0x04000DF9 RID: 3577
		Idref,
		/// <summary>A W3C XML Schema xs:ENTITY type.</summary>
		// Token: 0x04000DFA RID: 3578
		Entity,
		/// <summary>A W3C XML Schema xs:integer type.</summary>
		// Token: 0x04000DFB RID: 3579
		Integer,
		/// <summary>A W3C XML Schema xs:nonPositiveInteger type.</summary>
		// Token: 0x04000DFC RID: 3580
		NonPositiveInteger,
		/// <summary>A W3C XML Schema xs:negativeInteger type.</summary>
		// Token: 0x04000DFD RID: 3581
		NegativeInteger,
		/// <summary>A W3C XML Schema xs:long type.</summary>
		// Token: 0x04000DFE RID: 3582
		Long,
		/// <summary>A W3C XML Schema xs:int type.</summary>
		// Token: 0x04000DFF RID: 3583
		Int,
		/// <summary>A W3C XML Schema xs:short type.</summary>
		// Token: 0x04000E00 RID: 3584
		Short,
		/// <summary>A W3C XML Schema xs:byte type.</summary>
		// Token: 0x04000E01 RID: 3585
		Byte,
		/// <summary>A W3C XML Schema xs:nonNegativeInteger type.</summary>
		// Token: 0x04000E02 RID: 3586
		NonNegativeInteger,
		/// <summary>A W3C XML Schema xs:unsignedLong type.</summary>
		// Token: 0x04000E03 RID: 3587
		UnsignedLong,
		/// <summary>A W3C XML Schema xs:unsignedInt type.</summary>
		// Token: 0x04000E04 RID: 3588
		UnsignedInt,
		/// <summary>A W3C XML Schema xs:unsignedShort type.</summary>
		// Token: 0x04000E05 RID: 3589
		UnsignedShort,
		/// <summary>A W3C XML Schema xs:unsignedByte type.</summary>
		// Token: 0x04000E06 RID: 3590
		UnsignedByte,
		/// <summary>A W3C XML Schema xs:positiveInteger type.</summary>
		// Token: 0x04000E07 RID: 3591
		PositiveInteger,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000E08 RID: 3592
		YearMonthDuration,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000E09 RID: 3593
		DayTimeDuration
	}
}
