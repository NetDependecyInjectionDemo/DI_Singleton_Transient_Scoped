namespace DI_Singleton_Transient_Scoped
{
    public class MyServiceSingleton : IMyServiceSingleton
    {

        public MyServiceSingleton() { }
        public MyServiceSingleton(string name) { }


        public Guid Id { get; } = Guid.NewGuid();

    }


    public interface IMyServiceSingleton
    {
        Guid Id { get; }
    }
}
