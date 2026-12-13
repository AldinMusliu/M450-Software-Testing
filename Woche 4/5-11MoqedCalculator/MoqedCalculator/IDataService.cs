namespace MoqedCalculator
{
    public interface IDataService
    {
        bool Open(string path);
        void Close();
        bool GetFirst(out int value);
        bool GetNext(out int value);
    }
}
