using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.QueueRecords;

namespace BankQueueSimulation.Tests.Tv1;

public class WaitingQueueTests
{
    [Fact] // T1-03
    public void ServesInTicketOrder_AndTracksPeakLength()
    {
        var segment = new CustomerSegment("REGULAR", "Phổ thông", 1.0, 10);
        var queue = new WaitingQueue();
        QueueTicket a = queue.IssueTicket(new Customer(1, 1.0, segment));
        QueueTicket b = queue.IssueTicket(new Customer(2, 2.0, segment));
        QueueTicket c = queue.IssueTicket(new Customer(3, 3.0, segment));
        queue.Enqueue(a);
        queue.Enqueue(b);
        queue.Enqueue(c);

        Assert.Equal(new[] { 1, 2, 3 }, new[] { a.TicketNumber, b.TicketNumber, c.TicketNumber });
        Assert.Equal(3, queue.PeakLength);
        Assert.Same(a, queue.DequeueFirst());
        Assert.Same(b, queue.DequeueFirst());
        Assert.Equal(1, queue.Count);
        Assert.Equal(3, queue.PeakLength);
    }
}
