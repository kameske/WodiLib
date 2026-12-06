// ========================================
// Project Name : WodiLib
// File Name    : PartyGraphicInternal.cs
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
    /// <summary>
    ///     イベントコマンド・パーティ画像共通処理委譲クラス
    /// </summary>
    internal class PartyGraphicInternal : ModelBase
    {
        #region Constants

        #region private

        /// <summary>処理対象変数指定フラグ値</summary>
        private const byte FlgTargetValue = 0x01;

        /// <summary>変数で指定する場合の操作対象の既定値</summary>
        private const int DefaultTargetValue = 3000000;

        /// <summary>ファイル名で指定する場合の操作対象の既定値</summary>
        private const string DefaultTargetString = "";

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Delegates

        public delegate byte GetNumberVariableCount();

        /// <summary>
        ///     文字列変数の数取得処理
        /// </summary>
        public delegate byte GetStringVariableCount();

        public delegate byte GetExecCode();

        public delegate void SetExecCode(byte execCode);

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>処理対象数値変数指定フラグ（対象文字列指定のとき<see langword="false"/>）</summary>
        public bool IsTargetingValue
        {
            [Pure] get => isTargetingValue;
            set
            {
                if (isTargetingValue == value) return;

                SetField(ref isTargetingValue, value);

                // 指定方法を切り替えた場合、操作対象を切り替え後の指定方法の既定値に戻す
                Target = value
                    ? DefaultTargetValue
                    : DefaultTargetString;
            }
        }

        /// <summary>処理内容</summary>
        public byte ExecCode
        {
            [Pure] get => execCodeGetter.Invoke();
        }

        /// <summary>操作対象序列</summary>
        public int TargetIndex
        {
            [Pure] get => targetIndex;
            set => SetField(ref targetIndex, value);
        }

        /// <summary>対象指定変数または対象ファイル名</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public IntOrStr Target
        {
            [Pure] get => target;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Target));
                SetField(ref target, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private readonly EventCommandCode eventCommandCode;

        private bool isTargetingValue;
        private int targetIndex;
        private IntOrStr target;

        private readonly GetExecCode execCodeGetter;
        private readonly SetExecCode execCodeSetter;
        private readonly GetNumberVariableCount numberVariableCountGetter;
        private readonly GetStringVariableCount stringVariableCountGetter;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PartyGraphicInternal(
            EventCommandCode eventCommandCode,
            bool isTargetingValue,
            int targetIndex,
            IntOrStr target,
            GetExecCode execCodeGetter,
            SetExecCode execCodeSetter,
            GetNumberVariableCount numberVariableCountGetter,
            GetStringVariableCount stringVariableCountGetter
        )
        {
            this.eventCommandCode = eventCommandCode;
            this.isTargetingValue = isTargetingValue;
            this.targetIndex = targetIndex;
            this.target = target;
            this.execCodeGetter = execCodeGetter;
            this.execCodeSetter = execCodeSetter;
            this.numberVariableCountGetter = numberVariableCountGetter;
            this.stringVariableCountGetter = stringVariableCountGetter;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 1～3)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        public int GetSafetyNumberVariable(int index)
        {
            var max = numberVariableCountGetter.Invoke();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max <= index,
                nameof(index),
                index,
                0,
                max - 1
            );
            switch (index)
            {
                case 0:
                    return eventCommandCode.Code;

                case 1:
                {
                    var byte1 = (byte)(IsTargetingValue
                        ? FlgTargetValue
                        : 0x00);
                    return new byte[] { ExecCode, byte1, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                case 2:
                    return TargetIndex;

                case 3:
                    return Target.ToInt();

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            var max = stringVariableCountGetter.Invoke();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max <= index,
                nameof(index),
                index,
                0,
                max - 1
            );

            switch (index)
            {
                case 0:
                    return Target.ToStr();

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 0, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 1～3)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            var max = numberVariableCountGetter.Invoke();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max <= index,
                nameof(index),
                index,
                0,
                max - 1
            );
            switch (index)
            {
                case 1:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    execCodeSetter.Invoke(bytes[0]);
                    IsTargetingValue = (bytes[1] & FlgTargetValue) != 0;
                    return;
                }

                case 2:
                    TargetIndex = value;
                    return;

                case 3:
                    Target = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, max, index)
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            var max = stringVariableCountGetter.Invoke();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max <= index,
                nameof(index),
                index,
                0,
                max - 1
            );

            switch (index)
            {
                case 0:
                    Target = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        #endregion

        #endregion
    }
}
