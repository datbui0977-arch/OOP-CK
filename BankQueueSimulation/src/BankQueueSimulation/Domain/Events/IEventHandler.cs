namespace BankQueueSimulation.Domain.Events;

/// <summary>
/// Bên xử lý sự kiện (bộ máy mô phỏng). Mỗi sự kiện tự gọi đúng phương thức của mình qua
/// <see cref="DiscreteEvent.Dispatch"/> nên bộ máy không cần switch theo loại sự kiện.
/// Interface đặt ở Domain để Domain không phụ thuộc ngược lên Application.
/// </summary>
public interface IEventHandler
{
    void HandleArrival(ArrivalEvent arrival);

    void HandleDeparture(DepartureEvent departure);

    void HandleEndOfSimulation(EndOfSimulationEvent end);
}
