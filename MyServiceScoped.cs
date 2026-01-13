namespace DI_Singleton_Transient_Scoped
{
    public class MyServiceScoped : IMyServiceScoped
    {

        public MyServiceScoped() { }
        public MyServiceScoped(string name) { }


        public Guid Id { get; } = Guid.NewGuid();

    }


    public interface IMyServiceScoped
    {
        Guid Id { get; }
    }
}
