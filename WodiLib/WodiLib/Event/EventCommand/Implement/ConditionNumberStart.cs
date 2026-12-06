// ========================================
// Project Name : WodiLib
// File Name    : ConditionNumberStart.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・条件（変数）・始端")]
    public partial class ConditionNumberStart
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x05;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <summary>「上記以外」分岐フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsElseCase
        {
            [Pure] get => isElseCase;
            set => SetField(ref isElseCase, value);
        }

        /// <summary>分岐リスト</summary>
        [ImmutableProperty(
            ReturnType = typeof(ReadOnlyConditionNumberList)
        )]
        [SettingsProperty(
            ReturnType = typeof(IConditionNumberListSettings),
            DefaultValue = "new ConditionNumberListSettings()"
        )]
        public ConditionNumberList ConditionList { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Events

        #region private

        private void OnConditionListCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            // 数値変数の数は分岐数のみで決まる
            var numberVariableCount = NumberVariableCount;
            if (numberVariableCount == lastNumberVariableCount) return;

            lastNumberVariableCount = numberVariableCount;
            NotifyPropertyChanged(nameof(NumberVariableCount));
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isElseCase;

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
        public ConditionNumberStart(IConditionNumberStartSettings settings)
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

            ConditionList = new ConditionNumberList(settings.ConditionList);

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => (byte)(2 + ConditionList.Count * 3),
                stringVariableCountGetter: () => 0x00,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            isElseCase = settings.IsElseCase;
            lastNumberVariableCount = NumberVariableCount;

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            ConditionList.CollectionChanged += OnConditionListCollectionChanged;
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ConditionNumberStart() : this(new ConditionNumberStartSettings())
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
        /// <param name="index">[Range(0, 4~10)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            /*
             * index の取りうる範囲について
             * 厳密には最大 46 (選択肢15個) までは可能。
             * エディタ上では数値変数条件分岐は最大3分岐のため、ドキュメント上は3分岐分（=11パラメータ）設定可能と表記する
             */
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
                    byte[] bytes =
                    {
                        (byte)ConditionList.Count, 0x00, 0x00, 0x00,
                    };
                    if (IsElseCase) bytes[0] += 0x10;
                    return bytes.ToInt32(Endian.Little);

                default:
                    // 選択肢1~15のLeftSide/RightSide/ConditionFlag
                    var caseNum = (index - 2) / 3;
                    var propNum = (index - 2) % 3;

                    switch (propNum)
                    {
                        case 0:
                            return ConditionList[caseNum].LeftSide;
                        case 1:
                            return ConditionList[caseNum].RightSide;
                        default: // case 2
                            return ConditionList[caseNum].SerializeConditionFlag();
                    }
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 1~46)] インデックス</param>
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
                    var bytes = value.ToBytes(Endian.Little);
                    IsElseCase = (bytes[0] & 0xF0) != 0;
                    ConditionList.AdjustLength(bytes[0] & 0x0F);
                    return;
                }
                default:
                    // 選択肢1~15のLeftSide/RightSide/ConditionFlag
                    var caseNum = (index - 2) / 3;
                    var propNum = (index - 2) % 3;

                    switch (propNum)
                    {
                        case 0:
                            ConditionList[caseNum].LeftSide = value;
                            return;
                        case 1:
                            ConditionList[caseNum].RightSide = value;
                            return;
                        default: // case 2
                        {
                            var bytes = value.ToBytes(Endian.Little);
                            var isNotReferX = (bytes[0] & 0xF0) != 0;
                            var condition = NumberConditionalOperator.FromByte((byte)(bytes[0] & 0x0F));
                            ConditionList[caseNum].IsNotReferX = isNotReferX;
                            ConditionList[caseNum].Condition = condition;
                            return;
                        }
                    }
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IConditionNumberStartSettings? other)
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

        #endregion
    }
}
