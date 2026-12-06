// ========================================
// Project Name : WodiLib
// File Name    : CharacterEffect.cs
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
    [Model(Description = "イベントコマンド・キャラエフェクト")]
    public partial class CharacterEffect
    {
        #region Constants

        #region internal

        /// <summary>処理種別</summary>
        internal static readonly byte TargetCode = EventCommandConstant.Effect.TargetCode.Chara;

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

        /// <summary>対象キャラID</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int TargetCharacterId
        {
            [Pure] get => targetCharacterId;
            set => SetField(ref targetCharacterId, value);
        }

        /// <summary>連続ピクチャ操作フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsMultiTarget
        {
            [Pure] get => isMultiTarget;
            set => SetField(ref isMultiTarget, value);
        }

        /// <summary>連続ピクチャ数</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int SequenceValue
        {
            [Pure] get => sequenceValue;
            set => SetField(ref sequenceValue, value);
        }

        /// <summary>エフェクト種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "CharaEffectType.Flush")]
        public CharaEffectType EffectType
        {
            [Pure] get => effectType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(EffectType));

                SetField(ref effectType, value);
            }
        }

        /// <summary>数値引数1</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int NumberArg1
        {
            [Pure] get => numberArg1;
            set => SetField(ref numberArg1, value);
        }

        /// <summary>数値引数2</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int NumberArg2
        {
            [Pure] get => numberArg2;
            set => SetField(ref numberArg2, value);
        }

        /// <summary>数値引数3</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int NumberArg3
        {
            [Pure] get => numberArg3;
            set => SetField(ref numberArg3, value);
        }

        /// <summary>処理時間/間隔</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int ProcessTime
        {
            [Pure] get => processTime;
            set => SetField(ref processTime, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private CharaEffectType effectType = CharaEffectType.Flush;
        private int targetCharacterId;
        private int sequenceValue;
        private bool isMultiTarget;
        private int numberArg1;
        private int numberArg2;
        private int numberArg3;
        private int processTime;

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
        public CharacterEffect(ICharacterEffectSettings settings)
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
                settings.EffectType is null,
                nameof(settings),
                nameof(settings.EffectType)
            );

            TargetCharacterId = settings.TargetCharacterId;
            IsMultiTarget = settings.IsMultiTarget;
            SequenceValue = settings.SequenceValue;
            EffectType = settings.EffectType;
            NumberArg1 = settings.NumberArg1;
            NumberArg2 = settings.NumberArg2;
            NumberArg3 = settings.NumberArg3;
            ProcessTime = settings.ProcessTime;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x08,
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
        public CharacterEffect() : this(new CharacterEffectSettings())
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
        /// <param name="index">[Range(0, 7)] インデックス</param>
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
                        (byte)(EffectType.Code + TargetCode),
                        0x00,
                        0x00,
                        0x00,
                    };
                    return bytes.ToInt32(Endian.Little);

                case 2:
                    return ProcessTime;

                case 3:
                    return TargetCharacterId;

                case 4:
                    // 未使用
                    return 0;

                case 5:
                    return NumberArg1;

                case 6:
                    return NumberArg2;

                case 7:
                    return NumberArg3;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 7, index)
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
        /// <param name="index">[Range(1, 7)] インデックス</param>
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
                    var bytes = value.ToBytes(Endian.Little);
                    EffectType = CharaEffectType.FromByte((byte)(bytes[0] & 0xF0));
                    return;

                case 2:
                    ProcessTime = value;
                    return;

                case 3:
                    TargetCharacterId = value;
                    return;

                case 4:
                    return;

                case 5:
                    NumberArg1 = value;
                    return;

                case 6:
                    NumberArg2 = value;
                    return;

                case 7:
                    NumberArg3 = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 7, index)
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
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharacterEffectSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && TargetCharacterId == other.TargetCharacterId
                   && IsMultiTarget == other.IsMultiTarget
                   && SequenceValue == other.SequenceValue
                   && EffectType == other.EffectType
                   && NumberArg1 == other.NumberArg1
                   && NumberArg2 == other.NumberArg2
                   && NumberArg3 == other.NumberArg3
                   && ProcessTime == other.ProcessTime
                ;
        }

        #endregion

        #endregion
    }
}
