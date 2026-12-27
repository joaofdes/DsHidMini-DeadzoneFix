#pragma once

//
// Per-button pressure thresholds for controllers whose aging pressure sensors
// report presses while nobody touches them.
//
// The DualShock 3 reports every pressure-sensitive button twice: as a digital
// bit and as an analogue value. Both are filtered here, because a worn sensor
// also raises the digital bit.
//
// No WDF dependencies, so the host tests can include this header.
//

#include <DsHidMini/Ds3Types.h>

#define DS_PRESSURE_BUTTON_COUNT 12
#define DS_PRESSURE_MAX 0xFF

//
// DS3_RAW_INPUT_REPORT keeps Pressure.bValues in the same order as the digital
// button bits, starting at Up (bit 4) and ending at Square (bit 15).
//
#define DS_PRESSURE_FIRST_BUTTON_BIT 4

//
// The release gap is this fraction of the threshold, e.g. 85 releases below 75
//
#define DS_PRESSURE_RELEASE_GAP_DIVISOR 8

C_ASSERT(sizeof(((PDS3_RAW_INPUT_REPORT)0)->Pressure.bValues) == DS_PRESSURE_BUTTON_COUNT);

//
// Decides what a single button reports. Returns 0 if the button counts as
// released, any other value is the pressure passed on to the system.
//
static __forceinline UCHAR
DsPressure_ApplyThreshold(
	_In_ UCHAR Value,
	_In_ UCHAR Threshold,
	_In_ BOOLEAN WasPressed
)
{
	//
	// A held button is released slightly below the point where it was pressed,
	// so a reading that wobbles around the threshold does not toggle it
	//
	const UCHAR releaseThreshold = (UCHAR)(Threshold - Threshold / DS_PRESSURE_RELEASE_GAP_DIVISOR);

	if (Value < (WasPressed ? releaseThreshold : Threshold))
	{
		return 0;
	}

	if (Value == DS_PRESSURE_MAX)
	{
		return DS_PRESSURE_MAX;
	}

	//
	// Lightest possible press; also covers a held button inside the gap
	//
	if (Value <= Threshold)
	{
		return 1;
	}

	//
	// Stretch what is left above the threshold over the full range, otherwise
	// the lightest press would already report the threshold itself
	//
	return (UCHAR)(1 + ((ULONG)(Value - Threshold) * (DS_PRESSURE_MAX - 1)) / (DS_PRESSURE_MAX - Threshold));
}

//
// Filters all pressure-sensitive buttons of a report in place. PressedMask
// carries the state from one report to the next and must start out as 0.
//
static __forceinline VOID
DsPressure_FilterReport(
	_In_ const DS_BUTTON_PRESSURE_SETTINGS* Settings,
	_Inout_ PDS3_RAW_INPUT_REPORT Report,
	_Inout_ PUSHORT PressedMask
)
{
	USHORT pressed = 0;

	if (!Settings->IsEnabled)
	{
		*PressedMask = 0;
		return;
	}

	for (ULONG index = 0; index < DS_PRESSURE_BUTTON_COUNT; index++)
	{
		const UCHAR threshold = Settings->Thresholds[index];
		const USHORT mask = (USHORT)(1 << index);
		UCHAR value;

		//
		// 0 turns filtering off for this button
		//
		if (threshold == 0)
		{
			continue;
		}

		value = DsPressure_ApplyThreshold(
			Report->Pressure.bValues[index],
			threshold,
			(*PressedMask & mask) != 0
		);

		Report->Pressure.bValues[index] = value;

		if (value == 0)
		{
			Report->Buttons.lButtons &= ~(1UL << (DS_PRESSURE_FIRST_BUTTON_BIT + index));
		}
		else
		{
			pressed |= mask;
		}
	}

	*PressedMask = pressed;
}
