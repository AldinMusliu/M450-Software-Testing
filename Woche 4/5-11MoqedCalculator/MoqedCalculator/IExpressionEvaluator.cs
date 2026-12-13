namespace MoqedCalculator
{
    public interface IExpressionEvaluator
    {
        bool ExpressionValidate(string expression);
        double ExpressionEvaluate(string expression);
    }
}
