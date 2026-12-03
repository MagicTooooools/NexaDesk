using NexaDesk.Localization;
using NexaDesk.Proto;
using NexaDesk.ViewModels;
using Xunit;

namespace NexaDesk.Tests;

/// <summary>
/// Keyboard settings are for this viewer's own system controlling the other one (issue #10:
/// on Windows the page offered only the Mac-as-controller rules, such as Cmd → Win).
/// </summary>
public class KeyboardTargetsTests
{
    [Fact]
    public void A_mac_edits_its_rules_for_windows_and_for_a_mac()
    {
        var keymap = new FakeKeymap { Local = RemoteOs.Macos };
        var vm = new KeyboardSettingsViewModel(keymap);
        Assert.Equal([RemoteOs.Windows, RemoteOs.Macos], vm.Targets.Select(t => t.Os));
        Assert.Equal([L.Get("Keyboard.TargetWindows"), L.Get("Keyboard.TargetMac")], vm.Targets.Select(t => t.Label));
        Assert.Equal(RemoteOs.Windows, vm.Target.Os);
        Assert.Equal(RemoteOs.Windows, keymap.Read.Last());
    }

    [Fact]
    public void A_windows_pc_edits_its_rules_for_a_mac_first_and_for_windows()
    {
        var keymap = new FakeKeymap { Local = RemoteOs.Windows };
        var vm = new KeyboardSettingsViewModel(keymap);
        Assert.Equal([RemoteOs.Macos, RemoteOs.Windows], vm.Targets.Select(t => t.Os));
        Assert.Equal(
            [L.Get("Keyboard.TargetMacFromWindows"), L.Get("Keyboard.TargetWindowsFromWindows")],
            vm.Targets.Select(t => t.Label));
        Assert.DoesNotContain(vm.Targets, t => t.Label.Contains("Mac →"));
        // The Mac target is chosen, and its rules are what the page reads.
        Assert.Equal(RemoteOs.Macos, vm.Target.Os);
        Assert.Equal(RemoteOs.Macos, keymap.Read.Last());
        vm.Target = vm.Targets[1];
        Assert.Equal(RemoteOs.Windows, keymap.Read.Last());
    }
}
