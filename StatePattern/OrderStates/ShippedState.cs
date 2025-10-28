using StatePattern.Models;

namespace StatePattern.OrderStates;

public class ShippedState : IOrderState
{
    public string Name  => "Shipped";
    public DateTime ShippedAt { get; }

    public ShippedState(DateTime shippedAt) => ShippedAt = shippedAt;

    public void Pay(Order order)
        => throw new DomainException("Pedido já pago e enviado.");

    public void Ship(Order order)
        => throw new DomainException("Pedido já foi enviado.");

    public void Cancel(Order order)
        => throw new DomainException("Não é possível cancelar após envio.");
}