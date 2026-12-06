using System.Diagnostics.CodeAnalysis;

namespace WodiLib.Event
{
    public partial class EventCommand
    {
        /// <summary>
        ///     <see cref="Blank"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Blank? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="BreakChoiceForce"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            BreakChoiceForce? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="CallCommonEventById"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            CallCommonEventById? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="CallCommonEventByName"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            CallCommonEventByName? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChangeMapChipConfig"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChangeMapChipConfig? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChangeScreenColor"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChangeScreenColor? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="CharacterEffect"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            CharacterEffect? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="CheckPoint"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            CheckPoint? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChoiceStart"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChoiceStart? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChoiceStartForkingCancel"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChoiceStartForkingCancel? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChoiceStartForkingForceExit"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChoiceStartForkingForceExit? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChoiceStartForkingLeftKey"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChoiceStartForkingLeftKey? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ChoiceStartForkingRightKey"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ChoiceStartForkingRightKey? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ClearDebugText"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ClearDebugText? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="Comment"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Comment? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="CommonEventReserve"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            CommonEventReserve? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ConditionElse"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ConditionElse? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ConditionNumberStart"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ConditionNumberStart? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ConditionStringStart"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ConditionStringStart? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="CsvIO"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            CsvIO? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementClearData"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementClearData? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementClearField"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementClearField? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetDataId"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetDataId? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetDataLength"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetDataLength? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetDataName"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetDataName? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetFieldId"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetFieldId? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetFieldLength"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetFieldLength? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetFieldName"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetFieldName? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetTypeId"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetTypeId? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementGetTypeName"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementGetTypeName? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementInputNumber"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementInputNumber? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementInputString"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementInputString? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DBManagementOutput"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DBManagementOutput? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DebugText"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DebugText? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="DeviceInputControl"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            DeviceInputControl? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="Download"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Download? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="EraseEvent"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            EraseEvent? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ExecutionTransition"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ExecutionTransition? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ForceExitEvent"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ForceExitEvent? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ForkEnd"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ForkEnd? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ForkStart"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ForkStart? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="GameEnd"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            GameEnd? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="GoToTitleScreen"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            GoToTitleScreen? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="HaltNonPictureUpdate"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            HaltNonPictureUpdate? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="JumpToLabel"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            JumpToLabel? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputAutoBasic"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputAutoBasic? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputAutoKeyboard"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputAutoKeyboard? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputAutoMouse"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputAutoMouse? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputBasic"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputBasic? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputKeyboard"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputKeyboard? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputMouse"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputMouse? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="KeyInputPad"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            KeyInputPad? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="Load"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Load? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="LoadSpecificSaveData"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            LoadSpecificSaveData? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="LoopBreak"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            LoopBreak? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="LoopContinue"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            LoopContinue? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="LoopEnd"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            LoopEnd? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="LoopFiniteStart"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            LoopFiniteStart? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="LoopInfiniteStart"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            LoopInfiniteStart? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="MapEffectShake"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            MapEffectShake? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="MapEffectZoom"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            MapEffectZoom? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="Message"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Message? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="MoveDuringEventsOff"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            MoveDuringEventsOff? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="MoveDuringEventsOn"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            MoveDuringEventsOn? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="MoveRoute"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            MoveRoute? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="OverwriteMapChips"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            OverwriteMapChips? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PartyGraphicInsert"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PartyGraphicInsert? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PartyGraphicRemove"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PartyGraphicRemove? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PartyGraphicRemoveGraphic"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PartyGraphicRemoveGraphic? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PartyGraphicReplace"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PartyGraphicReplace? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PartyGraphicSpecial"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PartyGraphicSpecial? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureDelayReset"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureDelayReset? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureEffect"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureEffect? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureErase"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureErase? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureMove"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureMove? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureShowLoadFileDirect"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureShowLoadFileDirect? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureShowLoadFileVariable"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureShowLoadFileVariable? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureShowSimpleWindowDirect"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureShowSimpleWindowDirect? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureShowSimpleWindowVariable"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureShowSimpleWindowVariable? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PictureShowString"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PictureShowString? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="PreparationTransition"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            PreparationTransition? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ResumeNonPictureUpdate"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ResumeNonPictureUpdate? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="Save"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Save? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SaveSpecificSaveData"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SaveSpecificSaveData? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="ScrollScreen"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            ScrollScreen? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetLabel"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetLabel? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetStringKeyboardInput"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetStringKeyboardInput? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetStringManual"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetStringManual? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetStringReferVar"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetStringReferVar? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetStringStringVar"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetStringStringVar? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetVariable"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetVariable? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetVariableChangeableDB"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetVariableChangeableDB? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetVariablePlusChara"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetVariablePlusChara? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetVariablePlusEtc"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetVariablePlusEtc? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetVariablePlusPicture"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetVariablePlusPicture? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SetVariablePlusPosition"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SetVariablePlusPosition? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SoundPlayback"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SoundPlayback? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SoundPreload"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SoundPreload? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SoundReleaseAll"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SoundReleaseAll? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SoundReleaseManual"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SoundReleaseManual? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SpecialCheckPoint"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SpecialCheckPoint? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="StandardKeyInputControl"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            StandardKeyInputControl? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="StopForceMessage"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            StopForceMessage? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SwitchChipSet"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SwitchChipSet? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="SyntheticVoice"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            SyntheticVoice? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="TransferDestination"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            TransferDestination? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="TransferSavedPosition"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            TransferSavedPosition? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="TransitionWithOption"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            TransitionWithOption? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="Unknown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            Unknown? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="WaitEventCommand"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            WaitEventCommand? src
        )
            => src is null
                ? null
                : new EventCommand(src);

        /// <summary>
        ///     <see cref="WaitForMovement"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator EventCommand?(
            WaitForMovement? src
        )
            => src is null
                ? null
                : new EventCommand(src);

    }
}
