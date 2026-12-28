namespace Lemon
{
    public static class UnitNumericHelper
    {
        public static bool IsAlive(this Unit unit)
        {
            if (unit == null || unit.IsDisposed)
            {
                return false;
            }

            NumericNode numericNode = unit.GetNode<NumericNode>();
            if (numericNode == null)
            {
                return false;
            }

            return numericNode.GetAsInt(NumericType.IsAlive) == 1;
        }

        public static void SetAlive(this Unit unit, bool isAlive)
        {
            if (unit == null || unit.IsDisposed)
            {
                return;
            }

            NumericNode numericNode = unit.GetNode<NumericNode>();
            if (numericNode == null)
            {
                return;
            }

            numericNode.Set(NumericType.IsAlive, isAlive? 1 : 0);
        }
    }
}