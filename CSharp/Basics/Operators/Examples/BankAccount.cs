namespace Operators.Examples;

public enum BankAccountType
{
    Checking,
    Savings
}

public class BankAccount(long accountNumber, BankAccountType accountType, decimal balance)
{
    public long AccountNumber { get; } = accountNumber;
    public BankAccountType AccountType { get; } = accountType;
    public decimal Balance { get; } = balance;

    public static bool operator ==(BankAccount? acc1, BankAccount? acc2)
    {
        if (ReferenceEquals(acc1, acc2))
            return true;

        if (acc1 is null || acc2 is null)
            return false;

        return acc1.AccountNumber == acc2.AccountNumber 
            && acc1.AccountType == acc2.AccountType
            && acc1.Balance == acc2.Balance;
    }

    public static bool operator !=(BankAccount? acc1, BankAccount? acc2)
    {
        return !(acc1 == acc2);
    }

    public override bool Equals(object? obj)
    {
        return obj is BankAccount other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AccountNumber, AccountType, Balance);
    }

    public override string ToString()
    {
        return $"Account: {AccountNumber}, Type: {AccountType}, Balance: {Balance:C}";
    }
}
