// SPDX-FileCopyrightText: 2026 smdn <smdn@smdn.jp>
// SPDX-License-Identifier: MIT
using System.Text.Json.Serialization;

namespace Smdn.TPSmartHomeDevices.Tapo;

internal static class TapoLightBulbPayloads {
  internal readonly record struct SetBrightnessParameter(
    [property: JsonPropertyName("brightness")] int Brightness
  ) {
#pragma warning disable CA1822
    [JsonPropertyName("device_on")]
    public bool DeviceOn => true;
#pragma warning restore CA1822
  }
}
