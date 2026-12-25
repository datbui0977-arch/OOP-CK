using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.QueueRecords;

namespace BankQueueSimulation.Tests.Tv2;

public class ServiceCounterTests
{
    [Fact] // T2-03
    public void Counter_ServesOneAtATime_AndMeasuresBusyTime()
    {
        var segment = new CustomerSegment("REGULAR", "Phổ thông", 1.0, 10);
        var counter = new ServiceCounter(1, "GDV-01", new CounterType("TELLER", "Giao dịch viên", 1, 0.85, "GDV"));
        var first = new QueueTicket(1, new Customer(1, 0.0, segment));
        var second = new QueueTicket(2, new Customer(2, 1.0, segment));

        counter.StartService(first, 2.0);
        Assert.True(counter.IsBusy);
        Assert.Throws<InvalidOperationException>(() => counter.StartService(second, 2.5));

        QueueTicket done = counter.CompleteService(5.0);
        Assert.Same(first, done);
        Assert.Equal(2.0, done.WaitTime, 9);
        Assert.False(counter.IsBusy);

        counter.StartService(second, 6.0);
        counter.CloseAt(8.0);                                  // phiên kết thúc khi đang phục vụ dở
        Assert.Equal(5.0, counter.BusyTime, 9);                // 3 + 2
        Assert.Equal(0.625, counter.GetUtilization(8.0), 9);
        Assert.False(second.IsCompleted);
    }
}
