// ========================================
// Project Name : WodiLib
// File Name    : KeyInputKeyboard.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・キー入力（キーボード）")]
    public partial class KeyInputKeyboard
    {
        #region Constants

        #region private

        /// <summary>キー入力種別フラグ値</summary>
        private readonly byte FlgKeyInputType = EventCommandConstant.KeyInput.Type.Keyboard;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x03;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>特定キーのみ判定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsOnlySpecificKey
        {
            [Pure] get => isOnlySpecificKey;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref isOnlySpecificKey, value),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>特定キーコード</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int SpecificKeyCode
        {
            [Pure] get => specificKeyCode;
            set => SetField(ref specificKeyCode, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isOnlySpecificKey;

        private int specificKeyCode;

        /// <summary>取得対象（内部保持用）</summary>
        private byte targetCode;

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
        public KeyInputKeyboard(IKeyInputKeyboardSettings settings)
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

            isOnlySpecificKey = settings.IsOnlySpecificKey;
            specificKeyCode = settings.SpecificKeyCode;
            targetCode = 0;

            KeyInputImpl = new KeyInputInternal(
                settings.LeftSide,
                settings.IsWaitForInput
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: GetNumberVariableCount,
                stringVariableCountGetter: () => 0x00,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(KeyInputImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public KeyInputKeyboard() : this(new KeyInputKeyboardSettings())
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
        /// <param name="index">[Range(0, 3)] インデックス</param>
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
                    return LeftSide;

                case 2:
                {
                    var byte0 = (byte)(IsWaitForInput
                        ? KeyInputInternal.FlgWaitForInput
                        : 0x00);
                    byte0 += targetCode;
                    var byte1 = (byte)(IsOnlySpecificKey
                        ? KeyInputInternal.FlgOnlySpecificKey
                        : 0x00);
                    byte1 += FlgKeyInputType;
                    return new byte[] { byte0, byte1, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                case 3:
                    return SpecificKeyCode;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 3, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 3)] インデックス</param>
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
                    LeftSide = value;
                    return;

                case 2:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    IsWaitForInput = (bytes[0] & KeyInputInternal.FlgWaitForInput) != 0;
                    targetCode = (byte)(bytes[0]
                                        - (byte)(IsWaitForInput
                                            ? KeyInputInternal.FlgWaitForInput
                                            : 0));
                    IsOnlySpecificKey = (byte)(bytes[1] - FlgKeyInputType) != 0;
                    return;
                }

                case 3:
                    SpecificKeyCode = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 3, index)
                    );
            }
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IKeyInputKeyboardSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && IsOnlySpecificKey == other.IsOnlySpecificKey
                   && SpecificKeyCode == other.SpecificKeyCode
                   && LeftSide == other.LeftSide
                   && IsWaitForInput == other.IsWaitForInput
                ;
        }

        #endregion

        #region private

        private byte GetNumberVariableCount()
        {
            // Ver 2.00以降
            if (VersionConfig.IsGreaterVersion(WoditorVersion.Ver2_00)) return 0x04;

            // ver 2.00 より前
            return IsOnlySpecificKey
                ? (byte)0x04
                : (byte)0x03;
        }

        #endregion

        #endregion
    }
}
