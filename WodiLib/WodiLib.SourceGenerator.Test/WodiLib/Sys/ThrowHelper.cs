using System;

// ReSharper disable once CheckNamespace

namespace WodiLib.Sys
{
    /// <summary>
    ///     生成コードが参照する WodiLib の ThrowHelper の代わり（このテストプロジェクトでのビルド用）
    /// </summary>
    public static class ThrowHelper
    {
        public static void ValidateArgumentNotNull(bool isThrow, string itemName)
        {
            if (isThrow) throw new ArgumentNullException(itemName);
        }

        public static void ValidateArgumentValueRange(bool isThrow, string itemName, params object[] args)
        {
            if (isThrow) throw new ArgumentOutOfRangeException(itemName);
        }
    }
}
