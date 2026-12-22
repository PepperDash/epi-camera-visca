# VISCA

## License

Provided under MIT license

## Overview

This repo is for VISCA camera plugin.

## Plugin Valid Communication methods

```c#
Comm
Tcpip
Udp
```

### RS-232 Communications

| Setting      | Value                       |
| ------------ | --------------------------- |
| Baud rate    | 9600 or 38,400 (selectable) |
| Data bits    | 8                           |
| Stop bits    | 1                           |
| Parity       | None                        |
| Flow control | none                        |

### VISCA-over-IP via TCP/IP Communications

| Setting      | Value |
| ------------ | ----- |
| Default IP   |       |
| Default Port | 5500  |
| Username     |       |
| Password     |       |

### VISCA-over-IP via UDP Communications

| Setting      | Value |
| ------------ | ----- |
| Default IP   |       |
| Default Port | 52381 |
| Username     |       |
| Password     |       |

<!-- START Minimum Essentials Framework Versions -->
### Minimum Essentials Framework Versions

- 3.0.0
<!-- END Minimum Essentials Framework Versions -->
<!-- START Config Example -->
### Config Example

```json
{
    "key": "GeneratedKey",
    "uid": 1,
    "name": "GeneratedName",
    "type": "ViscaCamera",
    "group": "Group",
    "properties": {
        "control": "SampleValue",
        "address": "SampleValue",
        "panSpeed": "SampleValue",
        "tiltSpeed": "SampleValue",
        "ZoomSpeed": "SampleValue",
        "FocusSpeed": "SampleValue",
        "PrivacyOnPreset": "SampleValue",
        "PrivacyOffPreset": "SampleValue",
        "PrivacyUsesPower": true,
        "pollTimeMs": 0,
        "presets": [
            {
                "name": "SampleString",
                "id": 0
            }
        ],
        "capabilities": {
            "CanPan": true,
            "CanTilt": true,
            "CanZoom": true,
            "CanFocus": true
        }
    }
}
```
<!-- END Config Example -->
### Presets and Privacy

- A preset number within the `presets` list is a position in that list (1 is the first). Any other number is the camera's own preset number, so presets nobody picks from a list do not have to be in it.
- `PrivacyOnPreset` is recalled when privacy turns on and `PrivacyOffPreset` when it turns off. Both are numbered as above, so with four or more presets in the list, 4 means the fourth of them.
- `PrivacyUsesPower` (default `false`) is for a camera whose power command is its privacy mode, such as Crestron 1 Beyond cameras: off, it turns away and stops its picture, and on, it returns to where it was. Privacy then uses that instead of the two presets. The camera is awake only when it is both powered on and not private, and a preset recalled while it is waking is sent once it has.

<!-- START Supported Types -->

<!-- END Supported Types -->
<!-- START Join Maps -->
### Join Maps

#### Digitals

| Join | Type (RW) | Description |
| --- | --- | --- |
| 1 | R | Tilt Up |
| 2 | R | Tilt Down |
| 3 | R | Pan Left |
| 4 | R | Pan Right |
| 5 | R | Zoom In |
| 6 | R | Zoom Out |
| 7 | R | Camera power on |
| 8 | R | Camera power off |
| 9 | R | Is Online |
| 10 | R | Home |
| 11 | R | Preset select (press), store (hold) |
| 28 | R | Focus Near |
| 29 | R | FocusFar |
| 30 | R | Camera preset stored Feedback |
| 31 | R | Preset store |
| 48 | R | Privacy On |
| 49 | R | Privacy Off |
| 50 | R | Trigger auto focus |

#### Analogs

| Join | Type (RW) | Description |
| --- | --- | --- |
| 1 | R | Pan Speed |
| 2 | R | Tilt Speed |
| 3 | R | Zoom Speed |
| 4 | R | Focus Speed |
| 11 | R | Number of configured presets |
| 11 | R | Preset select by number |
| 12 | R | Preset store by number |
| 13 | R | Preset recall by raw VISCA preset number |
| 50 | R | Returns Socket Status when using VISCA-over-IP |

#### Serials

| Join | Type (RW) | Description |
| --- | --- | --- |
| 1 | R | Name |
| 11 | R | Preset Name |
| 50 | R | Camera device communications |
<!-- END Join Maps -->
<!-- START Interfaces Implemented -->
### Interfaces Implemented

- ICommunicationMonitor
- IRoutingSource
- IHasCameraOff
- IHasCameraPtzControl
- IHasCameraFocusControl
- ICameraCapabilities
- IHasPowerControlWithFeedback
- IHasCameraPresets
- IHasCameraPrivacy
<!-- END Interfaces Implemented -->
<!-- START Base Classes -->
### Base Classes

- EssentialsBridgeableDevice
- JoinMapBaseAdvanced
<!-- END Base Classes -->
<!-- START Public Methods -->
### Public Methods

- public void Config_Class_Exists(string className)
- public void Config_Has_Parameterless_Constructor(string className)
- public void Config_Property_Has_JsonPropertyAttribute(string className, string jsonName)
- public void Assembly_Loads_Successfully()
- public void Assembly_Name_Matches_Expected()
- public void Factory_Count_Matches_Expected()
- public void Factory_Exists_ByName(string factoryName)
- public void All_Factories_Have_Parameterless_Constructor()
- public void All_Factories_Inherit_MinimumEssentialsFrameworkVersion_Property()
- public void All_Factories_Inherit_TypeNames_Property()
- public void Factory_Registers_Expected_TypeName(string factoryName, string expectedTypeName)
- public void No_Duplicate_TypeNames_Across_Factories()
- public void Privacy_puts_the_camera_to_sleep_and_wakes_it_after()
- public void A_preset_recalled_while_the_camera_wakes_is_sent_once_it_has()
- public void A_preset_for_a_camera_nothing_has_put_to_sleep_goes_straight_out()
- public void A_preset_is_dropped_while_private_and_does_not_move_the_camera_afterwards()
- public void Powering_on_does_not_wake_a_private_camera_but_ending_privacy_then_does()
- public void Ending_privacy_does_not_wake_a_camera_that_was_powered_off()
- public void Nor_one_found_asleep_after_a_restart()
- public void A_camera_that_missed_being_put_to_sleep_or_restarted_is_told_again()
- public void Powered_off_straight_after_privacy_ends_it_ends_up_off_even_if_the_second_command_was_missed()
- public void A_camera_that_does_not_wake_is_told_again_a_few_times_and_keeps_its_preset()
- public void A_camera_put_to_sleep_by_something_else_is_left_alone()
- public void Device_Implements_Interface(string interfaceFullName)
- public void Device_Has_PowerIsOnFeedback_Property()
- public void Device_Presets_Property_Is_CameraPreset_List()
- public void Device_Has_PresetsListHasChanged_Event()
- public void SendBytes(byte[] bytes)
- public void SendCustomCommand(string cmd)
- public void InitializeCamera()
- public void Poll()
- public void CameraOn()
- public void CameraOff()
- public void PowerOn()
- public void PowerOff()
- public void PowerToggle()
- public void PanLeft()
- public void PanRight()
- public void PanStop()
- public void TiltDown()
- public void TiltUp()
- public void TiltStop()
- public void ZoomIn()
- public void ZoomOut()
- public void ZoomStop()
- public void FocusNear()
- public void FocusFar()
- public void FocusStop()
- public void TriggerAutoFocus()
- public void PositionHome()
- public void PresetSelect(int preset)
- public void PresetRecallRaw(int preset)
- public void PresetStore(int preset, string description)
- public void PrivacyOn()
- public void PrivacyOff()
- public void SetPrivacy(bool on)
- public void SetPower(bool on)
- public bool RecallPreset(int preset)
- public void Reported(bool awake)
<!-- END Public Methods -->
<!-- START Bool Feedbacks -->
### Bool Feedbacks

- PresetStoredFeedback
- OnlineFeedback
- CameraIsOffFeedback
- PowerIsOnFeedback
- AutoFocusFeedback
<!-- END Bool Feedbacks -->
<!-- START Int Feedbacks -->
### Int Feedbacks

- NumberOfPresetsFeedback
- SocketStatusFeedback
- MonitorStatusFeedback
- PanSpeedFeedback
- TiltSpeedFeedback
- ZoomSpeedFeedback
- FocusSpeedFeedback
<!-- END Int Feedbacks -->
<!-- START String Feedbacks -->

<!-- END String Feedbacks -->
