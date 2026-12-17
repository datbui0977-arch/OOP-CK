namespace BankQueueSimulation.Presentation;

/// <summary>Bàn phím/luồng nhập đã đóng (ví dụ chạy với file đầu vào đã hết dòng): thoát chương trình gọn gàng.</summary>
public sealed class EndOfInputException : Exception
{
    public EndOfInputException() : base("Hết dữ liệu nhập")
    {
    }
}
