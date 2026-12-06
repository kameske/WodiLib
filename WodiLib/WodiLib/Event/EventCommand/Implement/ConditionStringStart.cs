// ========================================
// Project Name : WodiLib
// File Name    : ConditionStringStart.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・条件（文字列）・始端")]
    public partial class ConditionStringStart
    {
        #region Constants

        #region private

        /// <summary>代入コードシフト係数</summary>
        private const int OperationCodeShift = 24;

        /// <summary>右辺種別シフト係数</summary>
        private const int RightSideFlagShift = 24;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Events

        #region private

        private void OnConditionListCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            SubscribeConditionPropertyChanged();
            NotifyCountChangedIfNeed();
        }

        private void OnConditionPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            // 分岐条件の右辺の指定方法によって数値変数の数が変わる
            NotifyCountChangedIfNeed();
        }

        /// <summary>
        ///     現在の分岐条件すべての変更通知を購読する。
        /// </summary>
        private void SubscribeConditionPropertyChanged()
        {
            subscribedConditions.ForEach(x => x.PropertyChanged -= OnConditionPropertyChanged);
            subscribedConditions.Clear();

            foreach (var condition in conditionList)
            {
                condition.PropertyChanged += OnConditionPropertyChanged;
                subscribedConditions.Add(condition);
            }
        }

        /// <summary>
        ///     分岐数・数値変数の数が変化した場合、その変更を通知する。
        /// </summary>
        private void NotifyCountChangedIfNeed()
        {
            var caseValue = CaseValue;
            if (caseValue != lastCaseValue)
            {
                lastCaseValue = caseValue;
                NotifyPropertyChanged(nameof(CaseValue));
            }

            var numberVariableCount = NumberVariableCount;
            if (numberVariableCount != lastNumberVariableCount)
            {
                lastNumberVariableCount = numberVariableCount;
                NotifyPropertyChanged(nameof(NumberVariableCount));
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte NumberVariableCountMin => 0x03;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => 0x00;

        /// <summary>「上記以外」分岐フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsElseCase
        {
            [Pure] get => isElseCase;
            set => SetField(ref isElseCase, value);
        }

        /// <summary>分岐条件リスト</summary>
        [ImmutableProperty(
            ReturnType = typeof(ReadOnlyConditionStringList)
        )]
        [SettingsProperty(
            ReturnType = typeof(IConditionStringListSettings),
            DefaultValue = "new ConditionStringListSettings()"
        )]
        public ConditionStringList ConditionList => conditionList;

        /// <summary>[Range(1, 15)] 分岐数</summary>
        /// <exception cref="PropertyOutOfRangeException">
        ///     指定範囲以外の値をセットした場合。
        /// </exception>
        [ImmutableProperty]
        public int CaseValue
        {
            [Pure] get => conditionList.Count;
            set
            {
                var min = ConditionStringList.MinCapacity;
                var max = ConditionStringList.MaxCapacity;
                ThrowHelper.ValidatePropertyValueRange(
                    !value.IsBetween(min, max),
                    nameof(CaseValue),
                    value,
                    min,
                    max
                );

                conditionList.AdjustLengthInternal(value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isElseCase;
        private readonly ConditionStringList conditionList;

        /// <summary>変更通知を購読している分岐条件</summary>
        private readonly List<ConditionStringDesc> subscribedConditions = new();

        /// <summary>最後に通知した分岐数</summary>
        private int lastCaseValue;

        /// <summary>最後に通知した数値変数の数</summary>
        private byte lastNumberVariableCount;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public ConditionStringStart(IConditionStringStartSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Indent is null,
                nameof(settings),
                nameof(settings.Indent)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );

            isElseCase = settings.IsElseCase;
            conditionList = new ConditionStringList(settings.ConditionList);

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: GetNumberVariableCount,
                stringVariableCountGetter: GetStringVariableCount,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            lastCaseValue = CaseValue;
            lastNumberVariableCount = NumberVariableCount;

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            conditionList.CollectionChanged += OnConditionListCollectionChanged;
            SubscribeConditionPropertyChanged();
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ConditionStringStart() : this(new ConditionStringStartSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">
        ///     [Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス
        /// </param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, NumberVariableCount - 1),
                nameof(index),
                index,
                0,
                NumberVariableCount - 1
            );

            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                {
                    var byte0 = (byte)((IsElseCase
                                           ? 0x10
                                           : 0x00)
                                       + CaseValue);
                    var bytes = new byte[]
                    {
                        byte0, 0x00, 0x00, 0x00,
                    };
                    return bytes.ToInt32(Endian.Little);
                }

                default:
                    var tmpIndex = index - 2;
                    if (tmpIndex < CaseValue)
                    {
                        // tmpIndex が選択肢数より少ないので、左辺 & 右辺変数指定フラグを参照
                        var condition = conditionList[tmpIndex];
                        var operationFlag = condition.Condition.Code << OperationCodeShift;
                        var rightVarFlag = (condition.IsUseNumberVariable
                                               ? 1
                                               : 0)
                                           << RightSideFlagShift;
                        return condition.LeftSide + operationFlag + rightVarFlag;
                    }

                    // 残りは条件右辺の変数呼び出し値
                    tmpIndex -= CaseValue;
                    var checkCondition = conditionList[tmpIndex];

                    // 右辺が文字列指定の場合は固定値
                    return checkCondition.IsUseNumberVariable
                        ? checkCondition.RightSide.ToInt()
                        : 0;
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, StringVariableCount - 1),
                nameof(index),
                index,
                0,
                StringVariableCount - 1
            );

            // 右辺文字列
            if (index >= CaseValue)
            {
                // 選択肢に含まれない場合は空文字
                return "";
            }

            return conditionList[index].GetRightSideString();
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">
        ///     [Range(1, <see cref="NumberVariableCount"/> - 1)] インデックス
        /// </param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(1, NumberVariableCount - 1),
                nameof(index),
                index,
                1,
                NumberVariableCount - 1
            );

            switch (index)
            {
                case 1:
                {
                    // 上記以外フラグ & 分岐数
                    var bytes = value.ToBytes(Endian.Little);
                    IsElseCase = (bytes[0] & 0xF0) != 0;
                    CaseValue = bytes[0] & 0x0F;
                    return;
                }

                default:
                {
                    var tmpIndex = index - 2;
                    if (tmpIndex < CaseValue)
                    {
                        // 左辺 & その他フラグ
                        var leftSide = value & 0x00_FF_FF_FF;
                        var bytes = value.ToBytes(Endian.Little);
                        var ope = StringConditionalOperator.FromByte((byte)(bytes[3] & 0xF0));
                        var isVar = (bytes[3] & 0x0F) == 1;

                        var condition = conditionList[tmpIndex];
                        condition.LeftSide = leftSide;
                        condition.Condition = ope;
                        condition.IsUseNumberVariable = isVar;
                        return;
                    }

                    // 残りは条件右辺の変数呼び出し値
                    tmpIndex -= CaseValue;
                    var target = conditionList[tmpIndex];

                    // 右辺が文字列指定の場合は固定値のため設定しない
                    if (target.IsUseNumberVariable) target.RightSide = value;
                    return;
                }
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 3)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, StringVariableCount - 1),
                nameof(index),
                index,
                0,
                StringVariableCount - 1
            );

            if (index >= CaseValue)
            {
                // 分岐に含まれないインデックスは書き換え対象なし（GetSafetyStringVariable と対称）
                return;
            }

            // 右辺が変数指定の場合は空文字固定のため設定しない
            var condition = conditionList[index];
            if (condition.IsUseNumberVariable) return;

            // 右辺文字列を書き換える
            condition.RightSide = value;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IConditionStringStartSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && IsElseCase == other.IsElseCase
                   && ConditionList.ItemEquals(other.ConditionList)
                ;
        }

        #endregion

        #region private

        private byte GetNumberVariableCount()
        {
            var numRightMax = conditionList.SearchUseNumberVariableForRightSideMax();
            return (byte)(CaseValue + 2 + numRightMax);
        }

        private byte GetStringVariableCount()
        {
            var numRightMax = (byte)conditionList.SearchUseNumberVariableForRightSideMax();

            return numRightMax >= 0x04
                ? numRightMax
                : (byte)0x04;
        }

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            for (var i = 0; i < conditionList.Count; i++)
            {
                var con = conditionList[i];
                if (con.Condition == StringConditionalOperator.StartWith)
                {
                    WodiLibLogger.GetInstance()
                        .Warning(
                            VersionWarningMessage.NotUnderInCommandSetting(
                                $"{nameof(ConditionStringStart)}.{nameof(conditionList)}[{i}]",
                                $"{StringConditionalOperator.StartWith}",
                                VersionConfig.GetConfigWoditorVersion(),
                                WoditorVersion.Ver2_00
                            )
                        );
                }
            }
        }

        #endregion

        #endregion
    }
}
