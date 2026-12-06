// ========================================
// Project Name : WodiLib
// File Name    : ChoiceStart.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.IO;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・選択肢・開始")]
    public partial class ChoiceStart
    {
        #region Events

        #region private

        /// <summary>
        ///     選択肢コレクション変更通知
        /// </summary>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnChoiceCaseListCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            var caseValue = CaseValue;
            if (caseValue != lastCaseValue)
            {
                lastCaseValue = caseValue;
                NotifyPropertyChanged(nameof(CaseValue));
                NotifyPropertyChanged(nameof(StringVariableCount));
            }

            // 取得できる範囲で値が変化した選択肢のみ通知する
            // （選択肢数が減って取得できなくなった選択肢は通知しない。減ったことは CaseValue の通知で伝わる）
            for (var i = 0; i < lastCases.Length; i++)
            {
                var current = i < caseValue
                    ? ChoiceCaseList[i]
                    : null;
                if (current == lastCases[i]) continue;

                lastCases[i] = current;
                if (current is not null) NotifyPropertyChanged(CasePropertyNames[i]);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => 0x01;

        /// <summary>キャンセル時分岐番号</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "ChoiceCancelForkType.Else")]
        public ChoiceCancelForkType CancelForkIndex
        {
            [Pure] get => cancelForkIndex;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(CancelForkIndex));

                SetField(ref cancelForkIndex, value);
            }
        }

        /// <summary>
        ///     選択肢リスト
        /// </summary>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyChoiceCaseList))]
        [SettingsProperty(
            ReturnType = typeof(IChoiceCaseListSettings),
            DefaultValue = "new ChoiceCaseListSettings()"
        )]
        public ChoiceCaseList ChoiceCaseList { get; }

        /// <summary>[Range(1, 12)] 選択肢数</summary>
        /// <exception cref="PropertyOutOfRangeException">指定範囲以外の値をセットしようとした場合。</exception>
        [ImmutableProperty]
        public int CaseValue
        {
            [Pure] get => ChoiceCaseList.Count;
            set
            {
                ThrowHelper.ValidatePropertyValueRange(
                    !value.IsBetween(ChoiceCaseList.MinCapacity, ChoiceCaseList.MaxCapacity),
                    nameof(CaseValue),
                    value,
                    ChoiceCaseList.MinCapacity,
                    ChoiceCaseList.MaxCapacity
                );

                if (value >= 11)
                {
                    WodiLibLogger.GetInstance()
                        .Warning("選択肢数が11以上のため、ウディタ上で編集すると設定が失われる場合があります。");
                }

                if (CaseValue == value)
                {
                    // 選択肢数が変化する場合のみ処理
                    return;
                }

                ChoiceCaseList.AdjustLengthInternal(value);
            }
        }

        /// <summary>選択肢その1</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case1
        {
            [Pure] get => ChoiceCaseList[0];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case1));

                ChoiceCaseList[0] = value;
            }
        }

        /// <summary>選択肢その2</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case2
        {
            [Pure] get => ChoiceCaseList[1];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case2));

                ChoiceCaseList[1] = value;
            }
        }

        /// <summary>選択肢その3</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case3
        {
            [Pure] get => ChoiceCaseList[2];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case3));

                ChoiceCaseList[2] = value;
            }
        }

        /// <summary>選択肢その4</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case4
        {
            [Pure] get => ChoiceCaseList[3];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case4));

                ChoiceCaseList[3] = value;
            }
        }

        /// <summary>選択肢その5</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case5
        {
            [Pure] get => ChoiceCaseList[4];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case5));

                ChoiceCaseList[4] = value;
            }
        }

        /// <summary>選択肢その6</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case6
        {
            [Pure] get => ChoiceCaseList[5];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case6));

                ChoiceCaseList[5] = value;
            }
        }

        /// <summary>選択肢その7</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case7
        {
            [Pure] get => ChoiceCaseList[6];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case7));

                ChoiceCaseList[6] = value;
            }
        }

        /// <summary>選択肢その8</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case8
        {
            [Pure] get => ChoiceCaseList[7];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case8));

                ChoiceCaseList[7] = value;
            }
        }

        /// <summary>選択肢その9</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case9
        {
            [Pure] get => ChoiceCaseList[8];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case9));

                ChoiceCaseList[8] = value;
            }
        }

        /// <summary>選択肢その10</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        public string Case10
        {
            [Pure] get => ChoiceCaseList[9];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case10));

                ChoiceCaseList[9] = value;
            }
        }

        /// <summary>選択肢その11</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        public string Case11
        {
            [Pure] get => ChoiceCaseList[10];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case11));

                ChoiceCaseList[10] = value;
            }
        }

        /// <summary>選択肢その12</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        public string Case12
        {
            [Pure] get => ChoiceCaseList[11];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Case12));

                ChoiceCaseList[11] = value;
            }
        }

        /// <summary>強制中断フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsStopForce
        {
            [Pure] get => forkFlags.IsStopForce;
            set => forkFlags.IsStopForce = value;
        }

        /// <summary>左キー分岐</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsForkLeftKey
        {
            [Pure] get => forkFlags.IsForkLeftKey;
            set => forkFlags.IsForkLeftKey = value;
        }

        /// <summary>右キー分岐</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsForkRightKey
        {
            [Pure] get => forkFlags.IsForkRightKey;
            set => forkFlags.IsForkRightKey = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private ChoiceCancelForkType cancelForkIndex;
        private readonly ChoiceForkFlags forkFlags;

        /// <summary>最後に通知した選択肢数</summary>
        private int lastCaseValue;

        /// <summary>最後に通知した選択肢（選択肢数を超える場合は <see langword="null"/>）</summary>
        private readonly string?[] lastCases = new string?[ChoiceCaseList.MaxCapacity];

        /// <summary>選択肢のプロパティ名</summary>
        private static readonly string[] CasePropertyNames =
        {
            nameof(Case1),
            nameof(Case2),
            nameof(Case3),
            nameof(Case4),
            nameof(Case5),
            nameof(Case6),
            nameof(Case7),
            nameof(Case8),
            nameof(Case9),
            nameof(Case10),
            nameof(Case11),
            nameof(Case12),
        };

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
        public ChoiceStart(IChoiceStartSettings settings)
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
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.CancelForkIndex is null,
                nameof(settings),
                nameof(settings.CancelForkIndex)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ChoiceCaseList is null,
                nameof(settings),
                nameof(settings.ChoiceCaseList)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ChoiceCaseList.Settings is null,
                $"{nameof(settings)}.{nameof(settings.ChoiceCaseList)}",
                nameof(settings.ChoiceCaseList.Settings)
            );
            ThrowHelper.ValidateArgumentItemsHasNotNull(
                settings.ChoiceCaseList.Settings.HasNullItem(),
                $"{nameof(settings)}.{nameof(settings.ChoiceCaseList)}"
            );

            ChoiceCaseList = new ChoiceCaseList(settings.ChoiceCaseList);
            lastCaseValue = CaseValue;
            for (var i = 0; i < CaseValue; i++)
            {
                lastCases[i] = ChoiceCaseList[i];
            }

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x02,
                stringVariableCountGetter: () => (byte)CaseValue,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );
            cancelForkIndex = settings.CancelForkIndex;
            forkFlags = new ChoiceForkFlags(
                new ChoiceForkFlagsSettings
                {
                    IsStopForce = settings.IsStopForce,
                    IsForkLeftKey = settings.IsForkLeftKey,
                    IsForkRightKey = settings.IsForkRightKey,
                }
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            ChoiceCaseList.CollectionChanged += OnChoiceCaseListCollectionChanged;

            PropagatePropertyChangeEvent(forkFlags);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChoiceStart() : this(new ChoiceStartSettings())
        {
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                    byte[] bytes =
                    {
                        (byte)(CancelForkIndex.Code + CaseValue),
                        forkFlags.Serialize(),
                        0x00, 0x00,
                    };
                    return bytes.ToInt32(Endian.Little);

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 1, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, CaseValue - 1)] インデックス</param>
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

            return ChoiceCaseList[index];
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            if (index == 1)
            {
                var bytes = value.ToBytes(Endian.Little);
                var cancelFlgByte = (byte)(bytes[0] & 0xF0);
                CancelForkIndex = ChoiceCancelForkType.FromByte(cancelFlgByte);
                CaseValue = bytes[0] & 0x0F;

                forkFlags.Reset(bytes[1].Deserialize());
                return;
            }

            throw new ArgumentOutOfRangeException(
                ErrorMessage.OutOfRange(nameof(index), 1, 1, index)
            );
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, CaseValue - 1)] インデックス</param>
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
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, StringVariableCount - 1),
                nameof(index),
                index,
                0,
                StringVariableCount - 1
            );
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            ChoiceCaseList[index] = value;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChoiceStartSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && CancelForkIndex == other.CancelForkIndex
                   && ChoiceCaseList.ItemEquals(other.ChoiceCaseList)
                   && IsStopForce == other.IsStopForce
                   && IsForkLeftKey == other.IsForkLeftKey
                   && IsForkRightKey == other.IsForkRightKey
                ;
        }

        #endregion

        #endregion
    }
}
