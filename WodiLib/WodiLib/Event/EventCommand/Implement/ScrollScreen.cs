// ========================================
// Project Name : WodiLib
// File Name    : ScrollScreen.cs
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
    [Model(Description = "イベントコマンド・画面スクロール")]
    public partial class ScrollScreen
    {
        #region Constants

        private const byte FlgWaitForComplete = 0x01;
        private const byte FlgPixel = 0x02;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>画面スクロール種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "ScrollScreenType.LockScroll")]
        public ScrollScreenType ScrollType
        {
            [Pure] get => scrollType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(ScrollType));

                SetField(ref scrollType, value);
            }
        }

        /// <summary>速度</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "ScrollSpeed.Instant")]
        public ScrollSpeed Speed
        {
            [Pure] get => speed;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Speed));

                SetField(ref speed, value);
            }
        }

        /// <summary>X</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int X
        {
            [Pure] get => x;
            set => SetField(ref x, value);
        }

        /// <summary>Y</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Y
        {
            [Pure] get => y;
            set => SetField(ref y, value);
        }

        /// <summary>完了まで待機</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForComplete
        {
            [Pure] get => isWaitForComplete;
            set => SetField(ref isWaitForComplete, value);
        }

        /// <summary>ピクセル単位</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsPixel
        {
            [Pure] get => isPixel;
            set => SetField(ref isPixel, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private ScrollScreenType scrollType;
        private ScrollSpeed speed;
        private int x;
        private int y;
        private bool isWaitForComplete;
        private bool isPixel;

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
        public ScrollScreen(IScrollScreenSettings settings)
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
                settings.ScrollType is null,
                nameof(settings),
                nameof(settings.ScrollType)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Speed is null,
                nameof(settings),
                nameof(settings.Speed)
            );

            scrollType = settings.ScrollType;
            speed = settings.Speed;
            x = settings.X;
            y = settings.Y;
            isWaitForComplete = settings.IsWaitForComplete;
            isPixel = settings.IsPixel;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x04,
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
        public ScrollScreen() : this(new ScrollScreenSettings())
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
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                {
                    var byte0 = (byte)(Speed.Code + ScrollType.Code);
                    byte byte1 = 0x00;
                    {
                        // byte1
                        if (IsWaitForComplete) byte1 += FlgWaitForComplete;
                        if (IsPixel) byte1 += FlgPixel;
                    }
                    return new byte[] { byte0, byte1, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                case 2:
                    return X;

                case 3:
                    return Y;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 3, index)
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
        /// <param name="index">[Range(1, 3)] インデックス</param>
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
                    Speed = ScrollSpeed.FromByte((byte)(bytes[0] & 0xF0));
                    ScrollType = ScrollScreenType.FromByte((byte)(bytes[0] & 0x0F));
                    IsWaitForComplete = (bytes[1] & FlgWaitForComplete) != 0;
                    IsPixel = (bytes[1] & FlgPixel) != 0;
                    return;
                }

                case 2:
                    X = value;
                    return;

                case 3:
                    Y = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 3, index)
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
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_20))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_20();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IScrollScreenSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && ScrollType == other.ScrollType
                   && Speed == other.Speed
                   && X == other.X
                   && Y == other.Y
                   && IsWaitForComplete == other.IsWaitForComplete
                   && IsPixel == other.IsPixel
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.20未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_20()
        {
            if (Speed == ScrollSpeed.Speed32)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(ScrollScreen)}.{nameof(Speed)}",
                            $"{ScrollSpeed.Speed32}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_20
                        )
                    );
            }

            if (Speed == ScrollSpeed.Speed64)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(ScrollScreen)}.{nameof(Speed)}",
                            $"{ScrollSpeed.Speed64}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_20
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}
