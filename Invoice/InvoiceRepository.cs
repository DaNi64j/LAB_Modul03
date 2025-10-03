// Класс только для сохранения в БД
public class InvoiceRepository
{
    public void Save(Invoice invoice)
    {
        Console.WriteLine($"Сохранение счета #{invoice.Id} в базу данных.");
    }
}