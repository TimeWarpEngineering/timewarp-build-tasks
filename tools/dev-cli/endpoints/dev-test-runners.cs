#region Purpose
// Run the solution's Jaribu tests through Microsoft.Testing.Platform.
#endregion

namespace DevCli;

internal static partial class DevTestRunners
{
  static partial void ConfigureRunner(TestCommand testCommand, ref IDevTestRunner? devTestRunner) =>
    devTestRunner = new DotNetDevTestRunner();
}
