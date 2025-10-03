// Человек реализует все интерфейсы
public class HumanWorker : IWorkable, IFeedable, ISleepable
{
    public void Work();
    public void Eat();
    public void Sleep();
}