// ========================================
// Project Name : WodiLib
// File Name    : TransferDestination.cs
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
    [Model(Description = "イベントコマンド・場所移動（移動先指定）")]
    public partial class TransferDestination
    {
        #region Constants

        private readonly int FLAG_SAME_MAP = -1;
        private readonly byte FLAG_PRECISE_COORDINATES = 0x01;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x06;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => 0x00;

        /// <summary>対象</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Target
        {
            [Pure] get => target;
            set => SetField(ref target, value);
        }

        /// <summary>移動先マップ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int DestinationMapId
        {
            [Pure] get => destinationMapId;
            set => SetField(ref destinationMapId, value);
        }

        /// <summary>同じマップ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsSameMap
        {
            [Pure] get => isSameMap;
            set => SetField(ref isSameMap, value);
        }

        /// <summary>移動先座標X</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PositionX
        {
            [Pure] get => positionX;
            set => SetField(ref positionX, value);
        }

        /// <summary>移動先座標Y</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PositionY
        {
            [Pure] get => positionY;
            set => SetField(ref positionY, value);
        }

        /// <summary>精密座標</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsPreciseCoordinates
        {
            [Pure] get => isPreciseCoordinates;
            set => SetField(ref isPreciseCoordinates, value);
        }

        /// <summary>場所移動時トランジションオプション</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "TransferOption.NoTransition")]
        public TransferOption TransferOption
        {
            [Pure] get => transferOption;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(TransferOption));

                SetField(ref transferOption, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int target;
        private int destinationMapId;
        private bool isSameMap;
        private int positionX;
        private int positionY;
        private bool isPreciseCoordinates;
        private TransferOption transferOption;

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
        public TransferDestination(ITransferDestinationSettings settings)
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
                settings.TransferOption is null,
                nameof(settings),
                nameof(settings.TransferOption)
            );

            target = settings.Target;
            destinationMapId = settings.DestinationMapId;
            isSameMap = settings.IsSameMap;
            positionX = settings.PositionX;
            positionY = settings.PositionY;
            isPreciseCoordinates = settings.IsPreciseCoordinates;
            transferOption = settings.TransferOption;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x06,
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
        public TransferDestination() : this(new TransferDestinationSettings())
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
        /// <param name="index">[Range(0, 5)] インデックス</param>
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
                    return Target;

                case 2:
                    return PositionX;

                case 3:
                    return PositionY;

                case 4:
                    if (IsSameMap) return FLAG_SAME_MAP;
                    return DestinationMapId;

                case 5:
                {
                    byte byte0 = 0x00;
                    if (IsPreciseCoordinates) byte0 += FLAG_PRECISE_COORDINATES;
                    byte0 += TransferOption.Code;
                    return new byte[] { byte0, 0x00, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 5, index)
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
        /// <param name="index">[Range(1, 5)] インデックス</param>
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
                    Target = value;
                    return;

                case 2:
                    PositionX = value;
                    return;

                case 3:
                    PositionY = value;
                    return;

                case 4:
                    DestinationMapId = value;
                    IsSameMap = value == FLAG_SAME_MAP;
                    return;

                case 5:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    TransferOption = TransferOption.FromByte((byte)(bytes[0] & 0xF0));
                    IsPreciseCoordinates = (bytes[0] & FLAG_PRECISE_COORDINATES) != 0;
                    return;
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 5, index)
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
        public bool ItemEquals(ITransferDestinationSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && Target == other.Target
                   && DestinationMapId == other.DestinationMapId
                   && IsSameMap == other.IsSameMap
                   && PositionX == other.PositionX
                   && PositionY == other.PositionY
                   && IsPreciseCoordinates == other.IsPreciseCoordinates
                   && TransferOption == other.TransferOption
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            if (TransferOption.Code != 0)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommand(
                            $"{nameof(TransferDestination)}.{nameof(TransferOption)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}
