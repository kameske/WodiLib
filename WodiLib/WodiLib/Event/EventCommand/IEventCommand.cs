// ========================================
// Project Name : WodiLib
// File Name    : IEventCommand.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.ComponentModel;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     【読取専用】イベントコマンドインタフェース
    /// </summary>
    /// <remarks>
    ///     <see cref="ReadOnlyBlank"/>,
    ///     <see cref="ReadOnlyBreakChoiceForce"/>,
    ///     <see cref="ReadOnlyCallCommonEventById"/>,
    ///     <see cref="ReadOnlyCallCommonEventByName"/>,
    ///     <see cref="ReadOnlyChangeMapChipConfig"/>,
    ///     <see cref="ReadOnlyChangeScreenColor"/>,
    ///     <see cref="ReadOnlyCharacterEffect"/>,
    ///     <see cref="ReadOnlyCheckPoint"/>,
    ///     <see cref="ReadOnlyChoiceStart"/>,
    ///     <see cref="ReadOnlyChoiceStartForkingCancel"/>,
    ///     <see cref="ReadOnlyChoiceStartForkingForceExit"/>,
    ///     <see cref="ReadOnlyChoiceStartForkingLeftKey"/>,
    ///     <see cref="ReadOnlyChoiceStartForkingRightKey"/>,
    ///     <see cref="ReadOnlyClearDebugText"/>,
    ///     <see cref="ReadOnlyComment"/>,
    ///     <see cref="ReadOnlyCommonEventReserve"/>,
    ///     <see cref="ReadOnlyConditionElse"/>,
    ///     <see cref="ReadOnlyConditionNumberStart"/>,
    ///     <see cref="ReadOnlyConditionStringStart"/>,
    ///     <see cref="ReadOnlyCsvIO"/>,
    ///     <see cref="ReadOnlyDBManagementClearData"/>,
    ///     <see cref="ReadOnlyDBManagementClearField"/>,
    ///     <see cref="ReadOnlyDBManagementGetDataId"/>,
    ///     <see cref="ReadOnlyDBManagementGetDataLength"/>,
    ///     <see cref="ReadOnlyDBManagementGetDataName"/>,
    ///     <see cref="ReadOnlyDBManagementGetFieldId"/>,
    ///     <see cref="ReadOnlyDBManagementGetFieldLength"/>,
    ///     <see cref="ReadOnlyDBManagementGetFieldName"/>,
    ///     <see cref="ReadOnlyDBManagementGetTypeId"/>,
    ///     <see cref="ReadOnlyDBManagementGetTypeName"/>,
    ///     <see cref="ReadOnlyDBManagementInputNumber"/>,
    ///     <see cref="ReadOnlyDBManagementInputString"/>,
    ///     <see cref="ReadOnlyDBManagementOutput"/>,
    ///     <see cref="ReadOnlyDebugText"/>,
    ///     <see cref="ReadOnlyDeviceInputControl"/>,
    ///     <see cref="ReadOnlyDownload"/>,
    ///     <see cref="ReadOnlyEraseEvent"/>,
    ///     <see cref="ReadOnlyEventCommand"/>,
    ///     <see cref="ReadOnlyExecutionTransition"/>,
    ///     <see cref="ReadOnlyForceExitEvent"/>,
    ///     <see cref="ReadOnlyForkEnd"/>,
    ///     <see cref="ReadOnlyForkStart"/>,
    ///     <see cref="ReadOnlyGameEnd"/>,
    ///     <see cref="ReadOnlyGoToTitleScreen"/>,
    ///     <see cref="ReadOnlyHaltNonPictureUpdate"/>,
    ///     <see cref="ReadOnlyJumpToLabel"/>,
    ///     <see cref="ReadOnlyKeyInputAutoBasic"/>,
    ///     <see cref="ReadOnlyKeyInputAutoKeyboard"/>,
    ///     <see cref="ReadOnlyKeyInputAutoMouse"/>,
    ///     <see cref="ReadOnlyKeyInputBasic"/>,
    ///     <see cref="ReadOnlyKeyInputKeyboard"/>,
    ///     <see cref="ReadOnlyKeyInputMouse"/>,
    ///     <see cref="ReadOnlyKeyInputPad"/>,
    ///     <see cref="ReadOnlyLoad"/>,
    ///     <see cref="ReadOnlyLoadSpecificSaveData"/>,
    ///     <see cref="ReadOnlyLoopBreak"/>,
    ///     <see cref="ReadOnlyLoopContinue"/>,
    ///     <see cref="ReadOnlyLoopEnd"/>,
    ///     <see cref="ReadOnlyLoopFiniteStart"/>,
    ///     <see cref="ReadOnlyLoopInfiniteStart"/>,
    ///     <see cref="ReadOnlyMapEffectShake"/>,
    ///     <see cref="ReadOnlyMapEffectZoom"/>,
    ///     <see cref="ReadOnlyMessage"/>,
    ///     <see cref="ReadOnlyMoveDuringEventsOff"/>,
    ///     <see cref="ReadOnlyMoveDuringEventsOn"/>,
    ///     <see cref="ReadOnlyMoveRoute"/>,
    ///     <see cref="ReadOnlyOverwriteMapChips"/>,
    ///     <see cref="ReadOnlyPartyGraphicInsert"/>,
    ///     <see cref="ReadOnlyPartyGraphicRemove"/>,
    ///     <see cref="ReadOnlyPartyGraphicRemoveGraphic"/>,
    ///     <see cref="ReadOnlyPartyGraphicReplace"/>,
    ///     <see cref="ReadOnlyPartyGraphicSpecial"/>,
    ///     <see cref="ReadOnlyPictureDelayReset"/>,
    ///     <see cref="ReadOnlyPictureEffect"/>,
    ///     <see cref="ReadOnlyPictureErase"/>,
    ///     <see cref="ReadOnlyPictureMove"/>,
    ///     <see cref="ReadOnlyPictureShowLoadFileDirect"/>,
    ///     <see cref="ReadOnlyPictureShowLoadFileVariable"/>,
    ///     <see cref="ReadOnlyPictureShowSimpleWindowDirect"/>,
    ///     <see cref="ReadOnlyPictureShowSimpleWindowVariable"/>,
    ///     <see cref="ReadOnlyPictureShowString"/>,
    ///     <see cref="ReadOnlyPreparationTransition"/>,
    ///     <see cref="ReadOnlyResumeNonPictureUpdate"/>,
    ///     <see cref="ReadOnlySave"/>,
    ///     <see cref="ReadOnlySaveSpecificSaveData"/>,
    ///     <see cref="ReadOnlyScrollScreen"/>,
    ///     <see cref="ReadOnlySetLabel"/>,
    ///     <see cref="ReadOnlySetStringKeyboardInput"/>,
    ///     <see cref="ReadOnlySetStringManual"/>,
    ///     <see cref="ReadOnlySetStringReferVar"/>,
    ///     <see cref="ReadOnlySetStringStringVar"/>,
    ///     <see cref="ReadOnlySetVariable"/>,
    ///     <see cref="ReadOnlySetVariableChangeableDB"/>,
    ///     <see cref="ReadOnlySetVariablePlusChara"/>,
    ///     <see cref="ReadOnlySetVariablePlusEtc"/>,
    ///     <see cref="ReadOnlySetVariablePlusPicture"/>,
    ///     <see cref="ReadOnlySetVariablePlusPosition"/>,
    ///     <see cref="ReadOnlySoundPlayback"/>,
    ///     <see cref="ReadOnlySoundPreload"/>,
    ///     <see cref="ReadOnlySoundReleaseAll"/>,
    ///     <see cref="ReadOnlySoundReleaseManual"/>,
    ///     <see cref="ReadOnlySpecialCheckPoint"/>,
    ///     <see cref="ReadOnlyStandardKeyInputControl"/>,
    ///     <see cref="ReadOnlyStopForceMessage"/>,
    ///     <see cref="ReadOnlySwitchChipSet"/>,
    ///     <see cref="ReadOnlySyntheticVoice"/>,
    ///     <see cref="ReadOnlyTransferDestination"/>,
    ///     <see cref="ReadOnlyTransferSavedPosition"/>,
    ///     <see cref="ReadOnlyTransitionWithOption"/>,
    ///     <see cref="ReadOnlyUnknown"/>,
    ///     <see cref="ReadOnlyWaitEventCommand"/>
    ///     のいずれかにキャスト可能。
    /// </remarks>
    public partial interface IReadOnlyEventCommand :
        IEventCommandSettings,
        INotifyPropertyChanged,
        IEqualityComparable<IReadOnlyEventCommand>
    {
        /// <summary>数値変数個数</summary>
        byte NumberVariableCount { get; }

        /// <summary>数値変数最小個数</summary>
        byte NumberVariableCountMin { get; }

        /// <summary>文字列変数個数</summary>
        byte StringVariableCount { get; }

        /// <summary>文字列変数最小個数</summary>
        byte StringVariableCountMin { get; }

        /// <summary>すべての数値引数リスト</summary>
        public IEnumerable<int> AllNumberArgs { get; }

        /// <summary>すべての文字列引数リスト</summary>
        public IEnumerable<string> AllStringArgs { get; }

        /// <summary>拡張数値引数リスト</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        ReadOnlyEventCommandExpansionNumberArgList ExpansionNumberArgList { get; }

        /// <summary>拡張文字列引数リスト</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        ReadOnlyEventCommandExpansionStringArgList ExpansionStringArgList { get; }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>数値変数</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        int GetNumberVariable(int index);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>設定値</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        string GetStringVariable(int index);

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>数値変数</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        int GetSafetyNumberVariable(int index);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>設定値</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        string GetSafetyStringVariable(int index);

        /// <summary>
        ///     イベントコードに変換する。
        /// </summary>
        /// <returns>イベントコード文字列</returns>
        string ToEventCodeString();

        /// <summary>
        ///     VersionConfigにセットされたバージョンとイベントコマンドの内容を確認し、
        ///     イベントコマンドの内容が設定バージョンに対応していないものであれば警告ログを出力する。
        /// </summary>
        void OutputVersionWarningLogIfNeed();
    }

    /// <summary>
    ///     イベントコマンドインタフェース
    /// </summary>
    /// <remarks>
    ///     <see cref="Blank"/>,
    ///     <see cref="BreakChoiceForce"/>,
    ///     <see cref="CallCommonEventById"/>,
    ///     <see cref="CallCommonEventByName"/>,
    ///     <see cref="ChangeMapChipConfig"/>,
    ///     <see cref="ChangeScreenColor"/>,
    ///     <see cref="CharacterEffect"/>,
    ///     <see cref="CheckPoint"/>,
    ///     <see cref="ChoiceStart"/>,
    ///     <see cref="ChoiceStartForkingCancel"/>,
    ///     <see cref="ChoiceStartForkingForceExit"/>,
    ///     <see cref="ChoiceStartForkingLeftKey"/>,
    ///     <see cref="ChoiceStartForkingRightKey"/>,
    ///     <see cref="ClearDebugText"/>,
    ///     <see cref="Comment"/>,
    ///     <see cref="CommonEventReserve"/>,
    ///     <see cref="ConditionElse"/>,
    ///     <see cref="ConditionNumberStart"/>,
    ///     <see cref="ConditionStringStart"/>,
    ///     <see cref="CsvIO"/>,
    ///     <see cref="DBManagementClearData"/>,
    ///     <see cref="DBManagementClearField"/>,
    ///     <see cref="DBManagementGetDataId"/>,
    ///     <see cref="DBManagementGetDataLength"/>,
    ///     <see cref="DBManagementGetDataName"/>,
    ///     <see cref="DBManagementGetFieldId"/>,
    ///     <see cref="DBManagementGetFieldLength"/>,
    ///     <see cref="DBManagementGetFieldName"/>,
    ///     <see cref="DBManagementGetTypeId"/>,
    ///     <see cref="DBManagementGetTypeName"/>,
    ///     <see cref="DBManagementInputNumber"/>,
    ///     <see cref="DBManagementInputString"/>,
    ///     <see cref="DBManagementOutput"/>,
    ///     <see cref="DebugText"/>,
    ///     <see cref="DeviceInputControl"/>,
    ///     <see cref="Download"/>,
    ///     <see cref="EraseEvent"/>,
    ///     <see cref="EventCommand"/>,
    ///     <see cref="ExecutionTransition"/>,
    ///     <see cref="ForceExitEvent"/>,
    ///     <see cref="ForkEnd"/>,
    ///     <see cref="ForkStart"/>,
    ///     <see cref="GameEnd"/>,
    ///     <see cref="GoToTitleScreen"/>,
    ///     <see cref="HaltNonPictureUpdate"/>,
    ///     <see cref="JumpToLabel"/>,
    ///     <see cref="KeyInputAutoBasic"/>,
    ///     <see cref="KeyInputAutoKeyboard"/>,
    ///     <see cref="KeyInputAutoMouse"/>,
    ///     <see cref="KeyInputBasic"/>,
    ///     <see cref="KeyInputKeyboard"/>,
    ///     <see cref="KeyInputMouse"/>,
    ///     <see cref="KeyInputPad"/>,
    ///     <see cref="Load"/>,
    ///     <see cref="LoadSpecificSaveData"/>,
    ///     <see cref="LoopBreak"/>,
    ///     <see cref="LoopContinue"/>,
    ///     <see cref="LoopEnd"/>,
    ///     <see cref="LoopFiniteStart"/>,
    ///     <see cref="LoopInfiniteStart"/>,
    ///     <see cref="MapEffectShake"/>,
    ///     <see cref="MapEffectZoom"/>,
    ///     <see cref="Message"/>,
    ///     <see cref="MoveDuringEventsOff"/>,
    ///     <see cref="MoveDuringEventsOn"/>,
    ///     <see cref="MoveRoute"/>,
    ///     <see cref="OverwriteMapChips"/>,
    ///     <see cref="PartyGraphicInsert"/>,
    ///     <see cref="PartyGraphicRemove"/>,
    ///     <see cref="PartyGraphicRemoveGraphic"/>,
    ///     <see cref="PartyGraphicReplace"/>,
    ///     <see cref="PartyGraphicSpecial"/>,
    ///     <see cref="PictureDelayReset"/>,
    ///     <see cref="PictureEffect"/>,
    ///     <see cref="PictureErase"/>,
    ///     <see cref="PictureMove"/>,
    ///     <see cref="PictureShowLoadFileDirect"/>,
    ///     <see cref="PictureShowLoadFileVariable"/>,
    ///     <see cref="PictureShowSimpleWindowDirect"/>,
    ///     <see cref="PictureShowSimpleWindowVariable"/>,
    ///     <see cref="PictureShowString"/>,
    ///     <see cref="PreparationTransition"/>,
    ///     <see cref="ResumeNonPictureUpdate"/>,
    ///     <see cref="Save"/>,
    ///     <see cref="SaveSpecificSaveData"/>,
    ///     <see cref="ScrollScreen"/>,
    ///     <see cref="SetLabel"/>,
    ///     <see cref="SetStringKeyboardInput"/>,
    ///     <see cref="SetStringManual"/>,
    ///     <see cref="SetStringReferVar"/>,
    ///     <see cref="SetStringStringVar"/>,
    ///     <see cref="SetVariable"/>,
    ///     <see cref="SetVariableChangeableDB"/>,
    ///     <see cref="SetVariablePlusChara"/>,
    ///     <see cref="SetVariablePlusEtc"/>,
    ///     <see cref="SetVariablePlusPicture"/>,
    ///     <see cref="SetVariablePlusPosition"/>,
    ///     <see cref="SoundPlayback"/>,
    ///     <see cref="SoundPreload"/>,
    ///     <see cref="SoundReleaseAll"/>,
    ///     <see cref="SoundReleaseManual"/>,
    ///     <see cref="SpecialCheckPoint"/>,
    ///     <see cref="StandardKeyInputControl"/>,
    ///     <see cref="StopForceMessage"/>,
    ///     <see cref="SwitchChipSet"/>,
    ///     <see cref="SyntheticVoice"/>,
    ///     <see cref="TransferDestination"/>,
    ///     <see cref="TransferSavedPosition"/>,
    ///     <see cref="TransitionWithOption"/>,
    ///     <see cref="Unknown"/>,
    ///     <see cref="WaitEventCommand"/>
    ///     のいずれかにキャスト可能。
    /// </remarks>
    public partial interface IEventCommand :
        IReadOnlyEventCommand,
        IEqualityComparable<IEventCommand>
    {
        /// <inheritdoc cref="EventCommand.Indent"/>
        new Indent Indent { get; set; }

        /// <summary>拡張文字列</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットした場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        new string ExpansionString { get; set; }

        /// <summary>拡張数値引数リスト</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        new EventCommandExpansionNumberArgList ExpansionNumberArgList { get; }

        /// <summary>拡張文字列引数リスト</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        new EventCommandExpansionStringArgList ExpansionStringArgList { get; }

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        void SetNumberVariable(int index, int value);

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        void SetStringVariable(int index, string value);

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ設定可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        void SetSafetyNumberVariable(int index, int value);

        /// <summary>
        ///     インデックスを指定して文字列変数を設定する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ設置可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        void SetSafetyStringVariable(int index, string value);
    }

    internal interface IEventCommandInternal : IEventCommand
    {
        /// <summary>
        ///     指定した数値引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合<see langword="true"/></returns>
        bool IsNormalNumberArgIndex(int index);

        /// <summary>
        ///     指定した文字列引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合<see langword="true"/></returns>
        bool IsNormalStringArgIndex(int index);
    }
}
