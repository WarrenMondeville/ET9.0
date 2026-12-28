using NUnit.Framework;

namespace Lemon.ClientTests
{
    [SetUpFixture]
    public class ClientTestSession
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            ClientTestHost.EnsureInitialized();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ClientTestHost.Shutdown();
        }
    }
}
