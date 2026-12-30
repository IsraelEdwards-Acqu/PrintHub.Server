namespace PrintHub.Api.Constants;

public static class EmployeeRoles
{
    public const string Owner = "Owner";
    public const string Administrator = "Administrator";
    public const string Reception = "Reception";
    public const string Designer = "Designer";
    public const string PrintingOperator = "PrintingOperator";
    public const string Finishing = "Finishing";
    public const string Delivery = "Delivery";
    public const string Accountant = "Accountant";

    public static readonly string[] All =
    {
        Owner,
        Administrator,
        Reception,
        Designer,
        PrintingOperator,
        Finishing,
        Delivery,
        Accountant
    };
}