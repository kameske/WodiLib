using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class PictureDrawCanSameIntTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region public

        #region Value

        /// <summary>
        ///     プロパティ Value の取得・編集に成功すること。（非同値 → 非同値 への編集）
        /// </summary>
        [Test]
        public static void ValueGetAndSetTest_Success_NoSame2NoSame()
        {
            var instance = new PictureDrawCanSameInt(156);
            var setItem = 123;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDrawCanSameInt.Value),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Value = v,
                getter: x => x.Value,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );

            Assert.IsFalse(instance.IsSame);
        }

        /// <summary>
        ///     プロパティ Value の取得・編集に成功すること。（非同値 → 同値 への編集）
        /// </summary>
        [Test]
        public static void ValueGetAndSetTest_Success_NoSame2IsSame()
        {
            var instance = new PictureDrawCanSameInt(156);
            var setItem = -1000000;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDrawCanSameInt.Value),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Value = v,
                getter: x => x.Value,
                expectedNotifyProperties: new[] { nameof(PictureDrawCanSameInt.IsSame) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );

            Assert.IsTrue(instance.IsSame);
        }

        /// <summary>
        ///     プロパティ Value の取得・編集に成功すること。（同値 → 非同値 への編集）
        /// </summary>
        [Test]
        public static void ValueGetAndSetTest_Success_IsSame2NoSame()
        {
            var instance = new PictureDrawCanSameInt(156)
            {
                IsSame = true,
            };
            var setItem = 123;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDrawCanSameInt.Value),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Value = v,
                getter: x => x.Value,
                expectedNotifyProperties: new[] { nameof(PictureDrawCanSameInt.IsSame) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );

            Assert.IsFalse(instance.IsSame);
        }

        /// <summary>
        ///     プロパティ Value の取得・編集に成功すること。（同値 → 同値 への編集）
        /// </summary>
        [Test]
        public static void ValueGetAndSetTest_Success_IsSame2IsSame()
        {
            var instance = new PictureDrawCanSameInt(156)
            {
                IsSame = true,
            };
            var setItem = -1000000;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDrawCanSameInt.Value),
                setItem,
                isValueEqualsBefore: true,
                setter: (x, v) => x.Value = v,
                getter: x => x.Value,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );

            Assert.IsTrue(instance.IsSame);
        }

        #endregion

        #endregion

        #endregion
    }
}
