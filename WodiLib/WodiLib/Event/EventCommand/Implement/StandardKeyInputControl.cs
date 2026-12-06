// ========================================
// Project Name : WodiLib
// File Name    : StandardKeyInputControl.cs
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
    [Model(Description = "イベントコマンド・キー入力禁止（基本入力）")]
    public partial class StandardKeyInputControl
    {
        #region Constants

        #region private

        /// <summary>
        ///     <see cref="ControlKeySet"/> プロパティ変更通知時にこのインスタンスが変更通知するプロパティ名のMap
        /// </summary>
        private static PropertyChangeNotificationHelper.MapNotifyPropertyName MapNotifyPropertyName { get; } =
            (_, name) =>
            {
                return name switch
                {
                    nameof(ControlStandardKeySet.Ok) => new[] { nameof(IsControlOk) },
                    nameof(ControlStandardKeySet.Cancel) => new[] { nameof(IsControlCancel) },
                    nameof(ControlStandardKeySet.Sub) => new[] { nameof(IsControlSub) },
                    nameof(ControlStandardKeySet.Down) => new[] { nameof(IsControlDown) },
                    nameof(ControlStandardKeySet.Left) => new[] { nameof(IsControlLeft) },
                    nameof(ControlStandardKeySet.Right) => new[] { nameof(IsControlRight) },
                    nameof(ControlStandardKeySet.Up) => new[] { nameof(IsControlUp) },
                    _ => Array.Empty<string>(),
                };
            };

        #endregion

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

        /// <summary>入力制御タイプ</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "StandardKeyInputControlType.OkMoveOkInput")]
        public StandardKeyInputControlType KeyType
        {
            [Pure] get => keyType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(KeyType));

                SetField(ref keyType, value);
            }
        }

        /// <summary>制御（決定）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlOk
        {
            [Pure] get => ControlKeySet.Ok;
            set => ControlKeySet.Ok = value;
        }

        /// <summary>制御（キャンセル）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlCancel
        {
            [Pure] get => ControlKeySet.Cancel;
            set => ControlKeySet.Cancel = value;
        }

        /// <summary>制御（サブ）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlSub
        {
            [Pure] get => ControlKeySet.Sub;
            set => ControlKeySet.Sub = value;
        }

        /// <summary>制御（上）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlUp
        {
            [Pure] get => ControlKeySet.Up;
            set => ControlKeySet.Up = value;
        }

        /// <summary>制御（左）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlLeft
        {
            [Pure] get => ControlKeySet.Left;
            set => ControlKeySet.Left = value;
        }

        /// <summary>制御（右）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlRight
        {
            [Pure] get => ControlKeySet.Right;
            set => ControlKeySet.Right = value;
        }

        /// <summary>制御（下）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsControlDown
        {
            [Pure] get => ControlKeySet.Down;
            set => ControlKeySet.Down = value;
        }

        #endregion

        #region internal

        /// <summary>基本キーセット</summary>
        [ImmutableProperty(Accessibility = "internal")]
        [Pure]
        internal ControlStandardKeySet ControlKeySet { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private StandardKeyInputControlType keyType;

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
        public StandardKeyInputControl(IStandardKeyInputControlSettings settings)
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
                settings.KeyType is null,
                nameof(settings),
                nameof(settings.KeyType)
            );

            keyType = settings.KeyType;
            ControlKeySet = new ControlStandardKeySet
            {
                Ok = settings.IsControlOk,
                Cancel = settings.IsControlCancel,
                Sub = settings.IsControlSub,
                Down = settings.IsControlDown,
                Left = settings.IsControlLeft,
                Right = settings.IsControlRight,
                Up = settings.IsControlUp,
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
            PropagatePropertyChangeEvent(ControlKeySet, MapNotifyPropertyName);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public StandardKeyInputControl() : this(new StandardKeyInputControlSettings())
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
                {
                    var bytes = new byte[4];
                    bytes[0] = ControlKeySet.Serialize();
                    bytes[1] = KeyType.Code;
                    bytes[2] = 0x00;
                    bytes[3] = EventCommandConstant.KeyInputControl.TargetCode.Basic;
                    return bytes.ToInt32(Endian.Little);
                }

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
                    ControlKeySet.Reset(bytes[0]);
                    KeyType = StandardKeyInputControlType.FromByte(bytes[1]);
                    break;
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
        public bool ItemEquals(IStandardKeyInputControlSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && KeyType == other.KeyType
                   && IsControlOk == other.IsControlOk
                   && IsControlCancel == other.IsControlCancel
                   && IsControlSub == other.IsControlSub
                   && IsControlUp == other.IsControlUp
                   && IsControlLeft == other.IsControlLeft
                   && IsControlRight == other.IsControlRight
                   && IsControlDown == other.IsControlDown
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
                        $"{nameof(StandardKeyInputControl)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_00
                    )
                );
        }

        #endregion

        #endregion
    }
}
