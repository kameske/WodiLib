// ========================================
// Project Name : WodiLib
// File Name    : KeyInputAutoBasic.cs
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
    [Model(Description = "自動キー入力（基本入力）実装")]
    public partial class KeyInputAutoBasic
    {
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

        /// <summary>自動キー入力（決定）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputOk
        {
            [Pure] get => inputFlag.IsInputOk;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputOk,
                    setter: newValue => inputFlag.IsInputOk = newValue
                );
            }
        }

        /// <summary>自動キー入力（キャンセル）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputCancel
        {
            [Pure] get => inputFlag.IsInputCancel;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputCancel,
                    setter: newValue => inputFlag.IsInputCancel = newValue
                );
            }
        }

        /// <summary>自動キー入力（サブ）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputSub
        {
            [Pure] get => inputFlag.IsInputSub;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputSub,
                    setter: newValue => inputFlag.IsInputSub = newValue
                );
            }
        }

        /// <summary>自動キー入力（上）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputUp
        {
            [Pure] get => inputFlag.IsInputUp;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputUp,
                    setter: newValue => inputFlag.IsInputUp = newValue
                );
            }
        }

        /// <summary>自動キー入力（左）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputLeft
        {
            [Pure] get => inputFlag.IsInputLeft;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputLeft,
                    setter: newValue => inputFlag.IsInputLeft = newValue
                );
            }
        }

        /// <summary>自動キー入力（右）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputRight
        {
            [Pure] get => inputFlag.IsInputRight;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputRight,
                    setter: newValue => inputFlag.IsInputRight = newValue
                );
            }
        }

        /// <summary>自動キー入力（下）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputDown
        {
            [Pure] get => inputFlag.IsInputDown;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputDown,
                    setter: newValue => inputFlag.IsInputDown = newValue
                );
            }
        }

        #endregion

        #region private

        private _InputFlag InputFlag
        {
            [Pure] get => inputFlag;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsInputOk), () => IsInputOk),
                        (nameof(IsInputCancel), () => IsInputCancel),
                        (nameof(IsInputSub), () => IsInputSub),
                        (nameof(IsInputUp), () => IsInputUp),
                        (nameof(IsInputLeft), () => IsInputLeft),
                        (nameof(IsInputRight), () => IsInputRight),
                        (nameof(IsInputDown), () => IsInputDown),
                    },
                    () => inputFlag = value,
                    NotifyPropertyChanged
                );
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private _InputFlag inputFlag;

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
        public KeyInputAutoBasic(IKeyInputAutoBasicSettings settings)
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

            inputFlag = new _InputFlag
            {
                IsInputOk = settings.IsInputOk,
                IsInputCancel = settings.IsInputCancel,
                IsInputSub = settings.IsInputSub,
                IsInputUp = settings.IsInputUp,
                IsInputLeft = settings.IsInputLeft,
                IsInputRight = settings.IsInputRight,
                IsInputDown = settings.IsInputDown,
            };

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x02,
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
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public KeyInputAutoBasic() : this(new KeyInputAutoBasicSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。\r\na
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
                    var byte3 = EventCommandConstant.KeyInputAuto.Type.Basic;
                    return new byte[] { InputFlag.ToByte(), 0x00, 0x00, byte3 }.ToInt32(Endian.Little);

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
        /// <param name="index">[Range(1, 1)] インデックス</param>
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
                {
                    var bytes = value.ToBytes(Endian.Little);
                    InputFlag = new _InputFlag(bytes[0]);
                    return;
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 1, index)
                    );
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
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IKeyInputAutoBasicSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && IsInputOk == other.IsInputOk
                   && IsInputCancel == other.IsInputCancel
                   && IsInputSub == other.IsInputSub
                   && IsInputUp == other.IsInputUp
                   && IsInputLeft == other.IsInputLeft
                   && IsInputRight == other.IsInputRight
                   && IsInputDown == other.IsInputDown
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(KeyInputAutoBasic)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_00
                    )
                );
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Classes

        #region private

        private class _InputFlag
        {
            /// <summary>自動キー入力（決定）</summary>
            public bool IsInputOk { get; set; }

            /// <summary>自動キー入力（キャンセル）</summary>
            public bool IsInputCancel { get; set; }

            /// <summary>自動キー入力（サブ）</summary>
            public bool IsInputSub { get; set; }

            /// <summary>自動キー入力（上）</summary>
            public bool IsInputUp { get; set; }

            /// <summary>自動キー入力（左）</summary>
            public bool IsInputLeft { get; set; }

            /// <summary>自動キー入力（右）</summary>
            public bool IsInputRight { get; set; }

            /// <summary>自動キー入力（下）</summary>
            public bool IsInputDown { get; set; }

            public _InputFlag(byte flg = 0x00)
            {
                IsInputOk = (flg & FlgOk) != 0;
                IsInputCancel = (flg & FlgCancel) != 0;
                IsInputSub = (flg & FlgSub) != 0;
                IsInputUp = (flg & FlgUp) != 0;
                IsInputLeft = (flg & FlgLeft) != 0;
                IsInputRight = (flg & FlgRight) != 0;
                IsInputDown = (flg & FlgDown) != 0;
            }

            private const int FlgOk = 0x01;
            private const int FlgCancel = 0x02;
            private const int FlgSub = 0x04;
            private const int FlgDown = 0x10;
            private const int FlgLeft = 0x20;
            private const int FlgRight = 0x40;
            private const int FlgUp = 0x80;

            public byte ToByte()
            {
                byte result = 0x00;
                if (IsInputOk) result += FlgOk;
                if (IsInputCancel) result += FlgCancel;
                if (IsInputSub) result += FlgSub;
                if (IsInputUp) result += FlgUp;
                if (IsInputLeft) result += FlgLeft;
                if (IsInputRight) result += FlgRight;
                if (IsInputDown) result += FlgDown;
                return result;
            }
        }

        #endregion

        #endregion
    }
}
