// Where a setting lives: this device only, or the account too, with the switch between them.
var settingKey = key;
var local = Computed(() => Settings.IsDeviceOnly(settingKey));
