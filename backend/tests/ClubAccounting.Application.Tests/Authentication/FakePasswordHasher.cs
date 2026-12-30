using ClubAccounting.Application.Authentication;

namespace ClubAccounting.Application.Tests.Authentication;

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public List<string> VerifiedHashes { get; } = [];

    public string DummyHash => "dummy";

    public string Hash(string password)
    {
        return "hash:" + password;
    }

    public bool Verify(string passwordHash, string password)
    {
        VerifiedHashes.Add(passwordHash);

        return passwordHash == Hash(password);
    }
}
