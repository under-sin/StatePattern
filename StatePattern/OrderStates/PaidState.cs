using StatePattern.Models;

namespace StatePattern.OrderStates;

public class PaidState : IOrderState
{
    public string Name => "Paid";
    public void Pay(Order order)
        => throw new DomainException("Pedido já está pago.");

    public void Ship(Order order)
    {
        if (!order.HasInvoiceIssued)
            throw new DomainException("Fatura não emitida; não é possível enviar.");

        order.ChangeState(new ShippedState(DateTime.UtcNow));
    }

    public void Cancel(Order order)
        => order.ChangeState(new CancelledState("Reembolso após pagamento"));
}