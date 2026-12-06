// ========================================
// Project Name : WodiLib
// File Name    : EventCommandFactory.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     イベントコマンドFactory
    /// </summary>
    public static class EventCommandFactory
    {
        /// <summary>
        ///     動作指定コマンドプロパティからインスタンスを生成する。
        /// </summary>
        /// <param name="settings">動作指定コマンドプロパティ</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     範囲に制限のある項目に対して制限外の値を指定した場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合、
        ///     または引数で指定された条件に合致するイベントコマンドが存在しない場合。
        /// </exception>
        public static EventCommand CreateFromSettings(IEventCommandSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            if (settings.TryCastBlankSettings(out var blankSettings))
            {
                return new Blank(blankSettings);
            }

            if (settings.TryCastBreakChoiceForceSettings(out var breakChoiceForceSettings))
            {
                return new BreakChoiceForce(breakChoiceForceSettings);
            }

            if (settings.TryCastCallCommonEventByIdSettings(out var callCommonEventByIdSettings))
            {
                return new CallCommonEventById(callCommonEventByIdSettings);
            }

            if (settings.TryCastCallCommonEventByNameSettings(out var callCommonEventByNameSettings))
            {
                return new CallCommonEventByName(callCommonEventByNameSettings);
            }

            if (settings.TryCastChangeMapChipConfigSettings(out var changeMapChipConfigSettings))
            {
                return new ChangeMapChipConfig(changeMapChipConfigSettings);
            }

            if (settings.TryCastChangeScreenColorSettings(out var changeScreenColorSettings))
            {
                return new ChangeScreenColor(changeScreenColorSettings);
            }

            if (settings.TryCastCharacterEffectSettings(out var characterEffectSettings))
            {
                return new CharacterEffect(characterEffectSettings);
            }

            if (settings.TryCastCheckPointSettings(out var checkPointSettings))
            {
                return new CheckPoint(checkPointSettings);
            }

            if (settings.TryCastChoiceStartSettings(out var choiceStartSettings))
            {
                return new ChoiceStart(choiceStartSettings);
            }

            if (settings.TryCastChoiceStartForkingCancelSettings(out var choiceStartForkingCancelSettings))
            {
                return new ChoiceStartForkingCancel(choiceStartForkingCancelSettings);
            }

            if (settings.TryCastChoiceStartForkingForceExitSettings(out var choiceStartForkingForceExitSettings))
            {
                return new ChoiceStartForkingForceExit(choiceStartForkingForceExitSettings);
            }

            if (settings.TryCastChoiceStartForkingLeftKeySettings(out var choiceStartForkingLeftKeySettings))
            {
                return new ChoiceStartForkingLeftKey(choiceStartForkingLeftKeySettings);
            }

            if (settings.TryCastChoiceStartForkingRightKeySettings(out var choiceStartForkingRightKeySettings))
            {
                return new ChoiceStartForkingRightKey(choiceStartForkingRightKeySettings);
            }

            if (settings.TryCastClearDebugTextSettings(out var clearDebugTextSettings))
            {
                return new ClearDebugText(clearDebugTextSettings);
            }

            if (settings.TryCastCommentSettings(out var commentSettings))
            {
                return new Comment(commentSettings);
            }

            if (settings.TryCastCommonEventReserveSettings(out var commonEventReserveSettings))
            {
                return new CommonEventReserve(commonEventReserveSettings);
            }

            if (settings.TryCastConditionElseSettings(out var conditionElseSettings))
            {
                return new ConditionElse(conditionElseSettings);
            }

            if (settings.TryCastConditionNumberStartSettings(out var conditionNumberStartSettings))
            {
                return new ConditionNumberStart(conditionNumberStartSettings);
            }

            if (settings.TryCastConditionStringStartSettings(out var conditionStringStartSettings))
            {
                return new ConditionStringStart(conditionStringStartSettings);
            }

            if (settings.TryCastCsvIOSettings(out var csvIOSettings))
            {
                return new CsvIO(csvIOSettings);
            }

            if (settings.TryCastDBManagementClearDataSettings(out var dBManagementClearDataSettings))
            {
                return new DBManagementClearData(dBManagementClearDataSettings);
            }

            if (settings.TryCastDBManagementClearFieldSettings(out var dBManagementClearFieldSettings))
            {
                return new DBManagementClearField(dBManagementClearFieldSettings);
            }

            if (settings.TryCastDBManagementGetDataIdSettings(out var dBManagementGetDataIdSettings))
            {
                return new DBManagementGetDataId(dBManagementGetDataIdSettings);
            }

            if (settings.TryCastDBManagementGetDataLengthSettings(out var dBManagementGetDataLengthSettings))
            {
                return new DBManagementGetDataLength(dBManagementGetDataLengthSettings);
            }

            if (settings.TryCastDBManagementGetDataNameSettings(out var dBManagementGetDataNameSettings))
            {
                return new DBManagementGetDataName(dBManagementGetDataNameSettings);
            }

            if (settings.TryCastDBManagementGetFieldIdSettings(out var dBManagementGetFieldIdSettings))
            {
                return new DBManagementGetFieldId(dBManagementGetFieldIdSettings);
            }

            if (settings.TryCastDBManagementGetFieldLengthSettings(out var dBManagementGetFieldLengthSettings))
            {
                return new DBManagementGetFieldLength(dBManagementGetFieldLengthSettings);
            }

            if (settings.TryCastDBManagementGetFieldNameSettings(out var dBManagementGetFieldNameSettings))
            {
                return new DBManagementGetFieldName(dBManagementGetFieldNameSettings);
            }

            if (settings.TryCastDBManagementGetTypeIdSettings(out var dBManagementGetTypeIdSettings))
            {
                return new DBManagementGetTypeId(dBManagementGetTypeIdSettings);
            }

            if (settings.TryCastDBManagementGetTypeNameSettings(out var dBManagementGetTypeNameSettings))
            {
                return new DBManagementGetTypeName(dBManagementGetTypeNameSettings);
            }

            if (settings.TryCastDBManagementInputNumberSettings(out var dBManagementInputNumberSettings))
            {
                return new DBManagementInputNumber(dBManagementInputNumberSettings);
            }

            if (settings.TryCastDBManagementInputStringSettings(out var dBManagementInputStringSettings))
            {
                return new DBManagementInputString(dBManagementInputStringSettings);
            }

            if (settings.TryCastDBManagementOutputSettings(out var dBManagementOutputSettings))
            {
                return new DBManagementOutput(dBManagementOutputSettings);
            }

            if (settings.TryCastDebugTextSettings(out var debugTextSettings))
            {
                return new DebugText(debugTextSettings);
            }

            if (settings.TryCastDeviceInputControlSettings(out var deviceInputControlSettings))
            {
                return new DeviceInputControl(deviceInputControlSettings);
            }

            if (settings.TryCastDownloadSettings(out var downloadSettings))
            {
                return new Download(downloadSettings);
            }

            if (settings.TryCastEraseEventSettings(out var eraseEventSettings))
            {
                return new EraseEvent(eraseEventSettings);
            }

            if (settings.TryCastExecutionTransitionSettings(out var executionTransitionSettings))
            {
                return new ExecutionTransition(executionTransitionSettings);
            }

            if (settings.TryCastForceExitEventSettings(out var forceExitEventSettings))
            {
                return new ForceExitEvent(forceExitEventSettings);
            }

            if (settings.TryCastForkEndSettings(out var forkEndSettings))
            {
                return new ForkEnd(forkEndSettings);
            }

            if (settings.TryCastForkStartSettings(out var forkStartSettings))
            {
                return new ForkStart(forkStartSettings);
            }

            if (settings.TryCastGameEndSettings(out var gameEndSettings))
            {
                return new GameEnd(gameEndSettings);
            }

            if (settings.TryCastGoToTitleScreenSettings(out var goToTitleScreenSettings))
            {
                return new GoToTitleScreen(goToTitleScreenSettings);
            }

            if (settings.TryCastHaltNonPictureUpdateSettings(out var haltNonPictureUpdateSettings))
            {
                return new HaltNonPictureUpdate(haltNonPictureUpdateSettings);
            }

            if (settings.TryCastJumpToLabelSettings(out var jumpToLabelSettings))
            {
                return new JumpToLabel(jumpToLabelSettings);
            }

            if (settings.TryCastKeyInputAutoBasicSettings(out var keyInputAutoBasicSettings))
            {
                return new KeyInputAutoBasic(keyInputAutoBasicSettings);
            }

            if (settings.TryCastKeyInputAutoKeyboardSettings(out var keyInputAutoKeyboardSettings))
            {
                return new KeyInputAutoKeyboard(keyInputAutoKeyboardSettings);
            }

            if (settings.TryCastKeyInputAutoMouseSettings(out var keyInputAutoMouseSettings))
            {
                return new KeyInputAutoMouse(keyInputAutoMouseSettings);
            }

            if (settings.TryCastKeyInputBasicSettings(out var keyInputBasicSettings))
            {
                return new KeyInputBasic(keyInputBasicSettings);
            }

            if (settings.TryCastKeyInputKeyboardSettings(out var keyInputKeyboardSettings))
            {
                return new KeyInputKeyboard(keyInputKeyboardSettings);
            }

            if (settings.TryCastKeyInputMouseSettings(out var keyInputMouseSettings))
            {
                return new KeyInputMouse(keyInputMouseSettings);
            }

            if (settings.TryCastKeyInputPadSettings(out var keyInputPadSettings))
            {
                return new KeyInputPad(keyInputPadSettings);
            }

            if (settings.TryCastLoadSettings(out var loadSettings))
            {
                return new Load(loadSettings);
            }

            if (settings.TryCastLoadSpecificSaveDataSettings(out var loadSpecificSaveDataSettings))
            {
                return new LoadSpecificSaveData(loadSpecificSaveDataSettings);
            }

            if (settings.TryCastLoopBreakSettings(out var loopBreakSettings))
            {
                return new LoopBreak(loopBreakSettings);
            }

            if (settings.TryCastLoopContinueSettings(out var loopContinueSettings))
            {
                return new LoopContinue(loopContinueSettings);
            }

            if (settings.TryCastLoopEndSettings(out var loopEndSettings))
            {
                return new LoopEnd(loopEndSettings);
            }

            if (settings.TryCastLoopFiniteStartSettings(out var loopFiniteStartSettings))
            {
                return new LoopFiniteStart(loopFiniteStartSettings);
            }

            if (settings.TryCastLoopInfiniteStartSettings(out var loopInfiniteStartSettings))
            {
                return new LoopInfiniteStart(loopInfiniteStartSettings);
            }

            if (settings.TryCastMapEffectShakeSettings(out var mapEffectShakeSettings))
            {
                return new MapEffectShake(mapEffectShakeSettings);
            }

            if (settings.TryCastMapEffectZoomSettings(out var mapEffectZoomSettings))
            {
                return new MapEffectZoom(mapEffectZoomSettings);
            }

            if (settings.TryCastMessageSettings(out var messageSettings))
            {
                return new Message(messageSettings);
            }

            if (settings.TryCastMoveDuringEventsOffSettings(out var moveDuringEventsOffSettings))
            {
                return new MoveDuringEventsOff(moveDuringEventsOffSettings);
            }

            if (settings.TryCastMoveDuringEventsOnSettings(out var moveDuringEventsOnSettings))
            {
                return new MoveDuringEventsOn(moveDuringEventsOnSettings);
            }

            if (settings.TryCastMoveRouteSettings(out var moveRouteSettings))
            {
                return new MoveRoute(moveRouteSettings);
            }

            if (settings.TryCastOverwriteMapChipsSettings(out var overwriteMapChipsSettings))
            {
                return new OverwriteMapChips(overwriteMapChipsSettings);
            }

            if (settings.TryCastPartyGraphicInsertSettings(out var partyGraphicInsertSettings))
            {
                return new PartyGraphicInsert(partyGraphicInsertSettings);
            }

            if (settings.TryCastPartyGraphicRemoveSettings(out var partyGraphicRemoveSettings))
            {
                return new PartyGraphicRemove(partyGraphicRemoveSettings);
            }

            if (settings.TryCastPartyGraphicRemoveGraphicSettings(out var partyGraphicRemoveGraphicSettings))
            {
                return new PartyGraphicRemoveGraphic(partyGraphicRemoveGraphicSettings);
            }

            if (settings.TryCastPartyGraphicReplaceSettings(out var partyGraphicReplaceSettings))
            {
                return new PartyGraphicReplace(partyGraphicReplaceSettings);
            }

            if (settings.TryCastPartyGraphicSpecialSettings(out var partyGraphicSpecialSettings))
            {
                return new PartyGraphicSpecial(partyGraphicSpecialSettings);
            }

            if (settings.TryCastPictureDelayResetSettings(out var pictureDelayResetSettings))
            {
                return new PictureDelayReset(pictureDelayResetSettings);
            }

            if (settings.TryCastPictureEffectSettings(out var pictureEffectSettings))
            {
                return new PictureEffect(pictureEffectSettings);
            }

            if (settings.TryCastPictureEraseSettings(out var pictureEraseSettings))
            {
                return new PictureErase(pictureEraseSettings);
            }

            if (settings.TryCastPictureMoveSettings(out var pictureMoveSettings))
            {
                return new PictureMove(pictureMoveSettings);
            }

            if (settings.TryCastPictureShowLoadFileDirectSettings(out var pictureShowLoadFileDirectSettings))
            {
                return new PictureShowLoadFileDirect(pictureShowLoadFileDirectSettings);
            }

            if (settings.TryCastPictureShowLoadFileVariableSettings(out var pictureShowLoadFileVariableSettings))
            {
                return new PictureShowLoadFileVariable(pictureShowLoadFileVariableSettings);
            }

            if (settings.TryCastPictureShowSimpleWindowDirectSettings(out var pictureShowSimpleWindowDirectSettings))
            {
                return new PictureShowSimpleWindowDirect(pictureShowSimpleWindowDirectSettings);
            }

            if (settings.TryCastPictureShowSimpleWindowVariableSettings(
                    out var pictureShowSimpleWindowVariableSettings
                ))
            {
                return new PictureShowSimpleWindowVariable(pictureShowSimpleWindowVariableSettings);
            }

            if (settings.TryCastPictureShowStringSettings(out var pictureShowStringSettings))
            {
                return new PictureShowString(pictureShowStringSettings);
            }

            if (settings.TryCastPreparationTransitionSettings(out var preparationTransitionSettings))
            {
                return new PreparationTransition(preparationTransitionSettings);
            }

            if (settings.TryCastResumeNonPictureUpdateSettings(out var resumeNonPictureUpdateSettings))
            {
                return new ResumeNonPictureUpdate(resumeNonPictureUpdateSettings);
            }

            if (settings.TryCastSaveSettings(out var saveSettings))
            {
                return new Save(saveSettings);
            }

            if (settings.TryCastSaveSpecificSaveDataSettings(out var saveSpecificSaveDataSettings))
            {
                return new SaveSpecificSaveData(saveSpecificSaveDataSettings);
            }

            if (settings.TryCastScrollScreenSettings(out var scrollScreenSettings))
            {
                return new ScrollScreen(scrollScreenSettings);
            }

            if (settings.TryCastSetLabelSettings(out var setLabelSettings))
            {
                return new SetLabel(setLabelSettings);
            }

            if (settings.TryCastSetStringKeyboardInputSettings(out var setStringKeyboardInputSettings))
            {
                return new SetStringKeyboardInput(setStringKeyboardInputSettings);
            }

            if (settings.TryCastSetStringManualSettings(out var setStringManualSettings))
            {
                return new SetStringManual(setStringManualSettings);
            }

            if (settings.TryCastSetStringReferVarSettings(out var setStringReferVarSettings))
            {
                return new SetStringReferVar(setStringReferVarSettings);
            }

            if (settings.TryCastSetStringStringVarSettings(out var setStringStringVarSettings))
            {
                return new SetStringStringVar(setStringStringVarSettings);
            }

            if (settings.TryCastSetVariableSettings(out var setVariableSettings))
            {
                return new SetVariable(setVariableSettings);
            }

            if (settings.TryCastSetVariableChangeableDBSettings(out var setVariableChangeableDBSettings))
            {
                return new SetVariableChangeableDB(setVariableChangeableDBSettings);
            }

            if (settings.TryCastSetVariablePlusCharaSettings(out var setVariablePlusCharaSettings))
            {
                return new SetVariablePlusChara(setVariablePlusCharaSettings);
            }

            if (settings.TryCastSetVariablePlusEtcSettings(out var setVariablePlusEtcSettings))
            {
                return new SetVariablePlusEtc(setVariablePlusEtcSettings);
            }

            if (settings.TryCastSetVariablePlusPictureSettings(out var setVariablePlusPictureSettings))
            {
                return new SetVariablePlusPicture(setVariablePlusPictureSettings);
            }

            if (settings.TryCastSetVariablePlusPositionSettings(out var setVariablePlusPositionSettings))
            {
                return new SetVariablePlusPosition(setVariablePlusPositionSettings);
            }

            if (settings.TryCastSoundPlaybackSettings(out var soundPlaybackSettings))
            {
                return new SoundPlayback(soundPlaybackSettings);
            }

            if (settings.TryCastSoundPreloadSettings(out var soundPreloadSettings))
            {
                return new SoundPreload(soundPreloadSettings);
            }

            if (settings.TryCastSoundReleaseAllSettings(out var soundReleaseAllSettings))
            {
                return new SoundReleaseAll(soundReleaseAllSettings);
            }

            if (settings.TryCastSoundReleaseManualSettings(out var soundReleaseManualSettings))
            {
                return new SoundReleaseManual(soundReleaseManualSettings);
            }

            if (settings.TryCastSpecialCheckPointSettings(out var specialCheckPointSettings))
            {
                return new SpecialCheckPoint(specialCheckPointSettings);
            }

            if (settings.TryCastStandardKeyInputControlSettings(out var standardKeyInputControlSettings))
            {
                return new StandardKeyInputControl(standardKeyInputControlSettings);
            }

            if (settings.TryCastStopForceMessageSettings(out var stopForceMessageSettings))
            {
                return new StopForceMessage(stopForceMessageSettings);
            }

            if (settings.TryCastSwitchChipSetSettings(out var switchChipSetSettings))
            {
                return new SwitchChipSet(switchChipSetSettings);
            }

            if (settings.TryCastSyntheticVoiceSettings(out var syntheticVoiceSettings))
            {
                return new SyntheticVoice(syntheticVoiceSettings);
            }

            if (settings.TryCastTransferDestinationSettings(out var transferDestinationSettings))
            {
                return new TransferDestination(transferDestinationSettings);
            }

            if (settings.TryCastTransferSavedPositionSettings(out var transferSavedPositionSettings))
            {
                return new TransferSavedPosition(transferSavedPositionSettings);
            }

            if (settings.TryCastTransitionWithOptionSettings(out var transitionWithOptionSettings))
            {
                return new TransitionWithOption(transitionWithOptionSettings);
            }

            if (settings.TryCastUnknownSettings(out var unknownSettings))
            {
                return new Unknown(unknownSettings);
            }

            if (settings.TryCastWaitEventCommandSettings(out var waitEventCommandSettings))
            {
                return new WaitEventCommand(waitEventCommandSettings);
            }

            if (settings.TryCastWaitForMovementSettings(out var waitForMovementSettings))
            {
                return new WaitForMovement(waitForMovementSettings);
            }

            throw new InvalidOperationException();
        }

        /// <summary>
        ///     データから直接インスタンスを生成する。
        /// </summary>
        /// <param name="intValues">数値引数</param>
        /// <param name="indent">インデント</param>
        /// <param name="strValues">文字列引数</param>
        /// <param name="actionEntry">キャラ動作指定コマンド</param>
        /// <returns>イベントコマンドのインスタンス</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="intValues"/>, <paramref name="indent"/>, <paramref name="strValues"/> が <see langword="null"/> の場合、
        ///     または <paramref name="intValues"/>, <paramref name="strValues"/> に <see langword="null"/> 要素が含まれる場合、
        ///     または イベントコマンド・動作指定 作成時に <paramref name="actionEntry"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     範囲に制限のある項目に対して制限外の値を指定した場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="intValues"/>, <paramref name="strValues"/> の要素数が
        ///     コマンドに必要な最低限の数揃っていない場合。
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     引数で指定された条件に合致するイベントコマンドが存在しない場合。
        /// </exception>
        public static EventCommand CreateRaw(
            IEnumerable<int> intValues,
            Indent indent,
            IEnumerable<string> strValues,
            ActionEntry? actionEntry
        ) => CreateRaw(
            intValues,
            indent,
            strValues,
            "",
            actionEntry
        );


        /// <summary>
        ///     データから直接インスタンスを生成する。
        /// </summary>
        /// <param name="intValues">数値引数</param>
        /// <param name="indent">インデント</param>
        /// <param name="strValues">文字列引数</param>
        /// <param name="expansionString">拡張文字列</param>
        /// <param name="actionEntry">キャラ動作指定コマンド</param>
        /// <returns>イベントコマンドのインスタンス</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="intValues"/>, <paramref name="indent"/>,
        ///     <paramref name="strValues"/>, <paramref name="expansionString"/> が <see langword="null"/> の場合、
        ///     または <paramref name="intValues"/>, <paramref name="strValues"/> に <see langword="null"/> 要素が含まれる場合、
        ///     または イベントコマンド・動作指定 作成時に <paramref name="actionEntry"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     範囲に制限のある項目に対して制限外の値を指定した場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="intValues"/>, <paramref name="strValues"/> の要素数が
        ///     コマンドに必要な最低限の数揃っていない場合。
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     引数で指定された条件に合致するイベントコマンドが存在しない場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public static EventCommand CreateRaw(
            IEnumerable<int> intValues,
            Indent indent,
            IEnumerable<string> strValues,
            string expansionString,
            ActionEntry? actionEntry
        )
        {
            // 引数チェック
            ThrowHelper.ValidateArgumentNotNull(intValues is null, nameof(intValues));
            var intValueArray = intValues.ToArray();
            ThrowHelper.ValidateArgumentItemsHasNotNull(intValueArray.HasNullItem(), nameof(intValues));
            ThrowHelper.ValidateArgumentNotNull(strValues is null, nameof(strValues));
            var strValueArray = strValues.ToArray();
            ThrowHelper.ValidateArgumentItemsHasNotNull(strValueArray.HasNullItem(), nameof(strValues));
            ThrowHelper.ValidateArgumentNotNull(indent is null, nameof(indent));
            ThrowHelper.ValidateArgumentNotNull(expansionString is null, nameof(expansionString));

            const string failSearchMessage = "条件に合致するイベントコードが見つかりませんでした。";

            // インスタンスを決める
            var instance = DecideEventCommandInstance(intValueArray, failSearchMessage);

            // 数値引数と文字列引数、インデント、動作指定コマンドをセットする
            for (var i = 1; i < intValueArray.Length; i++)
            {
                // index0 はイベントコマンドコードなので設定しない
                if (instance.IsNormalNumberArgIndex(i))
                {
                    instance.SetSafetyNumberVariable(i, intValueArray[i]);
                }
                else
                {
                    instance.ExpansionNumberArgList.Add(intValueArray[i]);
                }
            }

            for (var i = 0; i < strValueArray.Length; i++)
            {
                if (instance.IsNormalStringArgIndex(i))
                {
                    instance.SetSafetyStringVariable(i, strValueArray[i]);
                }
                else
                {
                    instance.ExpansionStringArgList.Add(strValueArray[i]);
                }
            }

            // 数値引数・文字列引数の数が最低限の数揃っていない場合エラー
            // 最低限の数はコマンドの状態（数値引数の内容）によって変わるため、引数をセットした後に検証する
            ThrowHelper.ValidateListMinItemCount(
                intValueArray.Length < instance.NumberVariableCountMin,
                nameof(intValues),
                instance.NumberVariableCountMin
            );
            ThrowHelper.ValidateListMinItemCount(
                strValueArray.Length < instance.StringVariableCountMin,
                nameof(strValues),
                instance.StringVariableCountMin
            );

            instance.Indent = (sbyte)indent;
            instance.ExpansionString = expansionString;
            if (instance.TryCastMoveRoute(out var moveRoute))
            {
                moveRoute.ActionEntry = actionEntry ?? new ActionEntry();
            }

            return instance;
        }

        private static EventCommand DecideEventCommandInstance(int[] intValueArray, string failSearchMessage)
        {
            if (intValueArray[0] == EventCommandCode.Blank.Code)
            {
                return new Blank();
            }

            if (intValueArray[0] == EventCommandCode.Message.Code)
            {
                return new Message();
            }

            if (intValueArray[0] == EventCommandCode.Comment.Code)
            {
                return new Comment();
            }

            if (intValueArray[0] == EventCommandCode.DebugText.Code)
            {
                return new DebugText();
            }

            if (intValueArray[0] == EventCommandCode.ClearDebugText.Code)
            {
                return new ClearDebugText();
            }

            if (intValueArray[0] == EventCommandCode.StopForceMessage.Code)
            {
                return new StopForceMessage();
            }

            if (intValueArray[0] == EventCommandCode.ChoiceStart.Code)
            {
                return new ChoiceStart();
            }

            if (intValueArray[0] == EventCommandCode.ChoiceStartForkingNumber.Code)
            {
                return new ForkStart();
            }

            if (intValueArray[0] == EventCommandCode.ChoiceStartForkingEtc.Code)
            {
                var choiceCode = intValueArray[1].ToBytes(Endian.Little)[0];
                if (choiceCode == EventCommandConstant.ChoiceStartForkingEtc.ChoiceCode.LeftKey)
                {
                    return new ChoiceStartForkingLeftKey();
                }

                if (choiceCode == EventCommandConstant.ChoiceStartForkingEtc.ChoiceCode.RightKey)
                {
                    return new ChoiceStartForkingRightKey();
                }

                if (choiceCode == EventCommandConstant.ChoiceStartForkingEtc.ChoiceCode.ForceExit)
                {
                    return new ChoiceStartForkingForceExit();
                }

                throw new ArgumentException(failSearchMessage);
            }

            if (intValueArray[0] == EventCommandCode.ChoiceStartForkingCancel.Code)
            {
                return new ChoiceStartForkingCancel();
            }

            if (intValueArray[0] == EventCommandCode.ForkEnd.Code)
            {
                return new ForkEnd();
            }

            if (intValueArray[0] == EventCommandCode.BreakChoiceForce.Code)
            {
                return new BreakChoiceForce();
            }

            if (intValueArray[0] == EventCommandCode.SetVariable.Code)
            {
                if (intValueArray[1] == SetVariableChangeableDB.LeftSide)
                {
                    return new SetVariableChangeableDB();
                }

                return new SetVariable();
            }

            if (intValueArray[0] == EventCommandCode.DBManagement.Code)
            {
                var dataId = intValueArray[2];
                var itemId = intValueArray[3];
                if (dataId == EventCommandConstant.DBManagement.IdSet.GetTypeX.DataId
                    && itemId == EventCommandConstant.DBManagement.IdSet.GetTypeX.FieldId)
                {
                    var isUseTypeName = (intValueArray[4].ToBytes(Endian.Little)[2]
                                         & EventCommandConstant.DBManagement.UseStringFlg.TypeIdFlagBit)
                                        != 0;
                    return isUseTypeName
                        ? new DBManagementGetTypeId()
                        : new DBManagementGetTypeName();
                }

                if (itemId == EventCommandConstant.DBManagement.IdSet.GetDataX.FieldId)
                {
                    var isUseDataName = (intValueArray[4].ToBytes(Endian.Little)[2]
                                         & EventCommandConstant.DBManagement.UseStringFlg.DataIdFlagBit)
                                        != 0;
                    return isUseDataName
                        ? new DBManagementGetDataId()
                        : new DBManagementGetDataName();
                }

                if (dataId == EventCommandConstant.DBManagement.IdSet.GetFieldX.DataId)
                {
                    var isUseItemName = (intValueArray[4].ToBytes(Endian.Little)[2]
                                         & EventCommandConstant.DBManagement.UseStringFlg.ItemIdFlagBit)
                                        != 0;
                    return isUseItemName
                        ? new DBManagementGetFieldId()
                        : new DBManagementGetFieldName();
                }

                if (dataId == EventCommandConstant.DBManagement.IdSet.GetDataLength.DataId)
                {
                    return new DBManagementGetDataLength();
                }

                if (itemId == EventCommandConstant.DBManagement.IdSet.GetFieldLength.FieldId)
                {
                    return new DBManagementGetFieldLength();
                }

                if (dataId == EventCommandConstant.DBManagement.IdSet.ClearData.DataId)
                {
                    return new DBManagementClearData();
                }

                if (itemId == EventCommandConstant.DBManagement.IdSet.ClearField.FieldId)
                {
                    return new DBManagementClearField();
                }

                var bytes = intValueArray[4].ToBytes(Endian.Little);
                var isInput = (bytes[1] & 0xF0) == 0;
                if (isInput)
                {
                    var inputTypeCode = bytes[0];
                    if (inputTypeCode == DBStringAssignmentOperator.Assign.Code
                        || inputTypeCode == DBStringAssignmentOperator.Addition.Code)
                    {
                        return new DBManagementInputString();
                    }

                    return new DBManagementInputNumber();
                }

                return new DBManagementOutput();
            }

            if (intValueArray[0] == EventCommandCode.CsvIO.Code)
            {
                return new CsvIO();
            }

            if (intValueArray[0] == EventCommandCode.SetString.Code)
            {
                var mode = (byte)(intValueArray[2].ToBytes(Endian.Little)[0] & 0x0F);
                if (mode == EventCommandConstant.SetString.RightSidePropertyCode.Manual)
                {
                    return new SetStringManual();
                }

                if (mode == EventCommandConstant.SetString.RightSidePropertyCode.StringVar)
                {
                    return new SetStringStringVar();
                }

                if (mode == EventCommandConstant.SetString.RightSidePropertyCode.ReferVar)
                {
                    return new SetStringReferVar();
                }

                if (mode == EventCommandConstant.SetString.RightSidePropertyCode.KeyboardInput)
                {
                    return new SetStringKeyboardInput();
                }
            }
            else if (intValueArray[0] == EventCommandCode.SetVariablePlus.Code)
            {
                var execCode = (byte)(intValueArray[2].ToBytes(Endian.Little)[1] & 0xF0);
                if (execCode == EventCommandConstant.SetVariablePlus.ExecCode.Chara)
                {
                    return new SetVariablePlusChara();
                }

                if (execCode == EventCommandConstant.SetVariablePlus.ExecCode.Position)
                {
                    return new SetVariablePlusPosition();
                }

                if (execCode == EventCommandConstant.SetVariablePlus.ExecCode.Etc)
                {
                    return new SetVariablePlusEtc();
                }

                if (execCode == EventCommandConstant.SetVariablePlus.ExecCode.Picture)
                {
                    return new SetVariablePlusPicture();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.ConditionNumberStart.Code)
            {
                return new ConditionNumberStart();
            }
            else if (intValueArray[0] == EventCommandCode.ConditionElse.Code)
            {
                return new ConditionElse();
            }
            else if (intValueArray[0] == EventCommandCode.ConditionStringStart.Code)
            {
                return new ConditionStringStart();
            }
            else if (intValueArray[0] == EventCommandCode.KeyInput.Code)
            {
                var typeCode = (byte)(intValueArray[2].ToBytes(Endian.Little)[1] & 0x0F);
                if (typeCode == EventCommandConstant.KeyInput.Type.Basic)
                {
                    return new KeyInputBasic();
                }

                if (typeCode == EventCommandConstant.KeyInput.Type.Keyboard)
                {
                    return new KeyInputKeyboard();
                }

                if (typeCode == EventCommandConstant.KeyInput.Type.Mouse)
                {
                    return new KeyInputMouse();
                }

                if (typeCode == EventCommandConstant.KeyInput.Type.Pad)
                {
                    return new KeyInputPad();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.KeyInputAuto.Code)
            {
                var typeCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[3] & 0xF0);
                if (typeCode == EventCommandConstant.KeyInputAuto.Type.Basic)
                {
                    return new KeyInputAutoBasic();
                }

                if (typeCode == EventCommandConstant.KeyInputAuto.Type.Keyboard)
                {
                    return new KeyInputAutoKeyboard();
                }

                if (typeCode == EventCommandConstant.KeyInputAuto.Type.Mouse)
                {
                    return new KeyInputAutoMouse();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.StandardKeyInputControl.Code)
            {
                var typeCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[3] & 0xF0);
                if (typeCode == EventCommandConstant.KeyInputControl.TargetCode.Basic)
                {
                    return new StandardKeyInputControl();
                }

                if (typeCode == EventCommandConstant.KeyInputControl.TargetCode.Device)
                {
                    return new DeviceInputControl();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.Picture.Code)
            {
                var execCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[0] & 0x0F);
                if (execCode == EventCommandConstant.PictureShow.ExecCode.Show)
                {
                    var typeCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[0] & 0xF0);
                    if (typeCode == EventCommandConstant.PictureShow.ShowTypeCode.LoadFileDirect)
                    {
                        return new PictureShowLoadFileDirect();
                    }

                    if (typeCode == EventCommandConstant.PictureShow.ShowTypeCode.LoadFileVariable)
                    {
                        return new PictureShowLoadFileVariable();
                    }

                    if (typeCode == EventCommandConstant.PictureShow.ShowTypeCode.String)
                    {
                        return new PictureShowString();
                    }

                    if (typeCode == EventCommandConstant.PictureShow.ShowTypeCode.SimpleWindowDirect)
                    {
                        return new PictureShowSimpleWindowDirect();
                    }

                    if (typeCode == EventCommandConstant.PictureShow.ShowTypeCode.SimpleWindowVariable)
                    {
                        return new PictureShowSimpleWindowVariable();
                    }

                    throw new ArgumentException(failSearchMessage);
                }

                if (execCode == EventCommandConstant.PictureShow.ExecCode.Move)
                {
                    return new PictureMove();
                }

                if (execCode == EventCommandConstant.PictureShow.ExecCode.Erase)
                {
                    return new PictureErase();
                }

                if (execCode == EventCommandConstant.PictureShow.ExecCode.DelayReset)
                {
                    return new PictureDelayReset();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.Effect.Code)
            {
                var targetCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[0] & 0x0F);
                if (targetCode == EventCommandConstant.Effect.TargetCode.Picture)
                {
                    return new PictureEffect();
                }

                if (targetCode == EventCommandConstant.Effect.TargetCode.Chara)
                {
                    return new CharacterEffect();
                }

                if (targetCode == EventCommandConstant.Effect.TargetCode.Map)
                {
                    return new MapEffectZoom();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.MapEffectShake.Code)
            {
                return new MapEffectShake();
            }
            else if (intValueArray[0] == EventCommandCode.ScrollScreen.Code)
            {
                return new ScrollScreen();
            }
            else if (intValueArray[0] == EventCommandCode.ChangeScreenColor.Code)
            {
                return new ChangeScreenColor();
            }
            else if (intValueArray[0] == EventCommandCode.Sound.Code)
            {
                var execCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[0] & 0x0F);
                if (execCode == EventCommandConstant.Sound.ExecCode.Playback)
                {
                    return new SoundPlayback();
                }

                if (execCode == EventCommandConstant.Sound.ExecCode.Preload)
                {
                    return new SoundPreload();
                }

                if (execCode == EventCommandConstant.Sound.ExecCode.ReleaseManual)
                {
                    return new SoundReleaseManual();
                }

                if (execCode == EventCommandConstant.Sound.ExecCode.ReleaseAll)
                {
                    return new SoundReleaseAll();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.Save.Code)
            {
                var execCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[0] & 0x0F);
                if (execCode == EventCommandConstant.SaveLoad.ExecCode.Save)
                {
                    return new Save();
                }

                if (execCode == EventCommandConstant.SaveLoad.ExecCode.Load)
                {
                    return new Load();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.LoadVariable.Code)
            {
                return new LoadSpecificSaveData();
            }
            else if (intValueArray[0] == EventCommandCode.SaveVariable.Code)
            {
                return new SaveSpecificSaveData();
            }
            else if (intValueArray[0] == EventCommandCode.PartyGraphic.Code)
            {
                var execCode = (byte)(intValueArray[1].ToBytes(Endian.Little)[0] & 0x0F);
                if (execCode == EventCommandConstant.PartyGraphic.ExecCode.Remove)
                {
                    return new PartyGraphicRemove();
                }

                if (execCode == EventCommandConstant.PartyGraphic.ExecCode.Insert)
                {
                    return new PartyGraphicInsert();
                }

                if (execCode == EventCommandConstant.PartyGraphic.ExecCode.Replace)
                {
                    return new PartyGraphicReplace();
                }

                if (execCode == EventCommandConstant.PartyGraphic.ExecCode.RemoveGraphic)
                {
                    return new PartyGraphicRemoveGraphic();
                }

                if (execCode == EventCommandConstant.PartyGraphic.ExecCode.Special)
                {
                    return new PartyGraphicSpecial();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else if (intValueArray[0] == EventCommandCode.ChangeMapChipConfig.Code)
            {
                return new ChangeMapChipConfig();
            }
            else if (intValueArray[0] == EventCommandCode.SwitchChipSet.Code)
            {
                return new SwitchChipSet();
            }
            else if (intValueArray[0] == EventCommandCode.OverwriteMapChips.Code)
            {
                return new OverwriteMapChips();
            }
            else if (intValueArray[0] == EventCommandCode.Transfer.Code)
            {
                if (intValueArray[1] != EventCommandConstant.Transfer.UseSavedPosition)
                {
                    return new TransferDestination();
                }

                return new TransferSavedPosition();
            }
            else if (intValueArray[0] == EventCommandCode.SyntheticVoice.Code)
            {
                return new SyntheticVoice();
            }
            else if (intValueArray[0] == EventCommandCode.LoopInfiniteStart.Code)
            {
                return new LoopInfiniteStart();
            }
            else if (intValueArray[0] == EventCommandCode.LoopFiniteStart.Code)
            {
                return new LoopFiniteStart();
            }
            else if (intValueArray[0] == EventCommandCode.LoopEnd.Code)
            {
                return new LoopEnd();
            }
            else if (intValueArray[0] == EventCommandCode.LoopBreak.Code)
            {
                return new LoopBreak();
            }
            else if (intValueArray[0] == EventCommandCode.LoopContinue.Code)
            {
                return new LoopContinue();
            }
            else if (intValueArray[0] == EventCommandCode.PreparationTransition.Code)
            {
                return new PreparationTransition();
            }
            else if (intValueArray[0] == EventCommandCode.ExecutionTransition.Code)
            {
                return new ExecutionTransition();
            }
            else if (intValueArray[0] == EventCommandCode.TransitionWithOption.Code)
            {
                return new TransitionWithOption();
            }
            else if (intValueArray[0] == EventCommandCode.MoveDuringEventsOn.Code)
            {
                return new MoveDuringEventsOn();
            }
            else if (intValueArray[0] == EventCommandCode.MoveDuringEventsOff.Code)
            {
                return new MoveDuringEventsOff();
            }
            else if (intValueArray[0] == EventCommandCode.GoToTitleScreen.Code)
            {
                return new GoToTitleScreen();
            }
            else if (intValueArray[0] == EventCommandCode.GameEnd.Code)
            {
                return new GameEnd();
            }
            else if (intValueArray[0] == EventCommandCode.HaltNonPictureUpdate.Code)
            {
                return new HaltNonPictureUpdate();
            }
            else if (intValueArray[0] == EventCommandCode.ResumeNonPictureUpdate.Code)
            {
                return new ResumeNonPictureUpdate();
            }
            else if (intValueArray[0] == EventCommandCode.ForceExitEvent.Code)
            {
                return new ForceExitEvent();
            }
            else if (intValueArray[0] == EventCommandCode.MoveRoute.Code)
            {
                return new MoveRoute();
            }
            else if (intValueArray[0] == EventCommandCode.WaitForMovement.Code)
            {
                return new WaitForMovement();
            }
            else if (intValueArray[0] == EventCommandCode.EraseEvent.Code)
            {
                return new EraseEvent();
            }
            else if (intValueArray[0] == EventCommandCode.Wait.Code)
            {
                return new WaitEventCommand();
            }
            else if (intValueArray[0] == EventCommandCode.SetLabel.Code)
            {
                return new SetLabel();
            }
            else if (intValueArray[0] == EventCommandCode.JumpToLabel.Code)
            {
                return new JumpToLabel();
            }
            else if (intValueArray[0] == EventCommandCode.CallCommonEventById.Code)
            {
                return new CallCommonEventById();
            }
            else if (intValueArray[0] == EventCommandCode.CallCommonEventByName.Code)
            {
                return new CallCommonEventByName();
            }
            else if (intValueArray[0] == EventCommandCode.CommonEventReserve.Code)
            {
                return new CommonEventReserve();
            }
            else if (intValueArray[0] == EventCommandCode.Download.Code)
            {
                return new Download();
            }
            else if (intValueArray[0] == EventCommandCode.CheckPoint.Code)
            {
                if (intValueArray.Length == 1)
                {
                    // ver2.00より前のチェックポイント
                    return new CheckPoint(
                        new CheckPointSettings
                        {
                            IsBeforeVer2Data = true,
                        }
                    );
                }

                if (intValueArray[1] == EventCommandConstant.CheckPoint.Type.Standard)
                {
                    return new CheckPoint();
                }

                if (intValueArray[1] == EventCommandConstant.CheckPoint.Type.Special)
                {
                    return new SpecialCheckPoint();
                }

                throw new ArgumentException(failSearchMessage);
            }
            else
            {
                return new Unknown(
                    new UnknownSettings
                    {
                        RawEventCommandCode = intValueArray[0],
                    }
                );
            }

            throw new InvalidOperationException(
                ErrorMessage.NotFound("指定されたパラメータに合致するイベントコマンド")
            );
        }

        /// <summary>
        ///     イベントコマンド文字列からインスタンスを生成する。
        /// </summary>
        /// <param name="src">イベントコマンド文字列</param>
        /// <returns>イベントコマンドのインスタンス</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="src"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="src"/> が空文字の場合。
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     <paramref name="src"/> ががイベントコマンド文字列として不適切だった場合。
        /// </exception>
        /// <exception cref="InvalidCastException">
        ///     <paramref name="src"/> に含まれる文字列が不適切だった場合。
        /// </exception>
        [Obsolete("イベントコマンド文字列関連は WodiLib.Project 名前空間に移動させる")]
        public static EventCommand CreateCommandString(string src)
        {
            ThrowHelper.ValidateArgumentNotNull(src is null, nameof(src));

            var parser = new EventCommandStringParser(src);
            parser.Parse();

            // パースした情報でインスタンスを生成
            return CreateRaw(
                parser.NumberArgList,
                parser.Indent,
                parser.StrArgList,
                parser.ExpansionString,
                null
            );
        }
    }
}
