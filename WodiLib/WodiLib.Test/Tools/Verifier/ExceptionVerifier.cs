using System;
using NUnit.Framework;

namespace WodiLib.Test.Tools
{
    /// <summary>
    ///     例外検証設定
    /// </summary>
    internal static class ExceptionVerifier
    {
        internal delegate string MakeIsTypeCustomMessage(Type expected, Exception actual);

        /// <summary>
        ///     値が指定した型であることを検証する。
        /// </summary>
        /// <param name="expected">比較する値</param>
        /// <param name="customMessage">値が一致しなかった場合のカスタムメッセージ</param>
        /// <returns></returns>
        public static ValueVerifier<Exception> IsType(Type expected, MakeIsTypeCustomMessage? customMessage = null)
            => new(actual => Assert.AreEqual(
                    expected,
                    actual.GetType(),
                    customMessage?.Invoke(expected, actual)
                    ?? $"Expected: {expected}\n"
                    + $"  But was: {actual.GetType()}\n"
                    + $"{actual}"
                )
            );

        /// <summary>
        ///     値が指定した型かつ指定したメッセージであることを検証する。
        /// </summary>
        /// <remarks>
        ///     <paramref name="expectedMessage"/> は <see cref="WodiLib.Sys.ErrorMessage"/> のメソッド経由で
        ///     組み立てること（文面のハードコードは避け、意図したテンプレートとの同一性を検証する）。
        /// </remarks>
        /// <param name="expected">期待する例外型</param>
        /// <param name="expectedMessage">期待する例外メッセージ</param>
        /// <returns></returns>
        public static ValueVerifier<Exception> IsTypeAndMessage(Type expected, string expectedMessage)
            => new(actual =>
                {
                    Assert.AreEqual(
                        expected,
                        actual.GetType(),
                        $"Expected: {expected}\n"
                        + $"  But was: {actual.GetType()}\n"
                        + $"{actual}"
                    );
                    Assert.AreEqual(
                        expectedMessage,
                        actual.Message,
                        $"Expected message: {expectedMessage}\n"
                        + $"  But was: {actual.Message}"
                    );
                }
            );
    }
}
