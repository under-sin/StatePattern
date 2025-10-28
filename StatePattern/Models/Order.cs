using StatePattern.OrderStates;

namespace StatePattern.Models;

public class Order
{
    public Guid Id { get; }
    public DateTime CreatedAt { get; }
    public string CurrentState => _state.Name;
    private IOrderState _state;
    public decimal Total { get; }
    public bool HasInvoiceIssued { get; private set; }

    public Order(decimal total)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        Total = total;
        _state = new PendingState();
    }
    
    internal void ChangeState(IOrderState nextState) => _state = nextState;

    public void Pay() => _state.Pay(this);
    public void Ship() => _state.Ship(this);
    public void Cancel() => _state.Cancel(this);
    
    public void IssueInvoice() => this.HasInvoiceIssued = true;
}