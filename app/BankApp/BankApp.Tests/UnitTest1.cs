namespace BankApp.Tests;

public class BankAccountTests
{
    private BankAccount _account = null!;

    [SetUp]
    public void Setup()
    {
        _account = new BankAccount("Alice", 100m);
    }

    // --- Constructor Tests ---

    [Test]
    public void Constructor_ValidArgs_CreatesAccount()
    {
        var acc = new BankAccount("Bob", 50m);
        Assert.That(acc.AccountHolder, Is.EqualTo("Bob"));
        Assert.That(acc.Balance, Is.EqualTo(50m));
    }

    [Test]
    public void Constructor_DefaultBalance_IsZero()
    {
        var acc = new BankAccount("Bob");
        Assert.That(acc.Balance, Is.EqualTo(0m));
    }

    [Test]
    public void Constructor_NegativeBalance_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BankAccount("Bob", -10m));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void Constructor_InvalidName_Throws(string? name)
    {
        Assert.Throws<ArgumentException>(() => new BankAccount(name!, 0m));
    }

    // --- Deposit Tests ---

    [Test]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        _account.Deposit(50m);
        Assert.That(_account.Balance, Is.EqualTo(150m));
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void Deposit_InvalidAmount_Throws(decimal amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _account.Deposit(amount));
    }

    // --- Withdraw Tests ---

    [Test]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        _account.Withdraw(40m);
        Assert.That(_account.Balance, Is.EqualTo(60m));
    }

    [Test]
    public void Withdraw_EntireBalance_LeavesZero()
    {
        _account.Withdraw(100m);
        Assert.That(_account.Balance, Is.EqualTo(0m));
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void Withdraw_InvalidAmount_Throws(decimal amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _account.Withdraw(amount));
    }

    [Test]
    public void Withdraw_InsufficientFunds_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _account.Withdraw(200m));
    }

    // --- Transfer Tests ---

    [Test]
    public void TransferTo_ValidAmount_MovesBalance()
    {
        var target = new BankAccount("Bob", 50m);
        _account.TransferTo(target, 30m);

        Assert.That(_account.Balance, Is.EqualTo(70m));
        Assert.That(target.Balance, Is.EqualTo(80m));
    }

    [Test]
    public void TransferTo_InsufficientFunds_Throws()
    {
        var target = new BankAccount("Bob");
        Assert.Throws<InvalidOperationException>(() => _account.TransferTo(target, 200m));
    }

    [Test]
    public void TransferTo_NullTarget_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _account.TransferTo(null!, 10m));
    }
}
