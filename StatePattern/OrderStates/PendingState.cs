using StatePattern.Models;

namespace StatePattern.OrderStates;

public class PendingState : IOrderState
{
    public string Name => "Pending";
    public void Pay(Order order)
    {
        if (order.Total <= 0)
            throw new DomainException("Não é possível pagar um pedido com total zero.");

        order.IssueInvoice();
        order.ChangeState(new PaidState());
    }

    public void Ship(Order order)
    {
        throw new DomainException("Não é possível enviar um pedido pendente de pagamento.");
    }

    public void Cancel(Order order)
    {
        order.ChangeState(new CancelledState("Cancelado antes do pagamento"));
    }
}