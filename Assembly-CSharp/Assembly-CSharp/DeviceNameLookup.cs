using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Token: 0x0200028E RID: 654
public static class DeviceNameLookup
{
	// Token: 0x06001CA4 RID: 7332 RVA: 0x000C59C8 File Offset: 0x000C3BC8
	public static string GetDeviceNameFromModel(string model)
	{
		if (DeviceNameLookup.modelToDisplay.ContainsKey(model))
		{
			return DeviceNameLookup.modelToDisplay[model];
		}
		string value = Regex.Match(model, "^[^0-9]*").Value;
		if (DeviceNameLookup.formattedKeyToDisplay.ContainsKey(value))
		{
			return DeviceNameLookup.formattedKeyToDisplay[value];
		}
		return value;
	}

	// Token: 0x040013F1 RID: 5105
	private static Dictionary<string, string> modelToDisplay = new Dictionary<string, string>
	{
		{ "i386", "iPhone Simulator" },
		{ "x86_64", "iPhone Simulator" },
		{ "iPhone8,1", "iPhone 6s" },
		{ "iPhone8,2", "iPhone 6s Plus" },
		{ "iPhone8,4", "iPhone SE" },
		{ "iPhone9,1", "iPhone 7" },
		{ "iPhone9,2", "iPhone 7 Plus" },
		{ "iPhone9,3", "iPhone 7" },
		{ "iPhone9,4", "iPhone 7 Plus" },
		{ "iPhone10,1", "iPhone 8" },
		{ "iPhone10,2", "iPhone 8 Plus" },
		{ "iPhone10,3", "iPhone X" },
		{ "iPhone10,4", "iPhone 8" },
		{ "iPhone10,5", "iPhone 8 Plus" },
		{ "iPhone10,6", "iPhone X" },
		{ "iPhone11,2", "iPhone XS" },
		{ "iPhone11,4", "iPhone XS Max" },
		{ "iPhone11,6", "iPhone XS Max" },
		{ "iPhone11,8", "iPhone XR" },
		{ "iPhone12,1", "iPhone 11" },
		{ "iPhone12,3", "iPhone 11 Pro" },
		{ "iPhone12,5", "iPhone 11 Pro Max" },
		{ "iPhone12,8", "iPhone SE" },
		{ "iPhone13,1", "iPhone 12 mini" },
		{ "iPhone13,2", "iPhone 12" },
		{ "iPhone13,3", "iPhone 12 Pro" },
		{ "iPhone13,4", "iPhone 12 Pro Max" },
		{ "iPod7,1", "iPod" },
		{ "iPod9,1", "iPod" },
		{ "iPad4,7", "iPad mini 3" },
		{ "iPad4,8", "iPad mini 3" },
		{ "iPad4,9", "iPad mini 3" },
		{ "iPad5,1", "iPad mini 4" },
		{ "iPad5,2", "iPad mini 4" },
		{ "iPad5,3", "iPad Air 2" },
		{ "iPad5,4", "iPad Air 2" },
		{ "iPad6,3", "iPad Pro" },
		{ "iPad6,4", "iPad Pro" },
		{ "iPad6,7", "iPad Pro" },
		{ "iPad6,8", "iPad Pro" },
		{ "iPad6,11", "iPad" },
		{ "iPad6,12", "iPad" },
		{ "iPad7,1", "iPad Pro" },
		{ "iPad7,2", "iPad Pro" },
		{ "iPad7,3", "iPad Pro" },
		{ "iPad7,4", "iPad Pro" },
		{ "iPad7,5", "iPad" },
		{ "iPad7,6", "iPad" },
		{ "iPad7,11", "iPad" },
		{ "iPad7,12", "iPad" },
		{ "iPad8,1", "iPad Pro" },
		{ "iPad8,2", "iPad Pro" },
		{ "iPad8,3", "iPad Pro" },
		{ "iPad8,4", "iPad Pro" },
		{ "iPad8,5", "iPad Pro" },
		{ "iPad8,6", "iPad Pro" },
		{ "iPad8,7", "iPad Pro" },
		{ "iPad8,8", "iPad Pro" },
		{ "iPad8,9", "iPad Pro" },
		{ "iPad8,10", "iPad Pro" },
		{ "iPad8,11", "iPad Pro" },
		{ "iPad8,12", "iPad Pro" },
		{ "iPad11,1", "iPad mini" },
		{ "iPad11,2", "iPad mini" },
		{ "iPad11,3", "iPad Air" },
		{ "iPad11,4", "iPad Air" },
		{ "iPad11,6", "iPad" },
		{ "iPad11,7", "iPad" },
		{ "iPad13,1", "iPad Air" },
		{ "iPad13,2", "iPad Air" },
		{ "AppleTV5,3", "Apple TV" },
		{ "AppleTV6,2", "Apple TV 4K" }
	};

	// Token: 0x040013F2 RID: 5106
	private static Dictionary<string, string> formattedKeyToDisplay = new Dictionary<string, string>
	{
		{ "MacPro", "Mac Pro" },
		{ "MacBook", "MacBook" },
		{ "iMacPro", "iMac Pro" },
		{ "iMac", "iMac" },
		{ "Macmini", "Mac mini" },
		{ "MacBookPro", "MacBook Pro" },
		{ "MacBookAir", "MacBook Air" },
		{ "iPhone", "iPhone" },
		{ "iPad", "iPad" },
		{ "iPod", "iPod" },
		{ "AppleTV", "Apple TV" }
	};
}
