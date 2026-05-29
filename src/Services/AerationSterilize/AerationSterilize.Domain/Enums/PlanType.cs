using Ardalis.SmartEnum;

namespace AerationSterilize.Domain.Enums;
public class PlanType : SmartEnum<AerationStatus>
{
    public PlanType(string name, int value) : base(name, value)
    {
    }
}
