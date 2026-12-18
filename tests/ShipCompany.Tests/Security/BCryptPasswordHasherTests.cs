using ShipCompany.Infrastructure.Security;

namespace ShipCompany.Tests.Security;

public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_ProducesBcryptHash_NotPlaintext()
    {
        var hash = _hasher.Hash("S3cure-Pass!");

        Assert.StartsWith("$2", hash);
        Assert.NotEqual("S3cure-Pass!", hash);
    }

    [Fact]
    public void Hash_AppliesSalt_SamePasswordProducesDifferentHashes()
    {
        var first = _hasher.Hash("S3cure-Pass!");
        var second = _hasher.Hash("S3cure-Pass!");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Verify_ReturnsTrue_ForCorrectPassword()
    {
        var hash = _hasher.Hash("S3cure-Pass!");

        Assert.True(_hasher.Verify("S3cure-Pass!", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForWrongPassword()
    {
        var hash = _hasher.Hash("S3cure-Pass!");

        Assert.False(_hasher.Verify("Wrong-Pass!", hash));
    }
}
