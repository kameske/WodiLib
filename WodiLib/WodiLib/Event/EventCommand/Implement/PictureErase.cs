// ========================================
// Project Name : WodiLib
// File Name    : PictureErase.cs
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
    [Model(Description = "イベントコマンド・ピクチャ（消去）")]
    public partial class PictureErase
    {
        #region Constants

        private const byte FlagMultiTarget = 0x01;

        /// <summary>数値変数の数最大値</summary>
        private const byte NumberVariableCountMax = 0x07;

        /// <summary>発動ディレイのインデックス</summary>
        private const int DelayIndex = 4;
        private readonly byte FlgExecCode = EventCommandConstant.PictureShow.ExecCode.Erase;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x04;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>ピクチャ番号（開始）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumberStart
        {
            [Pure] get => pictureNumberStart;
            set => SetField(ref pictureNumberStart, value);
        }

        /// <summary>連続ピクチャ操作フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsMultiTarget
        {
            [Pure] get => isMultiTarget;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref isMultiTarget, value),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>ピクチャ番号（終了）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumberEnd
        {
            [Pure] get => pictureNumberEnd;
            set => SetField(ref pictureNumberEnd, value);
        }

        /// <summary>処理時間</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int ProcessTime
        {
            [Pure] get => processTime;
            set => SetField(ref processTime, value);
        }

        /// <summary>発動ディレイ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Delay
        {
            [Pure] get => delay;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref delay, value),
                    NotifyPropertyChanged
                );
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int pictureNumberStart;
        private bool isMultiTarget;
        private int pictureNumberEnd;
        private int processTime;
        private int delay;

        // 以下値記憶用変数
        private byte intValue1_0UpperCode;
        private byte intValue1_1Code;
        private byte intValue1_2Code;
        private byte intValue1_3EtcCode;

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
        public PictureErase(IPictureEraseSettings settings)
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

            pictureNumberStart = settings.PictureNumberStart;
            isMultiTarget = settings.IsMultiTarget;
            pictureNumberEnd = settings.PictureNumberEnd;
            processTime = settings.ProcessTime;
            delay = settings.Delay;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: GetNumberVariableCount,
                stringVariableCountGetter: () => 0x00,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable,
                isNormalNumberArgIndex: IsNormalNumberArgIndex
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
        public PictureErase() : this(new PictureEraseSettings())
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
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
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
                    var byte0 = (byte)(FlgExecCode + intValue1_0UpperCode);
                    var byte1 = intValue1_1Code;
                    var byte2 = intValue1_2Code;
                    var byte3 = (byte)((byte)(IsMultiTarget
                                           ? 0x01
                                           : 0x00)
                                       + intValue1_3EtcCode);
                    return new[] { byte0, byte1, byte2, byte3 }.ToInt32(Endian.Little);
                }

                case 2:
                    return PictureNumberStart;

                case 3:
                    return ProcessTime;

                case 4:
                    return Delay;

                case 5:
                    return 0;

                case 6:
                    return PictureNumberEnd;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 6, index)
                    );
            }
        }


        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 6)] インデックス</param>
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
                    intValue1_0UpperCode = (byte)(bytes[0] & 0xF0);
                    intValue1_1Code = bytes[1];
                    intValue1_2Code = bytes[2];
                    IsMultiTarget = (byte)(bytes[3] & FlagMultiTarget) != 0;
                    intValue1_3EtcCode = (byte)(bytes[3]
                                                - (byte)(IsMultiTarget
                                                    ? FlagMultiTarget
                                                    : 0));
                    return;
                }

                case 2:
                    PictureNumberStart = value;
                    return;

                case 3:
                    ProcessTime = value;
                    return;

                case 4:
                    Delay = value;
                    return;

                case 5:
                    return;

                case 6:
                    PictureNumberEnd = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 6, index)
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
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IPictureEraseSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PictureNumberStart == other.PictureNumberStart
                   && IsMultiTarget == other.IsMultiTarget
                   && PictureNumberEnd == other.PictureNumberEnd
                   && ProcessTime == other.ProcessTime
                   && Delay == other.Delay
                ;
        }

        #endregion

        #region private

        private byte GetNumberVariableCount()
        {
            if (IsMultiTarget) return NumberVariableCountMax;
            if (Delay != 0) return 0x05;
            return 0x04;
        }

        /// <summary>
        ///     指定した数値引数インデックスが通常使用の範囲であるかを返す。
        /// </summary>
        /// <remarks>
        ///     発動ディレイ（index = 4）は、その値自身によって数値引数の数が決まるため常に通常使用の範囲とする。
        /// </remarks>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の場合 <see langword="true"/></returns>
        private bool IsNormalNumberArgIndex(int index)
            => index <= DelayIndex || index < NumberVariableCount;

        #endregion

        #endregion
    }
}
