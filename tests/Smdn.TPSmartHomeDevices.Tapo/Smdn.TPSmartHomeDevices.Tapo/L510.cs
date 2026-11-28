// SPDX-FileCopyrightText: 2026 smdn <smdn@smdn.jp>
// SPDX-License-Identifier: MIT
using System;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;

using NUnit.Framework;

using Smdn.TPSmartHomeDevices.Tapo.Protocol;

namespace Smdn.TPSmartHomeDevices.Tapo;

[TestFixture]
[NonParallelizable]
public class L510Tests {
  private ServiceCollection? services;

  [OneTimeSetUp]
  public void SetUp()
  {
    services = new ServiceCollection();

    services.AddTapoBase64EncodedCredential(
      base64UserNameSHA1Digest: Convert.ToBase64String(Encoding.UTF8.GetBytes("user")),
      base64Password: Convert.ToBase64String(Encoding.UTF8.GetBytes("pass"))
    );
  }

  [Test]
  public new void ToString()
    => ConcreteTapoDeviceCommonTests.TestToString<L510>();

  [TestCaseSource(typeof(ConcreteTapoDeviceCommonTests), nameof(ConcreteTapoDeviceCommonTests.YieldTestCases_Ctor_ArgumentException))]
  public void Ctor_ArgumentException(Type[] ctorParameterTypes, object?[] ctorParameters, Type? expectedExceptionType, string expectedParamName)
    => ConcreteTapoDeviceCommonTests.TestCtor_ArgumentException<L510>(ctorParameterTypes, ctorParameters, expectedExceptionType, expectedParamName);

  [TestCase(0, "brightness")]
  [TestCase(101, "brightness")]
  public void SetBrightnessAsync_ArgumentOutOfRange(
    int newBrightness,
    string expectedParamName
  )
  {
    using var device = new L510(
      deviceEndPoint: new ThrowExceptionDeviceEndPoint(),
      serviceProvider: services!.BuildServiceProvider()
    );

    Assert.That(
      () => device.SetBrightnessAsync(brightness: newBrightness),
      Throws
        .TypeOf<ArgumentOutOfRangeException>()
        .ParamName.EqualTo(expectedParamName)
        .With.Property(nameof(ArgumentOutOfRangeException.ActualValue)).EqualTo(newBrightness)
    );
  }

  [Test]
  public async Task SetBrightnessAsync(
    [Values(1, 100)] int newBrightness
  )
  {
    var pseudoDevice = CommonPseudoTapoDevice.Configure(
      funcGenerateToken: static _ => "token",
      funcGeneratePassThroughResponse: (_, method, requestParams) => {
        Assert.That(method, Is.EqualTo("set_device_info"), "received request method");
        Assert.That(requestParams.GetProperty("device_on")!.GetBoolean(), Is.True);
        Assert.That(requestParams.GetProperty("brightness")!.GetInt32(), Is.EqualTo(newBrightness));
        return (
          KnownErrorCodes.Success,
          new PassThroughResponse<None>() {
            ErrorCode = KnownErrorCodes.Success,
            Result = default,
          }
        );
      }
    );

    using var device = new L510(
      deviceEndPoint: pseudoDevice.GetEndPoint(),
      serviceProvider: services!.BuildServiceProvider()
    );

    await device.SetBrightnessAsync(brightness: newBrightness);
  }
}
