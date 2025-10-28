using StatePattern.Models;

namespace StatePattern.OrderStates;

public interface IOrderState
{
    string Name { get; }
    void Pay(Order order);
    void Ship(Order order);
    void Cancel(Order order);
}