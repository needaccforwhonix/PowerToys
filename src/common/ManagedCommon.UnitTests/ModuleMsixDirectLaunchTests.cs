// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ManagedCommon.UnitTests;

[TestClass]
public sealed class ModuleMsixDirectLaunchTests
{
    [TestMethod]
    public void StartMenuLaunchIsDirect()
    {
        Assert.IsTrue(ModuleMsixDirectLaunch.IsDirectLaunch([]));
    }

    [TestMethod]
    public void RunnerLaunchIsNotDirect()
    {
        Assert.IsFalse(ModuleMsixDirectLaunch.IsDirectLaunch(["4242"]));
    }

    [TestMethod]
    public void ElevatedRelaunchIsNeitherDirectNorRunnerLaunch()
    {
        var relaunchArgs = ModuleMsixDirectLaunch.GetRelaunchArguments(["C:\\some path"]);

        Assert.IsFalse(ModuleMsixDirectLaunch.IsDirectLaunch(relaunchArgs));
        Assert.IsFalse(int.TryParse(relaunchArgs[^1], out _), "The app would wait on a runner that doesn't exist.");
        Assert.AreEqual("C:\\some path", relaunchArgs[^1]);
    }

    [TestMethod]
    public void ModuleEnabledReadsGeneralSettings()
    {
        const string json = """{"enabled":{"Hosts":true,"EnvironmentVariables":false}}""";

        Assert.IsTrue(ModuleMsixDirectLaunch.IsModuleEnabled(json, "Hosts"));
        Assert.IsFalse(ModuleMsixDirectLaunch.IsModuleEnabled(json, "EnvironmentVariables"));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("{")]
    [DataRow("""{"enabled":{}}""")]
    [DataRow("""{"enabled":{"Hosts":"yes"}}""")]
    public void ModuleIsOffWithoutAValidSetting(string json)
    {
        Assert.IsFalse(ModuleMsixDirectLaunch.IsModuleEnabled(json, "Hosts"));
    }

    [TestMethod]
    public void LaunchAsAdministratorReadsModuleSettings()
    {
        Assert.IsFalse(ModuleMsixDirectLaunch.LaunchAsAdministrator("""{"properties":{"LaunchAdministrator":{"value":false}}}"""));
        Assert.IsTrue(ModuleMsixDirectLaunch.LaunchAsAdministrator("""{"properties":{"LaunchAdministrator":{"value":true}}}"""));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("{")]
    [DataRow("""{"properties":{}}""")]
    public void LaunchAsAdministratorDefaultsOn(string json)
    {
        Assert.IsTrue(ModuleMsixDirectLaunch.LaunchAsAdministrator(json));
    }
}
