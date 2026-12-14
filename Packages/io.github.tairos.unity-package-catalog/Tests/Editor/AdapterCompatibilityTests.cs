using NUnit.Framework;

namespace UnityPackageCatalog.Tests
{
    public class AdapterCompatibilityTests
    {
        [TestCase("6000.6.0f1")]
        [TestCase("6000.6.3f1")]
        [TestCase("6000.7.0f1")]
        [TestCase("6000.7.2b1")]
        public void SupportedEditorMinorsAreAccepted(string version) =>
            Assert.That(NativeCatalogBridge.IsSupportedVersion(version), Is.True);

        [TestCase("6000.5.4f1")]
        [TestCase("6000.8.0a1")]
        [TestCase("6000.60.0f1")]
        [TestCase("6000.70.0f1")]
        [TestCase("2022.3.0f1")]
        public void OtherEditorVersionsAreRejected(string version) =>
            Assert.That(NativeCatalogBridge.IsSupportedVersion(version), Is.False);
    }
}
