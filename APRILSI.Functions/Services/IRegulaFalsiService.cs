using APRILSI.Functions.Entities;

namespace APRILSI.Functions.Services;

public interface IRegulaFalsiService
{
    RegulaFalsiResult Calculate(RegulaFalsiInput input);
}