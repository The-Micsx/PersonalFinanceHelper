using PersonalFinanceHelper.Core;

namespace PersonalFinanceHelper.Modules
{
    public interface IFinanceModule
    {
        string Name { get; }
        void Execute(FinanceManager manager);
    }
}