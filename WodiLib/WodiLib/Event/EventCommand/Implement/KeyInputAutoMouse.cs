// ========================================
// Project Name : WodiLib
// File Name    : KeyInputAutoMouse.cs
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
    [Model(Description = "イベントコマンド・自動キー入力（マウス）")]
    public partial class KeyInputAutoMouse
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        /// <summary>数値変数最小個数</summary>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x02;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <summary>左クリック</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputLeftClick
        {
            [Pure] get => inputFlag.IsInputLeftClick;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputLeftClick,
                    setter: newValue => inputFlag.IsInputLeftClick = newValue
                );
            }
        }

        /// <summary>右クリック</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputRightClick
        {
            [Pure] get => inputFlag.IsInputRightClick;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputRightClick,
                    setter: newValue => inputFlag.IsInputRightClick = newValue
                );
            }
        }

        /// <summary>中クリック</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputCenterClick
        {
            [Pure] get => inputFlag.IsInputCenterClick;
            set
            {
                SetField(
                    value,
                    getter: () => inputFlag.IsInputCenterClick,
                    setter: newValue => inputFlag.IsInputCenterClick = newValue
                );
            }
        }

        /// <summary>ホイール入力</summary>
        /// <remarks>
        ///     位置指定とは同時に指定できないため、true を設定すると位置指定を解除する。
        ///     ただし、設定DTOや数値引数から読み込んだ場合は両方とも true の状態を受け入れる。
        ///     その場合、数値引数2, 3 は位置指定の値（<see cref="PositionX"/>, <see cref="PositionY"/>）として扱う。
        /// </remarks>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputWheel
        {
            [Pure] get => inputFlag.IsInputWheel;
            set
            {
                if (inputFlag.IsInputWheel == value)
                {
                    return;
                }

                // ホイール入力と位置指定は同時に指定できないため、位置指定が解除される場合がある
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsInputWheel), () => inputFlag.IsInputWheel),
                        (nameof(IsInputPosition), () => inputFlag.IsInputPosition),
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () =>
                    {
                        inputFlag.IsInputWheel = value;
                        if (value) inputFlag.IsInputPosition = false;
                    },
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>ホイール回転量</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int MouseWheel
        {
            [Pure] get => mouseWheel;
            set => SetField(ref mouseWheel, value);
        }

        /// <summary>位置</summary>
        /// <remarks>
        ///     ホイール入力とは同時に指定できないため、true を設定するとホイール入力を解除する。
        ///     ただし、設定DTOや数値引数から読み込んだ場合は両方とも true の状態を受け入れる。
        ///     その場合、数値引数2, 3 は位置指定の値（<see cref="PositionX"/>, <see cref="PositionY"/>）として扱う。
        /// </remarks>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsInputPosition
        {
            [Pure] get => inputFlag.IsInputPosition;
            set
            {
                if (inputFlag.IsInputPosition == value)
                {
                    return;
                }

                // ホイール入力と位置指定は同時に指定できないため、ホイール入力が解除される場合がある
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsInputPosition), () => inputFlag.IsInputPosition),
                        (nameof(IsInputWheel), () => inputFlag.IsInputWheel),
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () =>
                    {
                        inputFlag.IsInputPosition = value;
                        if (value) inputFlag.IsInputWheel = false;
                    },
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>X座標</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PositionX
        {
            [Pure] get => positionX;
            set => SetField(ref positionX, value);
        }

        /// <summary>Y座標</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PositionY
        {
            [Pure] get => positionY;
            set => SetField(ref positionY, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private _InputFlag inputFlag;
        private int mouseWheel;
        private int positionX;
        private int positionY;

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
        public KeyInputAutoMouse(IKeyInputAutoMouseSettings settings)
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
                IsInputCenterClick = settings.IsInputCenterClick,
                IsInputLeftClick = settings.IsInputLeftClick,
                IsInputRightClick = settings.IsInputRightClick,
                IsInputWheel = settings.IsInputWheel,
                IsInputPosition = settings.IsInputPosition,
            };
            mouseWheel = settings.MouseWheel;
            positionX = settings.PositionX;
            positionY = settings.PositionY;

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
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public KeyInputAutoMouse() : this(new KeyInputAutoMouseSettings())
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
                    var byte3 = EventCommandConstant.KeyInputAuto.Type.Mouse;
                    return new byte[] { inputFlag.ToByte(), 0x00, 0x00, byte3 }.ToInt32(Endian.Little);

                case 2:
                    // index = 2 以降はホイール入力または位置指定の場合のみ存在する
                    return IsInputPosition
                        ? PositionX
                        : MouseWheel;

                case 3:
                    // ホイール入力の場合は固定値
                    return IsInputPosition
                        ? PositionY
                        : 0;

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
                {
                    // ホイール入力と位置指定の両方が立っているデータもそのまま受け入れる
                    var bytes = value.ToBytes(Endian.Little);
                    PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                        new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                        {
                            (nameof(IsInputLeftClick), () => inputFlag.IsInputLeftClick),
                            (nameof(IsInputRightClick), () => inputFlag.IsInputRightClick),
                            (nameof(IsInputCenterClick), () => inputFlag.IsInputCenterClick),
                            (nameof(IsInputWheel), () => inputFlag.IsInputWheel),
                            (nameof(IsInputPosition), () => inputFlag.IsInputPosition),
                            (nameof(NumberVariableCount), () => NumberVariableCount),
                        },
                        () => inputFlag = new _InputFlag(bytes[0]),
                        NotifyPropertyChanged
                    );
                    return;
                }

                case 2:
                    // index = 2 以降はホイール入力または位置指定の場合のみ存在する
                    if (IsInputPosition) PositionX = value;
                    else MouseWheel = value;
                    return;

                case 3:
                    // ホイール入力の場合は固定値のため設定しない
                    if (IsInputPosition) PositionY = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 3, index)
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
        public bool ItemEquals(IKeyInputAutoMouseSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (!(RawEventCommandCode == other.RawEventCommandCode
                  && Indent == other.Indent
                  && ExpansionString.Equals(other.ExpansionString)
                  && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                  && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                  && IsInputLeftClick == other.IsInputLeftClick
                  && IsInputRightClick == other.IsInputRightClick
                  && IsInputCenterClick == other.IsInputCenterClick
                  && IsInputWheel == other.IsInputWheel
                  && IsInputPosition == other.IsInputPosition))
            {
                return false;
            }

            // 書き出す値のみ比較する（両方 true の場合は位置指定の値を書き出す）
            if (IsInputPosition)
            {
                return PositionX == other.PositionX
                       && PositionY == other.PositionY;
            }

            if (IsInputWheel)
            {
                return MouseWheel == other.MouseWheel;
            }

            return true;
        }

        #endregion

        #region private

        private byte GetNumberVariableCount()
        {
            if (IsInputWheel) return 0x04;
            if (IsInputPosition) return 0x04;
            return 0x02;
        }

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(KeyInputAutoMouse)}",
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
            // ホイール入力と位置指定は両方立っている状態も保持する（排他の制御は呼び出し元で行う）

            /// <summary>左クリック</summary>
            public bool IsInputLeftClick { get; set; }

            /// <summary>右クリック</summary>
            public bool IsInputRightClick { get; set; }

            /// <summary>中クリック</summary>
            public bool IsInputCenterClick { get; set; }

            /// <summary>ホイール入力</summary>
            public bool IsInputWheel { get; set; }

            /// <summary>位置</summary>
            public bool IsInputPosition { get; set; }

            public _InputFlag(byte flag = 0x00)
            {
                IsInputLeftClick = (flag & FlgLeftClick) != 0;
                IsInputRightClick = (flag & FlgRightClick) != 0;
                IsInputCenterClick = (flag & FlgCenterClick) != 0;
                IsInputWheel = (flag & FlgMouseWheel) != 0;
                IsInputPosition = (flag & FlgPosition) != 0;
            }

            private const byte FlgLeftClick = 0x01;
            private const byte FlgRightClick = 0x02;
            private const byte FlgCenterClick = 0x04;
            private const byte FlgPosition = 0x08;
            private const byte FlgMouseWheel = 0x10;

            public byte ToByte()
            {
                byte result = 0x00;
                if (IsInputLeftClick) result += FlgLeftClick;
                if (IsInputRightClick) result += FlgRightClick;
                if (IsInputCenterClick) result += FlgCenterClick;
                if (IsInputWheel) result += FlgMouseWheel;
                if (IsInputPosition) result += FlgPosition;
                return result;
            }
        }

        #endregion

        #endregion
    }
}
