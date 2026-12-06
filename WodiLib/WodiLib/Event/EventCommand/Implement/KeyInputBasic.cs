// ========================================
// Project Name : WodiLib
// File Name    : KeyInputBasic.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・キー入力（基本）")]
    public partial class KeyInputBasic
    {
        #region Constants

        #region private

        /// <summary>キー入力種別フラグ値</summary>
        private readonly byte FlgKeyInputType = EventCommandConstant.KeyInput.Type.Basic;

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
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <summary>方向キー種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DirectionKeyType.FourDirections")]
        public DirectionKeyType DirectionKeyType
        {
            [Pure] get => directionKeyType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(DirectionKeyType));

                SetField(ref directionKeyType, value);
            }
        }

        /// <summary>決定キー受付</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsAcceptOk
        {
            [Pure] get => KeyInputFlag.IsAcceptOk;
            set
            {
                SetField(
                    value,
                    getter: () => KeyInputFlag.IsAcceptOk,
                    setter: newValue => KeyInputFlag.IsAcceptOk = newValue
                );
            }
        }

        /// <summary>キャンセルキー受付</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsAcceptCancel
        {
            [Pure] get => KeyInputFlag.IsAcceptCancel;
            set
            {
                SetField(
                    value,
                    getter: () => KeyInputFlag.IsAcceptCancel,
                    setter: newValue => KeyInputFlag.IsAcceptCancel = newValue
                );
            }
        }

        /// <summary>サブキー受付</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsAcceptSub
        {
            [Pure] get => KeyInputFlag.IsAcceptSub;
            set
            {
                SetField(
                    value,
                    getter: () => KeyInputFlag.IsAcceptSub,
                    setter: newValue => KeyInputFlag.IsAcceptSub = newValue
                );
            }
        }

        #endregion

        #region private

        private _KeyInputFlag KeyInputFlag
        {
            [Pure] get => keyInputFlag;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsAcceptOk), () => IsAcceptOk),
                        (nameof(IsAcceptCancel), () => IsAcceptCancel),
                        (nameof(IsAcceptSub), () => IsAcceptSub),
                    },
                    () => keyInputFlag = value,
                    NotifyPropertyChanged
                );
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private DirectionKeyType directionKeyType;
        private _KeyInputFlag keyInputFlag;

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
        public KeyInputBasic(IKeyInputBasicSettings settings)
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
                settings.DirectionKeyType is null,
                nameof(settings),
                nameof(settings.DirectionKeyType)
            );

            directionKeyType = settings.DirectionKeyType;
            keyInputFlag = new _KeyInputFlag
            {
                IsAcceptOk = settings.IsAcceptOk,
                IsAcceptCancel = settings.IsAcceptCancel,
                IsAcceptSub = settings.IsAcceptSub,
            };

            KeyInputImpl = new KeyInputInternal(
                settings.LeftSide,
                settings.IsWaitForInput
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x03,
                stringVariableCountGetter: () => 0x00,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: KeyInputImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: KeyInputImpl.SetSafetyStringVariable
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
        public KeyInputBasic() : this(new KeyInputBasicSettings())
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
        /// <param name="index">[Range(0, 2)] インデックス</param>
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
                    return LeftSide;

                case 2:
                {
                    var byte0 = (byte)(DirectionKeyType.Code + KeyInputFlag.ToByte());
                    if (IsWaitForInput) byte0 += KeyInputInternal.FlgWaitForInput;
                    return new byte[] { byte0, FlgKeyInputType, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 2, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 2)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            switch (index)
            {
                case 1:
                    LeftSide = value;
                    return;

                case 2:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    DirectionKeyType = DirectionKeyType.FromByte((byte)(bytes[0] & 0x0F));
                    KeyInputFlag = new _KeyInputFlag(bytes[0]);
                    IsWaitForInput = (bytes[0] & KeyInputInternal.FlgWaitForInput) != 0;
                    return;
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 2, index)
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
        public bool ItemEquals(IKeyInputBasicSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && DirectionKeyType == other.DirectionKeyType
                   && IsAcceptOk == other.IsAcceptOk
                   && IsAcceptCancel == other.IsAcceptCancel
                   && IsAcceptSub == other.IsAcceptSub
                   && LeftSide == other.LeftSide
                   && IsWaitForInput == other.IsWaitForInput
                ;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Classes

        #region private

        private class _KeyInputFlag
        {
            /// <summary>決定キー受付</summary>
            public bool IsAcceptOk { get; set; }

            /// <summary>キャンセルキー受付</summary>
            public bool IsAcceptCancel { get; set; }

            /// <summary>サブキー受付</summary>
            public bool IsAcceptSub { get; set; }

            /// <summary>決定キー受付</summary>
            private readonly byte FlgAcceptOk = 0x10;

            /// <summary>キャンセルキー受付</summary>
            private readonly byte FlgAcceptCancel = 0x20;

            /// <summary>サブキー受付</summary>
            private readonly byte FlgAcceptSub = 0x40;

            public _KeyInputFlag(byte flags = 0)
            {
                IsAcceptOk = (flags & FlgAcceptOk) != 0;
                IsAcceptCancel = (flags & FlgAcceptCancel) != 0;
                IsAcceptSub = (flags & FlgAcceptSub) != 0;
            }

            public byte ToByte()
            {
                byte result = 0x00;
                if (IsAcceptOk) result += FlgAcceptOk;
                if (IsAcceptCancel) result += FlgAcceptCancel;
                if (IsAcceptSub) result += FlgAcceptSub;
                return result;
            }
        }

        #endregion

        #endregion
    }
}
