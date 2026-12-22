using FluentAssertions;
using ViscaCameraPlugin;
using Xunit;

namespace PepperDash.Essentials.Plugins.Camera.Visca.Tests;

public class CameraStandbyTests
{
    private readonly List<string> _sent = [];
    private readonly List<string> _warnings = [];
    private readonly CameraStandby _camera;

    public CameraStandbyTests() => _camera = new CameraStandby(
        on => _sent.Add(on ? "wake" : "sleep"),
        p => _sent.Add($"preset {p}"),
        _warnings.Add);

    [Fact]
    public void Privacy_puts_the_camera_to_sleep_and_wakes_it_after()
    {
        _camera.SetPrivacy(true);
        _camera.Reported(awake: false);
        _camera.SetPrivacy(false);
        _camera.Reported(awake: true);

        _sent.Should().Equal("sleep", "wake");
        _warnings.Should().BeEmpty();
    }

    [Fact]
    public void A_preset_recalled_while_the_camera_wakes_is_sent_once_it_has()
    {
        _camera.SetPrivacy(true);
        _camera.SetPrivacy(false);

        _camera.RecallPreset(1).Should().BeTrue();
        _camera.RecallPreset(2);
        _sent.Should().Equal("sleep", "wake");

        _camera.Reported(awake: true);
        _camera.Reported(awake: true);
        _sent.Should().Equal("sleep", "wake", "preset 2");
    }

    [Fact]
    public void A_preset_for_a_camera_nothing_has_put_to_sleep_goes_straight_out()
    {
        _camera.RecallPreset(1).Should().BeTrue();

        _sent.Should().Equal("preset 1");
    }

    [Fact]
    public void A_preset_is_dropped_while_private_and_does_not_move_the_camera_afterwards()
    {
        _camera.SetPrivacy(true);

        _camera.RecallPreset(1).Should().BeFalse();
        _camera.SetPrivacy(false);
        _camera.Reported(awake: true);

        _sent.Should().Equal("sleep", "wake");
    }

    [Fact]
    public void Powering_on_does_not_wake_a_private_camera_but_ending_privacy_then_does()
    {
        _camera.SetPower(false);
        _camera.SetPrivacy(true);
        _camera.SetPower(true);
        _sent.Should().NotContain("wake");

        _camera.SetPrivacy(false);
        _sent.Last().Should().Be("wake");
    }

    [Fact]
    public void Ending_privacy_does_not_wake_a_camera_that_was_powered_off()
    {
        _camera.SetPower(false);
        _camera.SetPrivacy(true);
        _camera.SetPrivacy(false);

        _sent.Should().NotContain("wake");
    }

    [Fact]
    public void Nor_one_found_asleep_after_a_restart()
    {
        _camera.Reported(awake: false);
        _camera.SetPrivacy(true);
        _camera.SetPrivacy(false);

        _sent.Should().NotContain("wake");
    }

    [Fact]
    public void A_camera_that_missed_being_put_to_sleep_or_restarted_is_told_again()
    {
        _camera.SetPrivacy(true);

        for (var i = 0; i < 5; i++) _camera.Reported(awake: true);

        _sent.Should().Equal(Enumerable.Repeat("sleep", 6));
        _warnings.Should().HaveCount(5);
    }

    [Fact]
    public void Powered_off_straight_after_privacy_ends_it_ends_up_off_even_if_the_second_command_was_missed()
    {
        // What shutting down a private room does.
        _camera.SetPrivacy(true);
        _camera.SetPrivacy(false);
        _camera.SetPower(false);

        _camera.Reported(awake: true);

        _sent.Should().Equal("sleep", "wake", "sleep", "sleep");
    }

    [Fact]
    public void A_camera_that_does_not_wake_is_told_again_a_few_times_and_keeps_its_preset()
    {
        _camera.SetPower(true);
        _camera.RecallPreset(1);

        for (var i = 0; i < 10; i++) _camera.Reported(awake: false);
        _sent.Count(s => s == "wake").Should().Be(1 + CameraStandby.WakeRetries);

        _camera.Reported(awake: true);
        _sent.Last().Should().Be("preset 1");
    }

    [Fact]
    public void A_camera_put_to_sleep_by_something_else_is_left_alone()
    {
        _camera.SetPower(true);
        _camera.Reported(awake: true);
        _camera.Reported(awake: false);

        _sent.Should().Equal("wake");
    }
}
