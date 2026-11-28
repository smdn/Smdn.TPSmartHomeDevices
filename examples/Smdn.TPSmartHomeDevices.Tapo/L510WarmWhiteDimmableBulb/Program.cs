// SPDX-FileCopyrightText: 2026 smdn <smdn@smdn.jp>
// SPDX-License-Identifier: MIT
using System.Net;

using Smdn.TPSmartHomeDevices.Tapo;

using var bulb = new L510(IPAddress.Parse("192.0.2.1"), "user@mail.test", "password");

foreach (var brightness in new int[] { 1, 25, 50, 75, 100 }) {
  await bulb.SetBrightnessAsync(brightness: brightness);

  await Task.Delay(1000);
}

await bulb.TurnOffAsync();
