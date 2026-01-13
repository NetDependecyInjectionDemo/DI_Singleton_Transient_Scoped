namespace DI_Singleton_Transient_Scoped
{
    public class MyService: IMyService
    {

        public MyService() { }
        public MyService(string name) { }


        public Guid Id { get; } = Guid.NewGuid();

    }


    public interface IMyService
    {
        Guid Id { get; }
    }
}
