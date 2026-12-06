// ========================================
// Project Name : WodiLib
// File Name    : PictureDelayReset.cs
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
    [Model(Description = "イベントコマンド・ピクチャ（ディレイリセット）")]
    public partial class PictureDelayReset
    {
        #region Constants

        private const byte ExecCode = 0x03;
        private const byte FlagMultiTarget = 0x01;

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

        /// <summary>ピクチャ番号</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumber
        {
            [Pure] get => pictureNumber;
            set => SetField(ref pictureNumber, value);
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

        /// <summary>連続ピクチャ数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int SequenceValue
        {
            [Pure] get => sequenceValue;
            set => SetField(ref sequenceValue, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int pictureNumber;
        private bool isMultiTarget;
        private int sequenceValue;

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
        public PictureDelayReset(IPictureDelayResetSettings settings)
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
            pictureNumber = settings.PictureNumber;
            isMultiTarget = settings.IsMultiTarget;
            sequenceValue = settings.SequenceValue;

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
        public PictureDelayReset() : this(new PictureDelayResetSettings())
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
        /// <param name="index">[Range(0, 2～3)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            if (index < 0 || NumberVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                );
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                {
                    var byte0 = (byte)(ExecCode + intValue1_0UpperCode);
                    var byte1 = intValue1_1Code;
                    var byte2 = intValue1_2Code;
                    var byte3 = (byte)((byte)(IsMultiTarget
                                           ? 0x01
                                           : 0x00)
                                       + intValue1_3EtcCode);
                    return new[] { byte0, byte1, byte2, byte3 }.ToInt32(Endian.Little);
                }

                case 2:
                    return PictureNumber;

                case 3:
                    return SequenceValue;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                    );
            }
        }


        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 2～3)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            if (index < 1 || NumberVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 1, NumberVariableCount, index)
                );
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
                    PictureNumber = value;
                    return;

                case 3:
                    SequenceValue = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException();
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
        public bool ItemEquals(IPictureDelayResetSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PictureNumber == other.PictureNumber
                   && IsMultiTarget == other.IsMultiTarget
                   && SequenceValue == other.SequenceValue
                ;
        }

        #endregion

        #region private

        private byte GetNumberVariableCount()
        {
            return (byte)(IsMultiTarget
                ? 0x04
                : 0x03);
        }

        #endregion

        #endregion
    }
}
