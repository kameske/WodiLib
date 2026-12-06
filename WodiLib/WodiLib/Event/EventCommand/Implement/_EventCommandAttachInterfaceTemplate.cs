namespace WodiLib.Event
{
    #region Blank

    public partial interface IBlankSettings : IEventCommandSettings
    {
    }

    public partial record BlankSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyBlank : IReadOnlyEventCommand
    {
    }

    public partial class Blank : IEventCommandInternal
    {
    }

    #endregion

    #region BreakChoiceForce

    public partial interface IBreakChoiceForceSettings : IEventCommandSettings
    {
    }

    public partial record BreakChoiceForceSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyBreakChoiceForce : IReadOnlyEventCommand
    {
    }

    public partial class BreakChoiceForce : IEventCommandInternal
    {
    }

    #endregion

    #region CallCommonEventById

    public partial interface ICallCommonEventByIdSettings : IEventCommandSettings
    {
    }

    public partial record CallCommonEventByIdSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyCallCommonEventById : IReadOnlyEventCommand
    {
    }

    public partial class CallCommonEventById : IEventCommandInternal
    {
    }

    #endregion

    #region CallCommonEventByName

    public partial interface ICallCommonEventByNameSettings : IEventCommandSettings
    {
    }

    public partial record CallCommonEventByNameSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyCallCommonEventByName : IReadOnlyEventCommand
    {
    }

    public partial class CallCommonEventByName : IEventCommandInternal
    {
    }

    #endregion

    #region ChangeMapChipConfig

    public partial interface IChangeMapChipConfigSettings : IEventCommandSettings
    {
    }

    public partial record ChangeMapChipConfigSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChangeMapChipConfig : IReadOnlyEventCommand
    {
    }

    public partial class ChangeMapChipConfig : IEventCommandInternal
    {
    }

    #endregion

    #region ChangeScreenColor

    public partial interface IChangeScreenColorSettings : IEventCommandSettings
    {
    }

    public partial record ChangeScreenColorSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChangeScreenColor : IReadOnlyEventCommand
    {
    }

    public partial class ChangeScreenColor : IEventCommandInternal
    {
    }

    #endregion

    #region CharacterEffect

    public partial interface ICharacterEffectSettings : IEventCommandSettings
    {
    }

    public partial record CharacterEffectSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyCharacterEffect : IReadOnlyEventCommand
    {
    }

    public partial class CharacterEffect : IEventCommandInternal
    {
    }

    #endregion

    #region CheckPoint

    public partial interface ICheckPointSettings : IEventCommandSettings
    {
    }

    public partial record CheckPointSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyCheckPoint : IReadOnlyEventCommand
    {
    }

    public partial class CheckPoint : IEventCommandInternal
    {
    }

    #endregion

    #region ChoiceStart

    public partial interface IChoiceStartSettings : IEventCommandSettings
    {
    }

    public partial record ChoiceStartSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChoiceStart : IReadOnlyEventCommand
    {
    }

    public partial class ChoiceStart : IEventCommandInternal
    {
    }

    #endregion

    #region ChoiceStartForkingCancel

    public partial interface IChoiceStartForkingCancelSettings : IEventCommandSettings
    {
    }

    public partial record ChoiceStartForkingCancelSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChoiceStartForkingCancel : IReadOnlyEventCommand
    {
    }

    public partial class ChoiceStartForkingCancel : IEventCommandInternal
    {
    }

    #endregion

    #region ChoiceStartForkingForceExit

    public partial interface IChoiceStartForkingForceExitSettings : IEventCommandSettings
    {
    }

    public partial record ChoiceStartForkingForceExitSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChoiceStartForkingForceExit : IReadOnlyEventCommand
    {
    }

    public partial class ChoiceStartForkingForceExit : IEventCommandInternal
    {
    }

    #endregion

    #region ChoiceStartForkingLeftKey

    public partial interface IChoiceStartForkingLeftKeySettings : IEventCommandSettings
    {
    }

    public partial record ChoiceStartForkingLeftKeySettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChoiceStartForkingLeftKey : IReadOnlyEventCommand
    {
    }

    public partial class ChoiceStartForkingLeftKey : IEventCommandInternal
    {
    }

    #endregion

    #region ChoiceStartForkingRightKey

    public partial interface IChoiceStartForkingRightKeySettings : IEventCommandSettings
    {
    }

    public partial record ChoiceStartForkingRightKeySettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyChoiceStartForkingRightKey : IReadOnlyEventCommand
    {
    }

    public partial class ChoiceStartForkingRightKey : IEventCommandInternal
    {
    }

    #endregion

    #region ClearDebugText

    public partial interface IClearDebugTextSettings : IEventCommandSettings
    {
    }

    public partial record ClearDebugTextSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyClearDebugText : IReadOnlyEventCommand
    {
    }

    public partial class ClearDebugText : IEventCommandInternal
    {
    }

    #endregion

    #region Comment

    public partial interface ICommentSettings : IEventCommandSettings
    {
    }

    public partial record CommentSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyComment : IReadOnlyEventCommand
    {
    }

    public partial class Comment : IEventCommandInternal
    {
    }

    #endregion

    #region CommonEventReserve

    public partial interface ICommonEventReserveSettings : IEventCommandSettings
    {
    }

    public partial record CommonEventReserveSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyCommonEventReserve : IReadOnlyEventCommand
    {
    }

    public partial class CommonEventReserve : IEventCommandInternal
    {
    }

    #endregion

    #region ConditionElse

    public partial interface IConditionElseSettings : IEventCommandSettings
    {
    }

    public partial record ConditionElseSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyConditionElse : IReadOnlyEventCommand
    {
    }

    public partial class ConditionElse : IEventCommandInternal
    {
    }

    #endregion

    #region ConditionNumberStart

    public partial interface IConditionNumberStartSettings : IEventCommandSettings
    {
    }

    public partial record ConditionNumberStartSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyConditionNumberStart : IReadOnlyEventCommand
    {
    }

    public partial class ConditionNumberStart : IEventCommandInternal
    {
    }

    #endregion

    #region ConditionStringStart

    public partial interface IConditionStringStartSettings : IEventCommandSettings
    {
    }

    public partial record ConditionStringStartSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyConditionStringStart : IReadOnlyEventCommand
    {
    }

    public partial class ConditionStringStart : IEventCommandInternal
    {
    }

    #endregion

    #region CsvIO

    public partial interface ICsvIOSettings : IEventCommandSettings
    {
    }

    public partial record CsvIOSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyCsvIO : IReadOnlyEventCommand
    {
    }

    public partial class CsvIO : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementClearData

    public partial interface IDBManagementClearDataSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementClearDataSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementClearData : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementClearData : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementClearField

    public partial interface IDBManagementClearFieldSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementClearFieldSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementClearField : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementClearField : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetDataId

    public partial interface IDBManagementGetDataIdSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetDataIdSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetDataId : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetDataId : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetDataLength

    public partial interface IDBManagementGetDataLengthSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetDataLengthSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetDataLength : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetDataLength : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetDataName

    public partial interface IDBManagementGetDataNameSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetDataNameSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetDataName : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetDataName : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetFieldId

    public partial interface IDBManagementGetFieldIdSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetFieldIdSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetFieldId : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetFieldId : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetFieldLength

    public partial interface IDBManagementGetFieldLengthSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetFieldLengthSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetFieldLength : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetFieldLength : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetFieldName

    public partial interface IDBManagementGetFieldNameSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetFieldNameSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetFieldName : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetFieldName : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetTypeId

    public partial interface IDBManagementGetTypeIdSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetTypeIdSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetTypeId : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetTypeId : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementGetTypeName

    public partial interface IDBManagementGetTypeNameSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementGetTypeNameSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementGetTypeName : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementGetTypeName : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementInputNumber

    public partial interface IDBManagementInputNumberSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementInputNumberSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementInputNumber : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementInputNumber : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementInputString

    public partial interface IDBManagementInputStringSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementInputStringSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementInputString : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementInputString : IEventCommandInternal
    {
    }

    #endregion

    #region DBManagementOutput

    public partial interface IDBManagementOutputSettings : IEventCommandSettings
    {
    }

    public partial record DBManagementOutputSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDBManagementOutput : IReadOnlyEventCommand
    {
    }

    public partial class DBManagementOutput : IEventCommandInternal
    {
    }

    #endregion

    #region DebugText

    public partial interface IDebugTextSettings : IEventCommandSettings
    {
    }

    public partial record DebugTextSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDebugText : IReadOnlyEventCommand
    {
    }

    public partial class DebugText : IEventCommandInternal
    {
    }

    #endregion

    #region DeviceInputControl

    public partial interface IDeviceInputControlSettings : IEventCommandSettings
    {
    }

    public partial record DeviceInputControlSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDeviceInputControl : IReadOnlyEventCommand
    {
    }

    public partial class DeviceInputControl : IEventCommandInternal
    {
    }

    #endregion

    #region Download

    public partial interface IDownloadSettings : IEventCommandSettings
    {
    }

    public partial record DownloadSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyDownload : IReadOnlyEventCommand
    {
    }

    public partial class Download : IEventCommandInternal
    {
    }

    #endregion

    #region EraseEvent

    public partial interface IEraseEventSettings : IEventCommandSettings
    {
    }

    public partial record EraseEventSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyEraseEvent : IReadOnlyEventCommand
    {
    }

    public partial class EraseEvent : IEventCommandInternal
    {
    }

    #endregion

    #region ExecutionTransition

    public partial interface IExecutionTransitionSettings : IEventCommandSettings
    {
    }

    public partial record ExecutionTransitionSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyExecutionTransition : IReadOnlyEventCommand
    {
    }

    public partial class ExecutionTransition : IEventCommandInternal
    {
    }

    #endregion

    #region ForceExitEvent

    public partial interface IForceExitEventSettings : IEventCommandSettings
    {
    }

    public partial record ForceExitEventSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyForceExitEvent : IReadOnlyEventCommand
    {
    }

    public partial class ForceExitEvent : IEventCommandInternal
    {
    }

    #endregion

    #region ForkEnd

    public partial interface IForkEndSettings : IEventCommandSettings
    {
    }

    public partial record ForkEndSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyForkEnd : IReadOnlyEventCommand
    {
    }

    public partial class ForkEnd : IEventCommandInternal
    {
    }

    #endregion

    #region ForkStart

    public partial interface IForkStartSettings : IEventCommandSettings
    {
    }

    public partial record ForkStartSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyForkStart : IReadOnlyEventCommand
    {
    }

    public partial class ForkStart : IEventCommandInternal
    {
    }

    #endregion

    #region GameEnd

    public partial interface IGameEndSettings : IEventCommandSettings
    {
    }

    public partial record GameEndSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyGameEnd : IReadOnlyEventCommand
    {
    }

    public partial class GameEnd : IEventCommandInternal
    {
    }

    #endregion

    #region GoToTitleScreen

    public partial interface IGoToTitleScreenSettings : IEventCommandSettings
    {
    }

    public partial record GoToTitleScreenSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyGoToTitleScreen : IReadOnlyEventCommand
    {
    }

    public partial class GoToTitleScreen : IEventCommandInternal
    {
    }

    #endregion

    #region HaltNonPictureUpdate

    public partial interface IHaltNonPictureUpdateSettings : IEventCommandSettings
    {
    }

    public partial record HaltNonPictureUpdateSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyHaltNonPictureUpdate : IReadOnlyEventCommand
    {
    }

    public partial class HaltNonPictureUpdate : IEventCommandInternal
    {
    }

    #endregion

    #region JumpToLabel

    public partial interface IJumpToLabelSettings : IEventCommandSettings
    {
    }

    public partial record JumpToLabelSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyJumpToLabel : IReadOnlyEventCommand
    {
    }

    public partial class JumpToLabel : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputAutoBasic

    public partial interface IKeyInputAutoBasicSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputAutoBasicSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputAutoBasic : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputAutoBasic : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputAutoKeyboard

    public partial interface IKeyInputAutoKeyboardSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputAutoKeyboardSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputAutoKeyboard : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputAutoKeyboard : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputAutoMouse

    public partial interface IKeyInputAutoMouseSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputAutoMouseSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputAutoMouse : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputAutoMouse : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputBasic

    public partial interface IKeyInputBasicSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputBasicSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputBasic : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputBasic : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputKeyboard

    public partial interface IKeyInputKeyboardSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputKeyboardSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputKeyboard : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputKeyboard : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputMouse

    public partial interface IKeyInputMouseSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputMouseSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputMouse : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputMouse : IEventCommandInternal
    {
    }

    #endregion

    #region KeyInputPad

    public partial interface IKeyInputPadSettings : IEventCommandSettings
    {
    }

    public partial record KeyInputPadSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyKeyInputPad : IReadOnlyEventCommand
    {
    }

    public partial class KeyInputPad : IEventCommandInternal
    {
    }

    #endregion

    #region Load

    public partial interface ILoadSettings : IEventCommandSettings
    {
    }

    public partial record LoadSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoad : IReadOnlyEventCommand
    {
    }

    public partial class Load : IEventCommandInternal
    {
    }

    #endregion

    #region LoadSpecificSaveData

    public partial interface ILoadSpecificSaveDataSettings : IEventCommandSettings
    {
    }

    public partial record LoadSpecificSaveDataSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoadSpecificSaveData : IReadOnlyEventCommand
    {
    }

    public partial class LoadSpecificSaveData : IEventCommandInternal
    {
    }

    #endregion

    #region LoopBreak

    public partial interface ILoopBreakSettings : IEventCommandSettings
    {
    }

    public partial record LoopBreakSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoopBreak : IReadOnlyEventCommand
    {
    }

    public partial class LoopBreak : IEventCommandInternal
    {
    }

    #endregion

    #region LoopContinue

    public partial interface ILoopContinueSettings : IEventCommandSettings
    {
    }

    public partial record LoopContinueSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoopContinue : IReadOnlyEventCommand
    {
    }

    public partial class LoopContinue : IEventCommandInternal
    {
    }

    #endregion

    #region LoopEnd

    public partial interface ILoopEndSettings : IEventCommandSettings
    {
    }

    public partial record LoopEndSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoopEnd : IReadOnlyEventCommand
    {
    }

    public partial class LoopEnd : IEventCommandInternal
    {
    }

    #endregion

    #region LoopFiniteStart

    public partial interface ILoopFiniteStartSettings : IEventCommandSettings
    {
    }

    public partial record LoopFiniteStartSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoopFiniteStart : IReadOnlyEventCommand
    {
    }

    public partial class LoopFiniteStart : IEventCommandInternal
    {
    }

    #endregion

    #region LoopInfiniteStart

    public partial interface ILoopInfiniteStartSettings : IEventCommandSettings
    {
    }

    public partial record LoopInfiniteStartSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyLoopInfiniteStart : IReadOnlyEventCommand
    {
    }

    public partial class LoopInfiniteStart : IEventCommandInternal
    {
    }

    #endregion

    #region MapEffectShake

    public partial interface IMapEffectShakeSettings : IEventCommandSettings
    {
    }

    public partial record MapEffectShakeSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyMapEffectShake : IReadOnlyEventCommand
    {
    }

    public partial class MapEffectShake : IEventCommandInternal
    {
    }

    #endregion

    #region MapEffectZoom

    public partial interface IMapEffectZoomSettings : IEventCommandSettings
    {
    }

    public partial record MapEffectZoomSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyMapEffectZoom : IReadOnlyEventCommand
    {
    }

    public partial class MapEffectZoom : IEventCommandInternal
    {
    }

    #endregion

    #region Message

    public partial interface IMessageSettings : IEventCommandSettings
    {
    }

    public partial record MessageSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyMessage : IReadOnlyEventCommand
    {
    }

    public partial class Message : IEventCommandInternal
    {
    }

    #endregion

    #region MoveDuringEventsOff

    public partial interface IMoveDuringEventsOffSettings : IEventCommandSettings
    {
    }

    public partial record MoveDuringEventsOffSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyMoveDuringEventsOff : IReadOnlyEventCommand
    {
    }

    public partial class MoveDuringEventsOff : IEventCommandInternal
    {
    }

    #endregion

    #region MoveDuringEventsOn

    public partial interface IMoveDuringEventsOnSettings : IEventCommandSettings
    {
    }

    public partial record MoveDuringEventsOnSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyMoveDuringEventsOn : IReadOnlyEventCommand
    {
    }

    public partial class MoveDuringEventsOn : IEventCommandInternal
    {
    }

    #endregion

    #region MoveRoute

    public partial interface IMoveRouteSettings : IEventCommandSettings
    {
    }

    public partial record MoveRouteSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyMoveRoute : IReadOnlyEventCommand
    {
    }

    public partial class MoveRoute : IEventCommandInternal
    {
    }

    #endregion

    #region OverwriteMapChips

    public partial interface IOverwriteMapChipsSettings : IEventCommandSettings
    {
    }

    public partial record OverwriteMapChipsSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyOverwriteMapChips : IReadOnlyEventCommand
    {
    }

    public partial class OverwriteMapChips : IEventCommandInternal
    {
    }

    #endregion

    #region PartyGraphicInsert

    public partial interface IPartyGraphicInsertSettings : IEventCommandSettings
    {
    }

    public partial record PartyGraphicInsertSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPartyGraphicInsert : IReadOnlyEventCommand
    {
    }

    public partial class PartyGraphicInsert : IEventCommandInternal
    {
    }

    #endregion

    #region PartyGraphicRemove

    public partial interface IPartyGraphicRemoveSettings : IEventCommandSettings
    {
    }

    public partial record PartyGraphicRemoveSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPartyGraphicRemove : IReadOnlyEventCommand
    {
    }

    public partial class PartyGraphicRemove : IEventCommandInternal
    {
    }

    #endregion

    #region PartyGraphicRemoveGraphic

    public partial interface IPartyGraphicRemoveGraphicSettings : IEventCommandSettings
    {
    }

    public partial record PartyGraphicRemoveGraphicSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPartyGraphicRemoveGraphic : IReadOnlyEventCommand
    {
    }

    public partial class PartyGraphicRemoveGraphic : IEventCommandInternal
    {
    }

    #endregion

    #region PartyGraphicReplace

    public partial interface IPartyGraphicReplaceSettings : IEventCommandSettings
    {
    }

    public partial record PartyGraphicReplaceSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPartyGraphicReplace : IReadOnlyEventCommand
    {
    }

    public partial class PartyGraphicReplace : IEventCommandInternal
    {
    }

    #endregion

    #region PartyGraphicSpecial

    public partial interface IPartyGraphicSpecialSettings : IEventCommandSettings
    {
    }

    public partial record PartyGraphicSpecialSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPartyGraphicSpecial : IReadOnlyEventCommand
    {
    }

    public partial class PartyGraphicSpecial : IEventCommandInternal
    {
    }

    #endregion

    #region PictureDelayReset

    public partial interface IPictureDelayResetSettings : IEventCommandSettings
    {
    }

    public partial record PictureDelayResetSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureDelayReset : IReadOnlyEventCommand
    {
    }

    public partial class PictureDelayReset : IEventCommandInternal
    {
    }

    #endregion

    #region PictureEffect

    public partial interface IPictureEffectSettings : IEventCommandSettings
    {
    }

    public partial record PictureEffectSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureEffect : IReadOnlyEventCommand
    {
    }

    public partial class PictureEffect : IEventCommandInternal
    {
    }

    #endregion

    #region PictureErase

    public partial interface IPictureEraseSettings : IEventCommandSettings
    {
    }

    public partial record PictureEraseSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureErase : IReadOnlyEventCommand
    {
    }

    public partial class PictureErase : IEventCommandInternal
    {
    }

    #endregion

    #region PictureMove

    public partial interface IPictureMoveSettings : IEventCommandSettings
    {
    }

    public partial record PictureMoveSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureMove : IReadOnlyEventCommand
    {
    }

    public partial class PictureMove : IEventCommandInternal
    {
    }

    #endregion

    #region PictureShowLoadFileDirect

    public partial interface IPictureShowLoadFileDirectSettings : IEventCommandSettings
    {
    }

    public partial record PictureShowLoadFileDirectSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureShowLoadFileDirect : IReadOnlyEventCommand
    {
    }

    public partial class PictureShowLoadFileDirect : IEventCommandInternal
    {
    }

    #endregion

    #region PictureShowLoadFileVariable

    public partial interface IPictureShowLoadFileVariableSettings : IEventCommandSettings
    {
    }

    public partial record PictureShowLoadFileVariableSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureShowLoadFileVariable : IReadOnlyEventCommand
    {
    }

    public partial class PictureShowLoadFileVariable : IEventCommandInternal
    {
    }

    #endregion

    #region PictureShowSimpleWindowDirect

    public partial interface IPictureShowSimpleWindowDirectSettings : IEventCommandSettings
    {
    }

    public partial record PictureShowSimpleWindowDirectSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureShowSimpleWindowDirect : IReadOnlyEventCommand
    {
    }

    public partial class PictureShowSimpleWindowDirect : IEventCommandInternal
    {
    }

    #endregion

    #region PictureShowSimpleWindowVariable

    public partial interface IPictureShowSimpleWindowVariableSettings : IEventCommandSettings
    {
    }

    public partial record PictureShowSimpleWindowVariableSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureShowSimpleWindowVariable : IReadOnlyEventCommand
    {
    }

    public partial class PictureShowSimpleWindowVariable : IEventCommandInternal
    {
    }

    #endregion

    #region PictureShowString

    public partial interface IPictureShowStringSettings : IEventCommandSettings
    {
    }

    public partial record PictureShowStringSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPictureShowString : IReadOnlyEventCommand
    {
    }

    public partial class PictureShowString : IEventCommandInternal
    {
    }

    #endregion

    #region PreparationTransition

    public partial interface IPreparationTransitionSettings : IEventCommandSettings
    {
    }

    public partial record PreparationTransitionSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyPreparationTransition : IReadOnlyEventCommand
    {
    }

    public partial class PreparationTransition : IEventCommandInternal
    {
    }

    #endregion

    #region ResumeNonPictureUpdate

    public partial interface IResumeNonPictureUpdateSettings : IEventCommandSettings
    {
    }

    public partial record ResumeNonPictureUpdateSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyResumeNonPictureUpdate : IReadOnlyEventCommand
    {
    }

    public partial class ResumeNonPictureUpdate : IEventCommandInternal
    {
    }

    #endregion

    #region Save

    public partial interface ISaveSettings : IEventCommandSettings
    {
    }

    public partial record SaveSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySave : IReadOnlyEventCommand
    {
    }

    public partial class Save : IEventCommandInternal
    {
    }

    #endregion

    #region SaveSpecificSaveData

    public partial interface ISaveSpecificSaveDataSettings : IEventCommandSettings
    {
    }

    public partial record SaveSpecificSaveDataSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySaveSpecificSaveData : IReadOnlyEventCommand
    {
    }

    public partial class SaveSpecificSaveData : IEventCommandInternal
    {
    }

    #endregion

    #region ScrollScreen

    public partial interface IScrollScreenSettings : IEventCommandSettings
    {
    }

    public partial record ScrollScreenSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyScrollScreen : IReadOnlyEventCommand
    {
    }

    public partial class ScrollScreen : IEventCommandInternal
    {
    }

    #endregion

    #region SetLabel

    public partial interface ISetLabelSettings : IEventCommandSettings
    {
    }

    public partial record SetLabelSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetLabel : IReadOnlyEventCommand
    {
    }

    public partial class SetLabel : IEventCommandInternal
    {
    }

    #endregion

    #region SetStringKeyboardInput

    public partial interface ISetStringKeyboardInputSettings : IEventCommandSettings
    {
    }

    public partial record SetStringKeyboardInputSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetStringKeyboardInput : IReadOnlyEventCommand
    {
    }

    public partial class SetStringKeyboardInput : IEventCommandInternal
    {
    }

    #endregion

    #region SetStringManual

    public partial interface ISetStringManualSettings : IEventCommandSettings
    {
    }

    public partial record SetStringManualSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetStringManual : IReadOnlyEventCommand
    {
    }

    public partial class SetStringManual : IEventCommandInternal
    {
    }

    #endregion

    #region SetStringReferVar

    public partial interface ISetStringReferVarSettings : IEventCommandSettings
    {
    }

    public partial record SetStringReferVarSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetStringReferVar : IReadOnlyEventCommand
    {
    }

    public partial class SetStringReferVar : IEventCommandInternal
    {
    }

    #endregion

    #region SetStringStringVar

    public partial interface ISetStringStringVarSettings : IEventCommandSettings
    {
    }

    public partial record SetStringStringVarSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetStringStringVar : IReadOnlyEventCommand
    {
    }

    public partial class SetStringStringVar : IEventCommandInternal
    {
    }

    #endregion

    #region SetVariable

    public partial interface ISetVariableSettings : IEventCommandSettings
    {
    }

    public partial record SetVariableSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetVariable : IReadOnlyEventCommand
    {
    }

    public partial class SetVariable : IEventCommandInternal
    {
    }

    #endregion

    #region SetVariableChangeableDB

    public partial interface ISetVariableChangeableDBSettings : IEventCommandSettings
    {
    }

    public partial record SetVariableChangeableDBSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetVariableChangeableDB : IReadOnlyEventCommand
    {
    }

    public partial class SetVariableChangeableDB : IEventCommandInternal
    {
    }

    #endregion

    #region SetVariablePlusChara

    public partial interface ISetVariablePlusCharaSettings : IEventCommandSettings
    {
    }

    public partial record SetVariablePlusCharaSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetVariablePlusChara : IReadOnlyEventCommand
    {
    }

    public partial class SetVariablePlusChara : IEventCommandInternal
    {
    }

    #endregion

    #region SetVariablePlusEtc

    public partial interface ISetVariablePlusEtcSettings : IEventCommandSettings
    {
    }

    public partial record SetVariablePlusEtcSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetVariablePlusEtc : IReadOnlyEventCommand
    {
    }

    public partial class SetVariablePlusEtc : IEventCommandInternal
    {
    }

    #endregion

    #region SetVariablePlusPicture

    public partial interface ISetVariablePlusPictureSettings : IEventCommandSettings
    {
    }

    public partial record SetVariablePlusPictureSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetVariablePlusPicture : IReadOnlyEventCommand
    {
    }

    public partial class SetVariablePlusPicture : IEventCommandInternal
    {
    }

    #endregion

    #region SetVariablePlusPosition

    public partial interface ISetVariablePlusPositionSettings : IEventCommandSettings
    {
    }

    public partial record SetVariablePlusPositionSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySetVariablePlusPosition : IReadOnlyEventCommand
    {
    }

    public partial class SetVariablePlusPosition : IEventCommandInternal
    {
    }

    #endregion

    #region SoundPlayback

    public partial interface ISoundPlaybackSettings : IEventCommandSettings
    {
    }

    public partial record SoundPlaybackSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySoundPlayback : IReadOnlyEventCommand
    {
    }

    public partial class SoundPlayback : IEventCommandInternal
    {
    }

    #endregion

    #region SoundPreload

    public partial interface ISoundPreloadSettings : IEventCommandSettings
    {
    }

    public partial record SoundPreloadSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySoundPreload : IReadOnlyEventCommand
    {
    }

    public partial class SoundPreload : IEventCommandInternal
    {
    }

    #endregion

    #region SoundReleaseAll

    public partial interface ISoundReleaseAllSettings : IEventCommandSettings
    {
    }

    public partial record SoundReleaseAllSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySoundReleaseAll : IReadOnlyEventCommand
    {
    }

    public partial class SoundReleaseAll : IEventCommandInternal
    {
    }

    #endregion

    #region SoundReleaseManual

    public partial interface ISoundReleaseManualSettings : IEventCommandSettings
    {
    }

    public partial record SoundReleaseManualSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySoundReleaseManual : IReadOnlyEventCommand
    {
    }

    public partial class SoundReleaseManual : IEventCommandInternal
    {
    }

    #endregion

    #region SpecialCheckPoint

    public partial interface ISpecialCheckPointSettings : IEventCommandSettings
    {
    }

    public partial record SpecialCheckPointSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySpecialCheckPoint : IReadOnlyEventCommand
    {
    }

    public partial class SpecialCheckPoint : IEventCommandInternal
    {
    }

    #endregion

    #region StandardKeyInputControl

    public partial interface IStandardKeyInputControlSettings : IEventCommandSettings
    {
    }

    public partial record StandardKeyInputControlSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyStandardKeyInputControl : IReadOnlyEventCommand
    {
    }

    public partial class StandardKeyInputControl : IEventCommandInternal
    {
    }

    #endregion

    #region StopForceMessage

    public partial interface IStopForceMessageSettings : IEventCommandSettings
    {
    }

    public partial record StopForceMessageSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyStopForceMessage : IReadOnlyEventCommand
    {
    }

    public partial class StopForceMessage : IEventCommandInternal
    {
    }

    #endregion

    #region SwitchChipSet

    public partial interface ISwitchChipSetSettings : IEventCommandSettings
    {
    }

    public partial record SwitchChipSetSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySwitchChipSet : IReadOnlyEventCommand
    {
    }

    public partial class SwitchChipSet : IEventCommandInternal
    {
    }

    #endregion

    #region SyntheticVoice

    public partial interface ISyntheticVoiceSettings : IEventCommandSettings
    {
    }

    public partial record SyntheticVoiceSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlySyntheticVoice : IReadOnlyEventCommand
    {
    }

    public partial class SyntheticVoice : IEventCommandInternal
    {
    }

    #endregion

    #region TransferDestination

    public partial interface ITransferDestinationSettings : IEventCommandSettings
    {
    }

    public partial record TransferDestinationSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyTransferDestination : IReadOnlyEventCommand
    {
    }

    public partial class TransferDestination : IEventCommandInternal
    {
    }

    #endregion

    #region TransferSavedPosition

    public partial interface ITransferSavedPositionSettings : IEventCommandSettings
    {
    }

    public partial record TransferSavedPositionSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyTransferSavedPosition : IReadOnlyEventCommand
    {
    }

    public partial class TransferSavedPosition : IEventCommandInternal
    {
    }

    #endregion

    #region TransitionWithOption

    public partial interface ITransitionWithOptionSettings : IEventCommandSettings
    {
    }

    public partial record TransitionWithOptionSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyTransitionWithOption : IReadOnlyEventCommand
    {
    }

    public partial class TransitionWithOption : IEventCommandInternal
    {
    }

    #endregion

    #region Unknown

    public partial interface IUnknownSettings : IEventCommandSettings
    {
    }

    public partial record UnknownSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyUnknown : IReadOnlyEventCommand
    {
    }

    public partial class Unknown : IEventCommandInternal
    {
    }

    #endregion

    #region WaitEventCommand

    public partial interface IWaitEventCommandSettings : IEventCommandSettings
    {
    }

    public partial record WaitEventCommandSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyWaitEventCommand : IReadOnlyEventCommand
    {
    }

    public partial class WaitEventCommand : IEventCommandInternal
    {
    }

    #endregion

    #region WaitForMovement

    public partial interface IWaitForMovementSettings : IEventCommandSettings
    {
    }

    public partial record WaitForMovementSettings : IEventCommandSettingsWritable
    {
    }

    public partial class ReadOnlyWaitForMovement : IReadOnlyEventCommand
    {
    }

    public partial class WaitForMovement : IEventCommandInternal
    {
    }

    #endregion
}
