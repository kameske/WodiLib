// ========================================
// Project Name : WodiLib
// File Name    : ChoiceStartForkingSpecialInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     イベントコマンド・選択肢・分岐開始（特殊分岐）共通処理委譲クラス
    /// </summary>
    internal class ChoiceStartForkingSpecialInternal : ModelBase
    {
        #region Properties

        #region public

        public byte NumberVariableCount => 0x02;

        public byte StringVariableCount => 0x00;

        /// <summary>選択肢コード</summary>
        public byte ChoiceCode { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private readonly EventCommandCode eventCommandCode;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChoiceStartForkingSpecialInternal(
            EventCommandCode eventCommandCode,
            byte choiceCode
        )
        {
            this.eventCommandCode = eventCommandCode;
            ChoiceCode = choiceCode;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return eventCommandCode.Code;

                case 1:
                    byte[] bytes =
                    {
                        ChoiceCode, 0x00, 0x00, 0x00,
                    };
                    return bytes.ToInt32(Endian.Little);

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
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <remarks>
        ///     選択肢の特殊分岐種別を切り替えたい場合、このインスタンスを
        ///     <see cref="ChoiceStartForkingCancel"/>,
        ///     <see cref="ChoiceStartForkingForceExit"/>,
        ///     <see cref="ChoiceStartForkingLeftKey"/>,
        ///     <see cref="ChoiceStartForkingRightKey"/>
        ///     のインスタンスで上書きすること。
        ///     数値引数1の更新には対応していない。
        /// </remarks>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が 1以外 の場合。
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     <paramref name="index"/> が 1 の場合。
        /// </exception>
        public void SetSafetyNumberVariable(int index, int value)
        {
            if (index == 1)
            {
                if (value == GetSafetyNumberVariable(1))
                {
                    // 現在の分岐種別と同一値の再設定（デシリアライズ往復など）は許容し、何もしない
                    return;
                }

                // 選択肢種別コード: クラスインスタンスを入れ替えてもらう
                throw new InvalidOperationException(
                    "分岐種別を切り替えたい場合は ChoiceStartForkingCancel, ChoiceStartForkingForceExit, "
                    + "ChoiceStartForkingLeftKey, ChoiceStartForkingRightKey のインスタンスで"
                    + "このインスタンスを上書きしてください。"
                );
            }

            throw new ArgumentOutOfRangeException(
                ErrorMessage.OutOfRange(nameof(index), 1, 1, index)
            );
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        #endregion
    }
}
