using System;

namespace MOP.Common.Enumerations
{
[Flags]
public enum DisableOn
{
	Distance = 0,
	PlayerInHome = 1,
	PlayerAwayFromHome = 2,
	IgnoreInQualityMode = 4,
	AlwaysUse1xDistance = 8,
	DoNotEnableWhenLeavingHome = 0x10,
	IgnoreInBalancedAndAbove = 0x20
}
}
