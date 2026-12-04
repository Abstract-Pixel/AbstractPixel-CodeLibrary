namespace Samples
{
    public interface ITicker
    {
        void Tick();

        int Count { get; }
    }
}
