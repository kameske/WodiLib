using System.ComponentModel;

namespace WodiLib.Event
{
    public partial record BlankSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Blank;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record BreakChoiceForceSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.BreakChoiceForce;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CallCommonEventByIdSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.CallCommonEventById;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CallCommonEventByNameSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.CallCommonEventByName;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChangeMapChipConfigSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChangeMapChipConfig;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChangeScreenColorSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChangeScreenColor;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CharacterEffectSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Effect;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CheckPointSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.CheckPoint;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChoiceStartSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChoiceStart;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChoiceStartForkingCancelSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChoiceStartForkingCancel;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChoiceStartForkingForceExitSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChoiceStartForkingEtc;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChoiceStartForkingLeftKeySettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChoiceStartForkingEtc;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ChoiceStartForkingRightKeySettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChoiceStartForkingEtc;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ClearDebugTextSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ClearDebugText;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CommentSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Comment;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CommonEventReserveSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.CommonEventReserve;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ConditionElseSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ConditionElse;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ConditionNumberStartSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ConditionNumberStart;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ConditionStringStartSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ConditionStringStart;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record CsvIOSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.CsvIO;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementClearDataSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementClearFieldSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetDataIdSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetDataLengthSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetDataNameSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetFieldIdSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetFieldLengthSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetFieldNameSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetTypeIdSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementGetTypeNameSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementInputNumberSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementInputStringSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DBManagementOutputSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DBManagement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DebugTextSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DebugText;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DeviceInputControlSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.DeviceInputControl;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record DownloadSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Download;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record EraseEventSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.EraseEvent;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ExecutionTransitionSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ExecutionTransition;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ForceExitEventSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ForceExitEvent;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ForkEndSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ForkEnd;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ForkStartSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ChoiceStartForkingNumber;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record GameEndSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.GameEnd;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record GoToTitleScreenSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.GoToTitleScreen;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record HaltNonPictureUpdateSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.HaltNonPictureUpdate;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record JumpToLabelSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.JumpToLabel;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputAutoBasicSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInputAuto;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputAutoKeyboardSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInputAuto;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputAutoMouseSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInputAuto;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputBasicSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInput;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputKeyboardSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInput;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputMouseSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInput;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record KeyInputPadSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.KeyInput;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoadSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Load;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoadSpecificSaveDataSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.LoadVariable;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoopBreakSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.LoopBreak;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoopContinueSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.LoopContinue;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoopEndSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.LoopEnd;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoopFiniteStartSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.LoopFiniteStart;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record LoopInfiniteStartSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.LoopInfiniteStart;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record MapEffectShakeSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.MapEffectShake;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record MapEffectZoomSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Effect;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record MessageSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Message;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record MoveDuringEventsOffSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.MoveDuringEventsOff;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record MoveDuringEventsOnSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.MoveDuringEventsOn;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record MoveRouteSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.MoveRoute;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record OverwriteMapChipsSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.OverwriteMapChips;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PartyGraphicInsertSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.PartyGraphic;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PartyGraphicRemoveSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.PartyGraphic;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PartyGraphicRemoveGraphicSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.PartyGraphic;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PartyGraphicReplaceSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.PartyGraphic;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PartyGraphicSpecialSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.PartyGraphic;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureDelayResetSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureEffectSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Effect;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureEraseSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureMoveSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureShowLoadFileDirectSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureShowLoadFileVariableSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureShowSimpleWindowDirectSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureShowSimpleWindowVariableSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PictureShowStringSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Picture;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record PreparationTransitionSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.PreparationTransition;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ResumeNonPictureUpdateSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ResumeNonPictureUpdate;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SaveSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Save;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SaveSpecificSaveDataSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SaveVariable;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record ScrollScreenSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.ScrollScreen;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetLabelSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetLabel;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetStringKeyboardInputSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetString;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetStringManualSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetString;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetStringReferVarSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetString;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetStringStringVarSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetString;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetVariableSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetVariable;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetVariableChangeableDBSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetVariable;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetVariablePlusCharaSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetVariablePlus;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetVariablePlusEtcSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetVariablePlus;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetVariablePlusPictureSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetVariablePlus;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SetVariablePlusPositionSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SetVariablePlus;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SoundPlaybackSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Sound;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SoundPreloadSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Sound;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SoundReleaseAllSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Sound;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SoundReleaseManualSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Sound;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SpecialCheckPointSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.CheckPoint;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record StandardKeyInputControlSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.StandardKeyInputControl;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record StopForceMessageSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.StopForceMessage;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SwitchChipSetSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SwitchChipSet;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record SyntheticVoiceSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.SyntheticVoice;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record TransferDestinationSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Transfer;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record TransferSavedPositionSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Transfer;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record TransitionWithOptionSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.TransitionWithOption;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record UnknownSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Unknown;

        /// <inheritdoc/>
        public int RawEventCommandCode { get; set; } = EventCommandCode.Unknown.Code;
    }

    public partial record WaitEventCommandSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.Wait;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }

    public partial record WaitForMovementSettings
    {
        /// <inheritdoc/>
        public EventCommandCode EventCommandCode => EventCommandCode.WaitForMovement;

        /// <inheritdoc/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int RawEventCommandCode => EventCommandCode.Code;
    }
}
