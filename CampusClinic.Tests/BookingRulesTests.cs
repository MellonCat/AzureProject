using CampusClinic.Api.Services;

namespace CampusClinic.Tests;

public class BookingRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 12, 0, 0, DateTimeKind.Local);

    [Fact] public void FutureStartIsValid() => Assert.True(BookingRules.IsValidWindow(Now.AddDays(1), Now.AddDays(1).AddMinutes(30), Now));
    [Fact] public void PastStartIsInvalid() => Assert.False(BookingRules.IsValidWindow(Now.AddMinutes(-1), Now.AddMinutes(29), Now));
    [Fact] public void StartEqualToNowIsInvalid() => Assert.False(BookingRules.IsValidWindow(Now, Now.AddMinutes(30), Now));
    [Fact] public void EndBeforeStartIsInvalid() => Assert.False(BookingRules.IsValidWindow(Now.AddDays(1), Now, Now));
    [Fact] public void EqualStartAndEndIsInvalid() => Assert.False(BookingRules.IsValidWindow(Now.AddDays(1), Now.AddDays(1), Now));
    [Fact] public void ThirtyMinuteAppointmentAllowed() => Assert.True(BookingRules.IsAllowedDuration(Now, Now.AddMinutes(30)));
    [Fact] public void SixtyMinuteAppointmentRejected() => Assert.False(BookingRules.IsAllowedDuration(Now, Now.AddMinutes(60)));
    [Fact] public void TwentyMinuteAppointmentRejected() => Assert.False(BookingRules.IsAllowedDuration(Now, Now.AddMinutes(20)));
    [Fact] public void NonAlignedStartRejected() => Assert.False(BookingRules.IsAllowedDuration(Now.AddMinutes(15), Now.AddMinutes(45)));
    [Fact] public void PendingBookingBlocksTime() => Assert.True(BookingRules.IsBlockingStatus("Pending"));
    [Fact] public void ApprovedBookingBlocksTime() => Assert.True(BookingRules.IsBlockingStatus("Approved"));
    [Fact] public void RejectedBookingDoesNotBlockTime() => Assert.False(BookingRules.IsBlockingStatus("Rejected"));
    [Fact] public void CancelledBookingDoesNotBlockTime() => Assert.False(BookingRules.IsBlockingStatus("Cancelled"));
    [Fact] public void ExactSameIntervalOverlaps() => Assert.True(BookingRules.Overlaps(Now, Now.AddMinutes(30), Now, Now.AddMinutes(30)));
    [Fact] public void PartialOverlapDetected() => Assert.True(BookingRules.Overlaps(Now, Now.AddHours(1), Now.AddMinutes(30), Now.AddMinutes(90)));
    [Fact] public void AdjacentIntervalsDoNotOverlap() => Assert.False(BookingRules.Overlaps(Now, Now.AddMinutes(30), Now.AddMinutes(30), Now.AddHours(1)));
    [Fact] public void SeparateIntervalsDoNotOverlap() => Assert.False(BookingRules.Overlaps(Now, Now.AddMinutes(30), Now.AddHours(1), Now.AddMinutes(90)));
    [Fact] public void OwnerMayCancelMoreThan24HoursBefore() => Assert.True(BookingRules.CanCancel("Approved", Now.AddHours(25), Now));
    [Fact] public void CannotCancelExactly24HoursBefore() => Assert.False(BookingRules.CanCancel("Pending", Now.AddHours(24), Now));
    [Fact] public void CannotCancelWithin24Hours() => Assert.False(BookingRules.CanCancel("Approved", Now.AddHours(2), Now));
    [Fact] public void RejectedBookingCannotBeCancelled() => Assert.False(BookingRules.CanCancel("Rejected", Now.AddDays(2), Now));
}
