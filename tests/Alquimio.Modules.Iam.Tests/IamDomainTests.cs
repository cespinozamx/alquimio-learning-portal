using Alquimio.Modules.Iam.Domain.Consents;
using Alquimio.Modules.Iam.Domain.DataSubjectRequests;
using Alquimio.Modules.Iam.Domain.Roles;
using Alquimio.Modules.Iam.Domain.Users;

namespace Alquimio.Modules.Iam.Tests;

// ST-1.11 entities (doc 15 §2, D-28), unit level. Added in ST-1.07: the coverage gate (doc 18 §3) showed these rules untested.
public sealed class IamDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact(DisplayName = "ST-1.11 a provisioned profile starts pending attestation, with the system theme")]
    public void ST_1_11_provision_defaults()
    {
        var id = Guid.NewGuid();

        var profile = UserProfile.Provision(id, "auth0|abc", "ana@example.com", "Ana", SupportedLocales.English, Now);

        profile.Id.ShouldBe(id);
        profile.ExternalSubject.ShouldBe("auth0|abc");
        profile.PreferredLocale.ShouldBe("en");
        profile.Status.ShouldBe(UserStatus.PendingAttestation);
        profile.Theme.ShouldBe(Theme.System);
        profile.AgeAttestedAt.ShouldBeNull();
        (profile.CreatedAt, profile.UpdatedAt).ShouldBe((Now, Now));
    }

    [Theory(DisplayName = "ST-1.11 provisioning rejects invalid input")]
    [InlineData("", "es-419", 0, 0)]
    [InlineData("auth0|abc", "fr", 0, 0)]
    [InlineData("auth0|abc", "es-419", UserProfile.EmailMaxLength + 1, 0)]
    [InlineData("auth0|abc", "es-419", 0, UserProfile.DisplayNameMaxLength + 1)]
    public void ST_1_11_provision_validates(string subject, string locale, int emailLength, int nameLength) =>
        Should.Throw<ArgumentException>(() => UserProfile.Provision(
            Guid.NewGuid(), subject, emailLength == 0 ? null : new string('e', emailLength),
            nameLength == 0 ? null : new string('n', nameLength), locale, Now));

    [Fact(DisplayName = "ST-1.11 provisioning rejects an external subject longer than the column")]
    public void ST_1_11_provision_rejects_long_subject() =>
        Should.Throw<ArgumentOutOfRangeException>(() => UserProfile.Provision(
            Guid.NewGuid(), new string('s', UserProfile.ExternalSubjectMaxLength + 1), null, null, SupportedLocales.Default, Now));

    [Fact(DisplayName = "ST-1.11 attesting age activates the profile once; a second attestation changes nothing (D-28)")]
    public void ST_1_11_attestation_is_idempotent()
    {
        var profile = UserProfile.Provision(Guid.NewGuid(), "auth0|abc", null, null, SupportedLocales.Default, Now);

        profile.AttestAge(Now.AddMinutes(1));
        profile.AttestAge(Now.AddMinutes(2));

        profile.Status.ShouldBe(UserStatus.Active);
        profile.AgeAttestedAt.ShouldBe(Now.AddMinutes(1));
        profile.UpdatedAt.ShouldBe(Now.AddMinutes(1));
    }

    [Theory(DisplayName = "ST-1.11 only es-419 and en are supported locales")]
    [InlineData("es-419", true)]
    [InlineData("en", true)]
    [InlineData("es", false)]
    [InlineData("EN", false)]
    [InlineData(null, false)]
    public void ST_1_11_supported_locales(string? locale, bool supported) =>
        SupportedLocales.IsSupported(locale).ShouldBe(supported);

    [Fact(DisplayName = "ST-1.11 a role assignment is active until revoked; revoking twice keeps the first revocation")]
    public void ST_1_11_role_revocation_is_idempotent()
    {
        var admin = Guid.NewGuid();
        var assignment = RoleAssignment.Assign(Guid.NewGuid(), Guid.NewGuid(), Role.Author, admin, Now);
        assignment.IsActive.ShouldBeTrue();
        assignment.AssignedBy.ShouldBe(admin);

        var revoker = Guid.NewGuid();
        assignment.Revoke(revoker, Now.AddDays(1));
        assignment.Revoke(Guid.NewGuid(), Now.AddDays(2));

        assignment.IsActive.ShouldBeFalse();
        (assignment.RevokedBy, assignment.RevokedAt).ShouldBe((revoker, Now.AddDays(1)));
    }

    [Fact(DisplayName = "ST-1.11 a consent records type, policy version, decision and time (T-16)")]
    public void ST_1_11_consent_record()
    {
        var userId = Guid.NewGuid();

        var consent = Consent.Record(Guid.NewGuid(), userId, ConsentType.Privacy, "2026-11", granted: true, Now);

        (consent.UserId, consent.ConsentType, consent.PolicyVersion, consent.Granted, consent.RecordedAt)
            .ShouldBe((userId, ConsentType.Privacy, "2026-11", true, Now));
    }

    [Theory(DisplayName = "ST-1.11 a consent needs a policy version that fits the column")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("v-0123456789-0123456789-0123456789")]
    public void ST_1_11_consent_validates_policy_version(string policyVersion) =>
        Should.Throw<ArgumentException>(() => Consent.Record(Guid.NewGuid(), Guid.NewGuid(), ConsentType.Terms, policyVersion, true, Now));

    [Fact(DisplayName = "ST-1.11 a data-subject request starts submitted and unhandled")]
    public void ST_1_11_data_subject_request_submit()
    {
        var request = DataSubjectRequest.Submit(Guid.NewGuid(), Guid.NewGuid(), DataSubjectRequestType.Export, Now);

        request.Status.ShouldBe(DataSubjectRequestStatus.Submitted);
        request.RequestType.ShouldBe(DataSubjectRequestType.Export);
        request.RequestedAt.ShouldBe(Now);
        request.HandledBy.ShouldBeNull();
        request.CompletedAt.ShouldBeNull();
    }
}
