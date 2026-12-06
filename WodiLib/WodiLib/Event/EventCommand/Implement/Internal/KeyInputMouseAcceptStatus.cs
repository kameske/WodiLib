// ========================================
// Project Name : WodiLib
// File Name    : KeyInputMouseAcceptStatus.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal class KeyInputMouseAcceptStatus : ModelBase
    {
        #region Constants

        #region private

        private const byte FlgAcceptLeftClick = 0x10;
        private const byte FlgAcceptRightClick = 0x20;
        private const byte FlgAcceptCenterClick = 0x40;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        /// <summary>読み込み対象</summary>
        public KeyInputMouseTarget Target
        {
            [Pure] get => target;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Target));

                SetField(ref target, value);
            }
        }

        /// <summary>左クリック</summary>
        public bool IsAcceptLeftClick
        {
            [Pure] get => isAcceptLeftClick;
            set => SetField(ref isAcceptLeftClick, value);
        }

        /// <summary>右クリック</summary>
        public bool IsAcceptRightClick
        {
            [Pure] get => isAcceptRightClick;
            set => SetField(ref isAcceptRightClick, value);
        }

        /// <summary>中クリック</summary>
        public bool IsAcceptCenterClick
        {
            [Pure] get => isAcceptCenterClick;
            set => SetField(ref isAcceptCenterClick, value);
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private KeyInputMouseTarget target;

        private bool isAcceptLeftClick;

        private bool isAcceptRightClick;

        private bool isAcceptCenterClick;

        #endregion

        public KeyInputMouseAcceptStatus(byte flags = 0)
        {
            var targetByte = (byte)(flags & 0x0F);
            target = KeyInputMouseTarget.FromByte(targetByte);

            IsAcceptLeftClick = (flags & FlgAcceptLeftClick) != 0;
            IsAcceptRightClick = (flags & FlgAcceptRightClick) != 0;
            IsAcceptCenterClick = (flags & FlgAcceptCenterClick) != 0;
        }

        public byte ToByte()
        {
            var result = Target.Code;
            if (IsAcceptLeftClick) result += FlgAcceptLeftClick;
            if (IsAcceptRightClick) result += FlgAcceptRightClick;
            if (IsAcceptCenterClick) result += FlgAcceptCenterClick;
            return result;
        }
    }
}
