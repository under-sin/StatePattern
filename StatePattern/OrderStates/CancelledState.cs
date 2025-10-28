using StatePattern.Models;

namespace StatePattern.OrderStates;

public class CancelledState : IOrderState
{
    public string Name => "Cancelled";
    public string Reason { get; }

    public CancelledState(string reason) => Reason = reason;

    public void Pay(Order order)
        => throw new DomainException("Pedido cancelado; não é possível pagar.");

    public void Ship(Order order)
        => throw new DomainException("Pedido cancelado; não é possível enviar.");

    public void Cancel(Order order)
        => throw new DomainException("Pedido já está cancelado.");
}